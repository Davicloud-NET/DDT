// Copyright (C) 2026 Davicloud
// SPDX-License-Identifier: GPL-3.0-or-later
// Part of DDT, the Davicloud Deployment Toolkit. Additional terms under GPL section 7 apply, see NOTICE.

namespace DDT.Server.Updates;

// Where releases are published. It never throws for a failure of the outside world.
public interface IReleaseFeed
{
    Task<ReleaseFeedAnswer> NewestAsync(bool preReleases, CancellationToken cancellationToken);
}
