// Copyright (C) 2026 Davicloud
// SPDX-License-Identifier: GPL-3.0-or-later
// Part of DDT, the Davicloud Deployment Toolkit. Additional terms under GPL section 7 apply, see NOTICE.

namespace DDT.Contracts.Server;

// A release newer than the running server. NotesUrl is its page on GitHub.
public sealed record AvailableRelease(string Version, bool PreRelease, DateTimeOffset? PublishedUtc, string? NotesUrl);
