// Copyright (C) 2026 Davicloud
// SPDX-License-Identifier: GPL-3.0-or-later
// Part of DDT, the Davicloud Deployment Toolkit. Additional terms under GPL section 7 apply, see NOTICE.

namespace DDT.Contracts.Server;

// How this server was installed, which decides how it is updated. Source is a build run by hand, which checks nothing.
public enum InstallKind
{
    Msi,
    Container,
    Source,
}
