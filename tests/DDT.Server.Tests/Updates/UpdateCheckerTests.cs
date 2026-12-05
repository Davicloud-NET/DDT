// Copyright (C) 2026 Davicloud
// SPDX-License-Identifier: GPL-3.0-or-later
// Part of DDT, the Davicloud Deployment Toolkit. Additional terms under GPL section 7 apply, see NOTICE.

using DDT.Contracts.Server;
using DDT.Core;
using DDT.Server.Data;
using DDT.Server.Live;
using DDT.Server.Settings;
using DDT.Server.Updates;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting.Internal;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace DDT.Server.Tests.Updates;

// The daily check on a clock the test moves, against a feed that stands in for GitHub.
public sealed class UpdateCheckerTests : IDisposable
{
    private const string Running = "26.1.412+5bc1d1c1";

    private readonly ManualTimeProvider _time = new();
    private readonly FakeReleaseFeed _feed = new();
    private readonly RecordingHub _hub = new();
    private readonly UpdateState _state = new();
    private readonly DdtSettings _settings;
    private readonly UpdateViews _views;
    private readonly UpdateChecker _checker;

    public UpdateCheckerTests() : this(InstallKind.Msi)
    {
    }

    private UpdateCheckerTests(InstallKind kind, params (string Key, string Value)[] configuration)
    {
        _settings = new DdtSettings(new ConfigurationBuilder()
            .AddInMemoryCollection(configuration.Select(setting => new KeyValuePair<string, string?>(setting.Key, setting.Value)))
            .Build());
        _views = new UpdateViews(_state, _settings, kind, new DatabaseStart(Running, MayRestore: false));
        LiveNotifier live = new(_hub, _time, new ApplicationLifetime(NullLogger<ApplicationLifetime>.Instance), NullLogger<LiveNotifier>.Instance);
        _checker = new UpdateChecker(_feed, _state, _views, live, _time, NullLogger<UpdateChecker>.Instance);
    }

    private static CancellationToken Cancellation => TestContext.Current.CancellationToken;

    private IEnumerable<UpdateView> Pushed =>
        _hub.Sent.Where(sent => sent.Event == LiveEvents.UpdateChanged).Select(sent => (UpdateView)sent.Payload!);

    public void Dispose() => _checker.Dispose();

    [Fact]
    public async Task ChecksTwoMinutesAfterTheStartAndThenOnceADay()
    {
        await _checker.StartAsync(Cancellation);

        await UntilAsync(() => _time.HasTimerDueIn(UpdateChecker.FirstCheck));
        _time.Advance(UpdateChecker.FirstCheck - TimeSpan.FromSeconds(1));
        Assert.Equal(0, _feed.Calls);
        _time.Advance(TimeSpan.FromSeconds(1));
        Assert.False(await _feed.Asked.ReadAsync(Cancellation));

        await UntilAsync(() => _time.HasTimerDueIn(UpdateChecker.Interval));
        _time.Advance(UpdateChecker.Interval);
        await _feed.Asked.ReadAsync(Cancellation);

        Assert.Equal(2, _feed.Calls);
        await _checker.StopAsync(Cancellation);
    }

    [Theory]
    [InlineData(InstallKind.Msi, "false")]
    [InlineData(InstallKind.Source, "true")]
    public async Task AsksNothingWhenSwitchedOffOrBuiltFromSource(InstallKind kind, string check)
    {
        using UpdateCheckerTests test = new(kind, ("DDT:Updates:Check", check));
        await test._checker.StartAsync(Cancellation);

        await UntilAsync(() => test._time.HasTimerDueIn(UpdateChecker.FirstCheck));
        test._time.Advance(UpdateChecker.FirstCheck);
        await UntilAsync(() => test._time.HasTimerDueIn(UpdateChecker.Interval));
        test._time.Advance(UpdateChecker.Interval);
        await UntilAsync(() => test._time.HasTimerDueIn(UpdateChecker.Interval));

        Assert.Equal(0, test._feed.Calls);
        Assert.NotNull(test._views.Refusal);
        await test._checker.StopAsync(Cancellation);
    }

