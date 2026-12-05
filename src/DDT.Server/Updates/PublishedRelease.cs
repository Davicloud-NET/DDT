// Copyright (C) 2026 Davicloud
// SPDX-License-Identifier: GPL-3.0-or-later
// Part of DDT, the Davicloud Deployment Toolkit. Additional terms under GPL section 7 apply, see NOTICE.

using DDT.Core;

namespace DDT.Server.Updates;

// A release as GitHub lists it. The URLs are null unless they are https on github.com.
public sealed record PublishedRelease(
    ReleaseVersion Version,
    string Tag,
    bool PreRelease,
    DateTimeOffset? PublishedUtc,
    string? NotesUrl,
    string? MsiUrl,
    string? ChecksumsUrl);
