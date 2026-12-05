// Copyright (C) 2026 Davicloud
// SPDX-License-Identifier: GPL-3.0-or-later
// Part of DDT, the Davicloud Deployment Toolkit. Additional terms under GPL section 7 apply, see NOTICE.

using System.Net;
using DDT.Core;
using DDT.Server.Data;
using DDT.Server.Updates;
using Xunit;

namespace DDT.Server.Tests.Updates;

// The release feed against answers shaped like GitHub's REST API.
public sealed class GitHubReleaseFeedTests
{
    private const string Notes = "https://github.com/Davicloud-NET/DDT/releases/tag/v26.1.500";
    private const string Msi = "https://github.com/Davicloud-NET/DDT/releases/download/v26.1.500/DDT.msi";
    private const string Sums = "https://github.com/Davicloud-NET/DDT/releases/download/v26.1.500/SHA256SUMS";

    private readonly GitHubHandler _github = new();

    private GitHubReleaseFeed Feed => new(_github, new DatabaseStart("26.1.412+5bc1d1c1", MayRestore: false));

    private static CancellationToken Cancellation => TestContext.Current.CancellationToken;

    private static string Release(
        string tag,
        bool preRelease = false,
        bool draft = false,
        string notes = Notes,
        string msi = Msi) =>
        $$"""
        {"tag_name":"{{tag}}","prerelease":{{(preRelease ? "true" : "false")}},"draft":{{(draft ? "true" : "false")}},
         "published_at":"2026-12-01T10:00:00Z","html_url":"{{notes}}","name":"DDT {{tag}}",
         "assets":[{"name":"DDT.msi","browser_download_url":"{{msi}}"},
                   {"name":"SHA256SUMS","browser_download_url":"{{Sums}}"},
                   {"name":"install.sh","browser_download_url":"https://github.com/x/install.sh"}]}
        """;

    [Fact]
    public async Task ReadsTheLatestFullReleaseWithItsNotesAndAssets()
    {
        _github.Then(HttpStatusCode.OK, Release("v26.1.500"));

        ReleaseFeedAnswer answer = await Feed.NewestAsync(preReleases: false, Cancellation);

        Assert.Null(answer.Failure);
        Assert.Equal(
            new PublishedRelease(new ReleaseVersion(26, 1, 500), "v26.1.500", false, new DateTimeOffset(2026, 12, 1, 10, 0, 0, TimeSpan.Zero), Notes, Msi, Sums),
            answer.Release);
        HttpRequestMessage request = Assert.Single(_github.Requests);
        Assert.Equal(GitHubReleaseFeed.LatestUrl, request.RequestUri!.AbsoluteUri);
        Assert.Equal("DDT/26.1.412", string.Join(' ', request.Headers.GetValues("User-Agent")));
        Assert.Equal("application/vnd.github+json", Assert.Single(request.Headers.GetValues("Accept")));
        Assert.Equal("2022-11-28", Assert.Single(request.Headers.GetValues("X-GitHub-Api-Version")));
        Assert.False(request.Headers.Contains("If-None-Match"));
    }

    [Fact]
    public async Task TakesTheHighestReleaseOfTheListAndSkipsDraftsAndTagsThatAreNoVersion()
    {
        _github.Then(HttpStatusCode.OK, $"[{Release("v26.2.1", draft: true)},{Release("nightly")},{Release("v26.1.600", preRelease: true)},{Release("v26.1.500")}]");

        ReleaseFeedAnswer answer = await Feed.NewestAsync(preReleases: true, Cancellation);

        Assert.Equal(GitHubReleaseFeed.ListUrl, Assert.Single(_github.Requests).RequestUri!.AbsoluteUri);
        Assert.Equal(new ReleaseVersion(26, 1, 600), answer.Release?.Version);
        Assert.True(answer.Release?.PreRelease);
    }

    [Theory]
    [InlineData("http://github.com/Davicloud-NET/DDT/releases/tag/v26.1.500")]
    [InlineData("https://github.com.example.net/Davicloud-NET/DDT/releases/tag/v26.1.500")]
    [InlineData("https://example.net/github.com/DDT.msi")]
    [InlineData("https://user@github.com/Davicloud-NET/DDT")]
    [InlineData("not a url")]
    public async Task DropsAUrlThatIsNotHttpsOnGitHub(string url)
    {
        _github.Then(HttpStatusCode.OK, Release("v26.1.500", notes: url, msi: url));

        PublishedRelease? release = (await Feed.NewestAsync(preReleases: false, Cancellation)).Release;

        Assert.NotNull(release);
        Assert.Null(release.NotesUrl);
        Assert.Null(release.MsiUrl);
        Assert.Equal(Sums, release.ChecksumsUrl);
    }

    [Fact]
    public async Task ALatestReleaseWhoseTagIsNoVersionIsNoRelease()
    {
        _github.Then(HttpStatusCode.OK, Release("nightly"));

        ReleaseFeedAnswer answer = await Feed.NewestAsync(preReleases: false, Cancellation);

        Assert.Equal(new ReleaseFeedAnswer(null), answer);
    }

