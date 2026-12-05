// Copyright (C) 2026 Davicloud
// SPDX-License-Identifier: GPL-3.0-or-later
// Part of DDT, the Davicloud Deployment Toolkit. Additional terms under GPL section 7 apply, see NOTICE.

using DDT.Contracts.Messages;

namespace DDT.Server.Updates;

// The outcome of the last check. Newest stays from an earlier check when the last one failed.
public sealed record UpdateStatus(DateTimeOffset? LastCheckedUtc, ServerMessage? Problem, PublishedRelease? Newest)
{
    public static UpdateStatus None { get; } = new(null, null, null);
}
