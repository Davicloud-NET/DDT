// Copyright (C) 2026 Davicloud
// SPDX-License-Identifier: GPL-3.0-or-later
// Part of DDT, the Davicloud Deployment Toolkit. Additional terms under GPL section 7 apply, see NOTICE.

namespace DDT.Agent.WindowsPhase;

// Registers the task that runs the automatic logon's cleanup script.
public interface IAutoLogonCleanupRegistration
{
    Task RegisterAsync(string script, CancellationToken cancellationToken);
}
