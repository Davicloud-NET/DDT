// Copyright (C) 2026 Davicloud
// SPDX-License-Identifier: GPL-3.0-or-later
// Part of DDT, the Davicloud Deployment Toolkit. Additional terms under GPL section 7 apply, see NOTICE.

namespace DDT.Server.Data;

// The running build's version, and whether its start may put a backup back. Only the server may: a console verb next
// to it would pull the database from under it.
public sealed record DatabaseStart(string Version, bool MayRestore);