    [Theory]
    [InlineData(26, 1, 411, false)]
    [InlineData(26, 1, 412, false)]
    [InlineData(26, 1, 413, true)]
    [InlineData(27, 0, 1, true)]
    public async Task OnlyAHigherVersionIsAvailable(int year, int major, int build, bool available)
    {
        _feed.Answer = new ReleaseFeedAnswer(Release(new ReleaseVersion(year, major, build)));

        UpdateView view = await _checker.CheckNowAsync(Cancellation);

        Assert.Equal(available, view.Available is not null);
        Assert.Equal(Running, view.CurrentVersion);
        Assert.Equal(_time.GetUtcNow(), view.LastCheckedUtc);
        Assert.Null(view.Command);
    }

    [Fact]
    public async Task APreReleaseCountsOnlyWhilePreReleasesAreOn()
    {
        _settings.Publish([SettingsSnapshotTests.Stored(SettingsSectionNames.Updates, """{"preReleases":true}""", version: 1)]);
        await _checker.StartAsync(Cancellation);
        _feed.Answer = new ReleaseFeedAnswer(Release(new ReleaseVersion(26, 1, 500), preRelease: true));

        UpdateView view = await _checker.CheckNowAsync(Cancellation);

        Assert.True(await _feed.Asked.ReadAsync(Cancellation));
        Assert.Equal(new AvailableRelease("26.1.500", true, null, "https://github.com/notes"), view.Available);

        _settings.Publish([SettingsSnapshotTests.Stored(SettingsSectionNames.Updates, """{"preReleases":false}""", version: 2)]);

        Assert.Null(_state.Current.Newest);
        Assert.Null(_views.Describe().Available);
        UpdateView pushed = Pushed.Last();
        Assert.False(pushed.PreReleases);
        Assert.Null(pushed.Available);
        await _checker.StopAsync(Cancellation);
    }

    [Fact]
    public async Task ChecksNowAtMostOnceAMinute()
    {
        await _checker.CheckNowAsync(Cancellation);
        await _checker.CheckNowAsync(Cancellation);
        Assert.Equal(1, _feed.Calls);

        _time.Advance(UpdateChecker.MinimumGap);
        await _checker.CheckNowAsync(Cancellation);

        Assert.Equal(2, _feed.Calls);
    }

    [Fact]
    public async Task PushesTheViewToAdministratorsWhenTheStateChanges()
    {
        _feed.Answer = new ReleaseFeedAnswer(Release(new ReleaseVersion(26, 1, 500)));

        UpdateView view = await _checker.CheckNowAsync(Cancellation);

        (IReadOnlyList<string> groups, _, object? payload) = Assert.Single(_hub.Sent, sent => sent.Event == LiveEvents.UpdateChanged);
        Assert.Equal([LiveGroups.Administrators], groups);
        Assert.Equal(view, payload);
    }

    // A failure doesn't forget the release an earlier check found, and isn't thrown.
    [Fact]
    public async Task AFailedCheckKeepsTheReleaseAndSaysWhy()
    {
        _feed.Answer = new ReleaseFeedAnswer(Release(new ReleaseVersion(26, 1, 500)));
        await _checker.CheckNowAsync(Cancellation);
        _time.Advance(UpdateChecker.MinimumGap);
        _feed.Answer = ReleaseFeedAnswer.Failed(ReleaseFeedFailure.RateLimited, 403);

        UpdateView view = await _checker.CheckNowAsync(Cancellation);

        Assert.Equal("updates.rateLimited", view.CheckProblem?.Code);
        Assert.Equal("26.1.500", view.Available?.Version);
        Assert.Equal(2, Pushed.Count());
    }

    [Fact]
    public async Task AContainerGetsTheCommandThatUpgradesIt()
    {
        using UpdateCheckerTests test = new(InstallKind.Container);
        test._feed.Answer = new ReleaseFeedAnswer(Release(new ReleaseVersion(26, 1, 500)));

        UpdateView view = await test._checker.CheckNowAsync(Cancellation);

        Assert.Equal("curl -fsSL https://github.com/Davicloud-NET/DDT/releases/download/v26.1.500/install.sh | sudo sh", view.Command);
    }

    private static PublishedRelease Release(ReleaseVersion version, bool preRelease = false) =>
        new(version, $"v{version}", preRelease, null, "https://github.com/notes", null, null);

    private static async Task UntilAsync(Func<bool> condition)
    {
        using CancellationTokenSource timeout = CancellationTokenSource.CreateLinkedTokenSource(Cancellation);
        timeout.CancelAfter(TimeSpan.FromSeconds(10));

        while (!condition())
        {
            await Task.Delay(10, timeout.Token);
        }
    }
}
