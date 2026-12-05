// Copyright (C) 2026 Davicloud
// SPDX-License-Identifier: GPL-3.0-or-later
// Part of DDT, the Davicloud Deployment Toolkit. Additional terms under GPL section 7 apply, see NOTICE.

namespace DDT.Server.Updates;

// The members of a release that GitHub's REST API returns and the check reads.
public sealed class GitHubRelease
{
    public string? TagName { get; set; }

    public bool Prerelease { get; set; }

    public bool Draft { get; set; }

    public DateTimeOffset? PublishedAt { get; set; }

    public string? HtmlUrl { get; set; }

    public List<GitHubAsset>? Assets { get; set; }
}
