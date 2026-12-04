// Copyright (C) 2026 Davicloud
// SPDX-License-Identifier: GPL-3.0-or-later
// Part of DDT, the Davicloud Deployment Toolkit. Additional terms under GPL section 7 apply, see NOTICE.

using System.Text;
using DDT.Agent.Deployment;
using DDT.Agent.Sequences;

namespace DDT.Agent.WindowsPhase;

// Registers the cleanup task with schtasks.exe from an XML file next to the script, which it deletes after.
public sealed class SchtasksCleanupRegistration(IToolRunner tools) : IAutoLogonCleanupRegistration
{
    public static string SchtasksPath => Path.Combine(Environment.SystemDirectory, "schtasks.exe");

    public static string XmlPathFor(string script) => Path.ChangeExtension(script, ".xml");

    public async Task RegisterAsync(string script, CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrEmpty(script);

        string xml = XmlPathFor(script);

        // schtasks reads the file in the encoding its declaration names.
        using (StreamWriter writer = new(xml, append: false, Encoding.Unicode))
        {
            AutoLogonCleanupTask.Xml(WindowsScriptLauncher.PowerShellPath, script).Save(writer);
        }

        try
        {
            await tools.RunAsync(SchtasksPath, ["/Create", "/TN", AutoLogonCleanupTask.Name, "/XML", xml, "/F"], cancellationToken).ConfigureAwait(false);
        }
        finally
        {
            File.Delete(xml);
        }
    }
}
