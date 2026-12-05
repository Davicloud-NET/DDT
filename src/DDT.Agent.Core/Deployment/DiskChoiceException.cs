// Copyright (C) 2026 Davicloud
// SPDX-License-Identifier: GPL-3.0-or-later
// Part of DDT, the Davicloud Deployment Toolkit. Additional terms under GPL section 7 apply, see NOTICE.

namespace DDT.Agent.Deployment;

// Nothing picks the disk, so someone has to choose it at the machine. Nothing was erased.
public sealed class DiskChoiceException : Exception
{
    public DiskChoiceException()
    {
    }

    public DiskChoiceException(string message)
        : base(message)
    {
    }

    public DiskChoiceException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
