// Copyright (C) 2026 Davicloud
// SPDX-License-Identifier: GPL-3.0-or-later
// Part of DDT, the Davicloud Deployment Toolkit. Additional terms under GPL section 7 apply, see NOTICE.

namespace DDT.Contracts.Messages;

public static partial class ServerMessages
{
    // The check for a newer release of the server.

    public static readonly MessageTemplate UpdatesCheckOff = Define(
        "updates.checkOff",
        "Update checks are switched off in the Updates settings.");

    public static readonly MessageTemplate UpdatesFromSource = Define(
        "updates.fromSource",
        "This server was built from source, so it does not check for updates.");

    public static readonly MessageTemplate UpdatesNoNetwork = Define(
        "updates.noNetwork",
        "GitHub could not be reached.");

    public static readonly MessageTemplate UpdatesTimeout = Define(
        "updates.timeout",
        "GitHub did not answer in time.");

    public static readonly MessageTemplate UpdatesRateLimited = Define(
        "updates.rateLimited",
        "GitHub turned the check down for now. Too many requests came from this address.");

    public static readonly MessageTemplate UpdatesGitHubFailed = Define(
        "updates.gitHubFailed",
        "GitHub answered with an error ({status}).");

    public static readonly MessageTemplate UpdatesBadAnswer = Define(
        "updates.badAnswer",
        "GitHub's answer could not be read.");
}