    [Fact]
    public async Task AsksWithTheLastETagAndKeepsTheAnswerWhenNothingChanged()
    {
        _github.Then(HttpStatusCode.OK, Release("v26.1.500"), "\"abc\"").Then(HttpStatusCode.NotModified);
        GitHubReleaseFeed feed = Feed;

        PublishedRelease? first = (await feed.NewestAsync(preReleases: false, Cancellation)).Release;
        ReleaseFeedAnswer second = await feed.NewestAsync(preReleases: false, Cancellation);

        Assert.Null(second.Failure);
        Assert.Equal(first, second.Release);
        Assert.Equal("\"abc\"", Assert.Single(_github.Requests[1].Headers.GetValues("If-None-Match")));
    }

    [Fact]
    public async Task EachUrlKeepsItsOwnETag()
    {
        _github.Then(HttpStatusCode.OK, Release("v26.1.500"), "\"latest\"").Then(HttpStatusCode.OK, "[]");
        GitHubReleaseFeed feed = Feed;

        await feed.NewestAsync(preReleases: false, Cancellation);
        await feed.NewestAsync(preReleases: true, Cancellation);

        Assert.False(_github.Requests[1].Headers.Contains("If-None-Match"));
    }

    [Fact]
    public async Task NoFullReleaseYetIsAnAnswerAndNoFailure()
    {
        _github.Then(HttpStatusCode.NotFound, """{"message":"Not Found"}""");

        Assert.Equal(new ReleaseFeedAnswer(null), await Feed.NewestAsync(preReleases: false, Cancellation));
    }

    [Theory]
    [InlineData(HttpStatusCode.Forbidden, ReleaseFeedFailure.RateLimited)]
    [InlineData(HttpStatusCode.TooManyRequests, ReleaseFeedFailure.RateLimited)]
    [InlineData(HttpStatusCode.InternalServerError, ReleaseFeedFailure.GitHubFailed)]
    [InlineData(HttpStatusCode.BadGateway, ReleaseFeedFailure.GitHubFailed)]
    public async Task ARefusalIsAFailureWithItsStatus(HttpStatusCode status, ReleaseFeedFailure failure)
    {
        _github.Then(status, """{"message":"no"}""");

        ReleaseFeedAnswer answer = await Feed.NewestAsync(preReleases: false, Cancellation);

        Assert.Equal(ReleaseFeedAnswer.Failed(failure, (int)status), answer);
        Assert.NotNull(answer.Problem);
    }

    [Fact]
    public async Task NotFoundForTheListIsAFailure()
    {
        _github.Then(HttpStatusCode.NotFound);

        Assert.Equal(ReleaseFeedFailure.GitHubFailed, (await Feed.NewestAsync(preReleases: true, Cancellation)).Failure);
    }

    [Theory]
    [InlineData("{not json")]
    [InlineData("null")]
    [InlineData("""{"tag_name":5}""")]
    public async Task AnAnswerThatCannotBeReadIsAFailure(string body)
    {
        _github.Then(HttpStatusCode.OK, body);

        Assert.Equal(ReleaseFeedFailure.BadAnswer, (await Feed.NewestAsync(preReleases: false, Cancellation)).Failure);
    }

    [Fact]
    public async Task AnAnswerOverAMegabyteIsAFailure()
    {
        string list = "[" + string.Join(',', Enumerable.Repeat(Release("v26.1.500"), 3000)) + "]";
        _github.Then(HttpStatusCode.OK, list);

        Assert.Equal(ReleaseFeedFailure.BadAnswer, (await Feed.NewestAsync(preReleases: true, Cancellation)).Failure);
    }

    [Fact]
    public async Task NoNetworkIsAFailure()
    {
        _github.Then(() => throw new HttpRequestException("No such host is known."));

        Assert.Equal(ReleaseFeedFailure.NoNetwork, (await Feed.NewestAsync(preReleases: false, Cancellation)).Failure);
    }

    [Fact]
    public async Task AConnectionThatBreaksInTheBodyIsAFailure()
    {
        _github.Then(() => new HttpResponseMessage(HttpStatusCode.OK) { Content = new StreamContent(new BrokenStream()) });

        Assert.Equal(ReleaseFeedFailure.NoNetwork, (await Feed.NewestAsync(preReleases: false, Cancellation)).Failure);
    }

    // HttpClient ends a request that runs out of time with a TaskCanceledException.
    [Fact]
    public async Task ATimeoutIsAFailure()
    {
        _github.Then(() => throw new TaskCanceledException("The request was canceled due to the configured HttpClient.Timeout."));

        Assert.Equal(ReleaseFeedFailure.Timeout, (await Feed.NewestAsync(preReleases: false, Cancellation)).Failure);
    }
}
