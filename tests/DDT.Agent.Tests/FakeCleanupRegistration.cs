// Copyright (C) 2026 Davicloud
// SPDX-License-Identifier: GPL-3.0-or-later
// Part of DDT, the Davicloud Deployment Toolkit. Additional terms under GPL section 7 apply, see NOTICE.

using DDT.Agent.WindowsPhase;

namespace DDT.Agent.Tests;

// Keeps the scripts it was given instead of registering a task. Fails with Failure when set.
internal sealed class FakeCleanupRegistration : IAutoLogonCleanupRegistration
{
    public List<string> Scripts { get; } = [];

    public Exception? Failure { get; init; }

    public Task RegisterAsync(string script, CancellationToken cancellationToken)
    {
        if (Failure is not null)
        {
            return Task.FromException(Failure);
        }

        Scripts.Add(script);

        return Task.CompletedTask;
    }
}
