// Copyright (C) 2026 Davicloud
// SPDX-License-Identifier: GPL-3.0-or-later
// Part of DDT, the Davicloud Deployment Toolkit. Additional terms under GPL section 7 apply, see NOTICE.

using DDT.Contracts.Messages;

namespace DDT.Server.Updates;

// The newest release, or none, or why the feed could not tell. Status is the HTTP status of a refusal.
public sealed record ReleaseFeedAnswer(PublishedRelease? Release, ReleaseFeedFailure? Failure = null, int? Status = null)
{
    public ServerMessage? Problem => Failure switch
    {
        null => null,
        ReleaseFeedFailure.NoNetwork => ServerMessages.UpdatesNoNetwork.With(),
        ReleaseFeedFailure.Timeout => ServerMessages.UpdatesTimeout.With(),
        ReleaseFeedFailure.RateLimited => ServerMessages.UpdatesRateLimited.With(),
        ReleaseFeedFailure.GitHubFailed => ServerMessages.UpdatesGitHubFailed.With("status", Status ?? 0),
        _ => ServerMessages.UpdatesBadAnswer.With(),
    };

    public static ReleaseFeedAnswer Failed(ReleaseFeedFailure failure, int? status = null) => new(null, failure, status);
}
