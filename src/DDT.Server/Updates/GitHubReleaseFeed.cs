// Copyright (C) 2026 Davicloud
// SPDX-License-Identifier: GPL-3.0-or-later
// Part of DDT, the Davicloud Deployment Toolkit. Additional terms under GPL section 7 apply, see NOTICE.

using System.Collections.Concurrent;
using System.Net;
using System.Text.Json;
using DDT.Core;
using DDT.Server.Data;

namespace DDT.Server.Updates;

// DDT's releases on GitHub, asked without a token. An answer of 304 doesn't count against GitHub's limit per address.
// https://docs.github.com/rest/releases/releases
public sealed class GitHubReleaseFeed(IHttpClientFactory clients, DatabaseStart start) : IReleaseFeed
{
    public const string LatestUrl = "https://api.github.com/repos/Davicloud-NET/DDT/releases/latest";

    public const string ListUrl = "https://api.github.com/repos/Davicloud-NET/DDT/releases?per_page=20";

    public const string MsiAsset = "DDT.msi";

    public const string ChecksumsAsset = "SHA256SUMS";

    public static readonly TimeSpan Timeout = TimeSpan.FromSeconds(15);

    private const int MaxAnswerBytes = 1024 * 1024;

    private readonly ConcurrentDictionary<string, (string ETag, PublishedRelease? Release)> _answers = new(StringComparer.Ordinal);

    private readonly string _userAgent = ReleaseVersion.TryParse(start?.Version, out ReleaseVersion version) ? $"DDT/{version}" : "DDT";

    public async Task<ReleaseFeedAnswer> NewestAsync(bool preReleases, CancellationToken cancellationToken)
    {
        string url = preReleases ? ListUrl : LatestUrl;

        // The client's timeout ends at the headers. This one covers the body too.
        using CancellationTokenSource timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeout.CancelAfter(Timeout);

        try
        {
            using HttpRequestMessage request = Request(url);
            using HttpClient client = clients.CreateClient(UpdatesServiceCollectionExtensions.GitHubClient);
            using HttpResponseMessage response = await client.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, timeout.Token).ConfigureAwait(false);

            return await AnswerAsync(url, preReleases, response, timeout.Token).ConfigureAwait(false);
        }
        // A connection that breaks in the body is an IOException, and one left uncaught would stop the host.
        catch (Exception exception) when (exception is HttpRequestException or IOException)
        {
            return ReleaseFeedAnswer.Failed(ReleaseFeedFailure.NoNetwork);
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            return ReleaseFeedAnswer.Failed(ReleaseFeedFailure.Timeout);
        }
        catch (JsonException)
        {
            return ReleaseFeedAnswer.Failed(ReleaseFeedFailure.BadAnswer);
        }
    }

    private HttpRequestMessage Request(string url)
    {
        HttpRequestMessage request = new(HttpMethod.Get, url);
        request.Headers.TryAddWithoutValidation("User-Agent", _userAgent);
        request.Headers.TryAddWithoutValidation("Accept", "application/vnd.github+json");
        request.Headers.TryAddWithoutValidation("X-GitHub-Api-Version", "2022-11-28");

        if (_answers.TryGetValue(url, out (string ETag, PublishedRelease? Release) known))
        {
            request.Headers.TryAddWithoutValidation("If-None-Match", known.ETag);
        }

        return request;
    }

    private async Task<ReleaseFeedAnswer> AnswerAsync(string url, bool list, HttpResponseMessage response, CancellationToken cancellationToken)
    {
        switch (response.StatusCode)
        {
            case HttpStatusCode.NotModified:
                return _answers.TryGetValue(url, out (string ETag, PublishedRelease? Release) known)
                    ? new ReleaseFeedAnswer(known.Release)
                    : ReleaseFeedAnswer.Failed(ReleaseFeedFailure.BadAnswer);

            // No full release yet.
            case HttpStatusCode.NotFound when !list:
                return Remember(url, response, null);

            case HttpStatusCode.Forbidden or HttpStatusCode.TooManyRequests:
                return ReleaseFeedAnswer.Failed(ReleaseFeedFailure.RateLimited, (int)response.StatusCode);

            case var status when !response.IsSuccessStatusCode:
                return ReleaseFeedAnswer.Failed(ReleaseFeedFailure.GitHubFailed, (int)status);
        }

        if (await ReadAsync(response.Content, cancellationToken).ConfigureAwait(false) is not { } body)
        {
            return ReleaseFeedAnswer.Failed(ReleaseFeedFailure.BadAnswer);
        }

        if (list)
        {
            return JsonSerializer.Deserialize(body, GitHubJsonContext.Default.ListGitHubRelease) is { } releases
                ? Remember(url, response, releases.Select(Read).OfType<PublishedRelease>().MaxBy(release => release.Version))
                : ReleaseFeedAnswer.Failed(ReleaseFeedFailure.BadAnswer);
        }

        return JsonSerializer.Deserialize(body, GitHubJsonContext.Default.GitHubRelease) is { } latest
            ? Remember(url, response, Read(latest))
            : ReleaseFeedAnswer.Failed(ReleaseFeedFailure.BadAnswer);
    }

    private ReleaseFeedAnswer Remember(string url, HttpResponseMessage response, PublishedRelease? release)
    {
        if (response.Headers.ETag is { } etag)
        {
            _answers[url] = (etag.ToString(), release);
        }

        return new ReleaseFeedAnswer(release);
    }

    // Null when the answer is larger than any list of releases should be.
    private static async Task<byte[]?> ReadAsync(HttpContent content, CancellationToken cancellationToken)
    {
        if (content.Headers.ContentLength > MaxAnswerBytes)
        {
            return null;
        }

        Stream stream = await content.ReadAsStreamAsync(cancellationToken).ConfigureAwait(false);

        await using (stream.ConfigureAwait(false))
        {
            using MemoryStream buffer = new();
            byte[] chunk = new byte[81920];
            int read;

            while ((read = await stream.ReadAsync(chunk, cancellationToken).ConfigureAwait(false)) > 0)
            {
                if (buffer.Length + read > MaxAnswerBytes)
                {
                    return null;
                }

                buffer.Write(chunk, 0, read);
            }

            return buffer.ToArray();
        }
    }

    private static PublishedRelease? Read(GitHubRelease release) =>
        !release.Draft && ReleaseVersion.TryParse(release.TagName, out ReleaseVersion version)
            ? new PublishedRelease(
                version,
                release.TagName!.Trim(),
                release.Prerelease,
                release.PublishedAt,
                OnGitHub(release.HtmlUrl),
                Asset(release, MsiAsset),
                Asset(release, ChecksumsAsset))
            : null;

    private static string? Asset(GitHubRelease release, string name) =>
        OnGitHub(release.Assets?.FirstOrDefault(asset => string.Equals(asset.Name, name, StringComparison.Ordinal))?.BrowserDownloadUrl);

    // The panel links these, and a later change downloads from them.
    private static string? OnGitHub(string? url) =>
        Uri.TryCreate(url, UriKind.Absolute, out Uri? uri)
            && uri.Scheme == Uri.UriSchemeHttps
            && string.Equals(uri.Host, "github.com", StringComparison.OrdinalIgnoreCase)
            && uri.IsDefaultPort
            && uri.UserInfo.Length == 0
            ? url
            : null;
}
