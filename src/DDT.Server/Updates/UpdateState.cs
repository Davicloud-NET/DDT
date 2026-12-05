// Copyright (C) 2026 Davicloud
// SPDX-License-Identifier: GPL-3.0-or-later
// Part of DDT, the Davicloud Deployment Toolkit. Additional terms under GPL section 7 apply, see NOTICE.

namespace DDT.Server.Updates;

// What the server knows about newer releases. It lives in memory, so a restart checks again.
public sealed class UpdateState
{
    private UpdateStatus _current = UpdateStatus.None;

    public UpdateStatus Current => Volatile.Read(ref _current);

    // Returns whether the status changed.
    public bool Change(Func<UpdateStatus, UpdateStatus> change)
    {
        ArgumentNullException.ThrowIfNull(change);

        while (true)
        {
            UpdateStatus current = Current;
            UpdateStatus next = change(current);

            if (next == current)
            {
                return false;
            }

            if (ReferenceEquals(Interlocked.CompareExchange(ref _current, next, current), current))
            {
                return true;
            }
        }
    }
}
