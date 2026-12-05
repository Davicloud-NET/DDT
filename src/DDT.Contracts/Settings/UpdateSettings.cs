// Copyright (C) 2026 Davicloud
// SPDX-License-Identifier: GPL-3.0-or-later
// Part of DDT, the Davicloud Deployment Toolkit. Additional terms under GPL section 7 apply, see NOTICE.

namespace DDT.Contracts.Settings;

// The updates section. Check asks GitHub once a day for a newer release, and PreReleases counts pre-releases too.
public sealed record UpdateSettings(bool Check, bool PreReleases);
