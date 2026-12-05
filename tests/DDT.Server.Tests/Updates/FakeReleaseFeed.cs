// Copyright (C) 2026 Davicloud
// SPDX-License-Identifier: GPL-3.0-or-later
// Part of DDT, the Davicloud Deployment Toolkit. Additional terms under GPL section 7 apply, see NOTICE.

using System.Threading.Channels;
using DDT.Server.Updates;

namespace DDT.Server.Tests.Updates;

// Answers in place of GitHub. Each question is recorded with whether it counted pre-releases.
public sealed class FakeReleaseFeed : IReleaseFeed
{
    private readonly Channel<bool> _asked = Channel.CreateUnbounded<bool>();
    private int _calls;

    public ReleaseFeedAnswer Answer { get; set; } = new(null);

    public int Calls => Volatile.Read(ref _calls);

    public ChannelReader<bool> Asked => _asked.Reader;

    public Task<ReleaseFeedAnswer> NewestAsync(bool preReleases, CancellationToken cancellationToken)
    {
        Interlocked.Increment(ref _calls);
        _asked.Writer.TryWrite(preReleases);

        return Task.FromResult(Answer);
    }
}
