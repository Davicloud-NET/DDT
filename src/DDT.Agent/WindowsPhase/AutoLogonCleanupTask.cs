// Copyright (C) 2026 Davicloud
// SPDX-License-Identifier: GPL-3.0-or-later
// Part of DDT, the Davicloud Deployment Toolkit. Additional terms under GPL section 7 apply, see NOTICE.

using System.Xml.Linq;

namespace DDT.Agent.WindowsPhase;

// The cleanup task as Task Scheduler XML: SYSTEM runs the script a minute after each start of Windows and each logon.
public static class AutoLogonCleanupTask
{
    public const string Name = "DDT automatic logon cleanup";

    public const string SystemSid = "S-1-5-18";

    public static readonly XNamespace Namespace = "http://schemas.microsoft.com/windows/2004/02/mit/task";

    public static string Arguments(string script) => $"-NoProfile -NonInteractive -ExecutionPolicy Bypass -File \"{script}\"";

    public static XDocument Xml(string powerShell, string script)
    {
        XNamespace task = Namespace;

        return new XDocument(
            new XDeclaration("1.0", "UTF-16", null),
            new XElement(
                task + "Task",
                new XAttribute("version", "1.2"),
                new XElement(
                    task + "RegistrationInfo",
                    new XElement(task + "Author", "DDT"),
                    new XElement(task + "Description", "Deletes the automatic logon's password once Windows has used up the automatic logons."),
                    new XElement(task + "URI", @"\" + Name)),
                new XElement(
                    task + "Triggers",
                    new XElement(task + "BootTrigger", new XElement(task + "Enabled", "true"), new XElement(task + "Delay", "PT1M")),
                    new XElement(task + "LogonTrigger", new XElement(task + "Enabled", "true"), new XElement(task + "Delay", "PT1M"))),
                new XElement(
                    task + "Principals",
                    new XElement(
                        task + "Principal",
                        new XAttribute("id", "System"),
                        new XElement(task + "UserId", SystemSid),
                        new XElement(task + "RunLevel", "HighestAvailable"))),
                Settings(task),
                new XElement(
                    task + "Actions",
                    new XAttribute("Context", "System"),
                    new XElement(
                        task + "Exec",
                        new XElement(task + "Command", powerShell),
                        new XElement(task + "Arguments", Arguments(script))))));
    }

    private static XElement Settings(XNamespace task) => new(
        task + "Settings",
        new XElement(task + "MultipleInstancesPolicy", "IgnoreNew"),
        new XElement(task + "DisallowStartIfOnBatteries", "false"),
        new XElement(task + "StopIfGoingOnBatteries", "false"),
        new XElement(task + "AllowHardTerminate", "true"),
        new XElement(task + "StartWhenAvailable", "true"),
        new XElement(task + "RunOnlyIfNetworkAvailable", "false"),
        new XElement(
            task + "IdleSettings",
            new XElement(task + "StopOnIdleEnd", "false"),
            new XElement(task + "RestartOnIdle", "false")),
        new XElement(task + "AllowStartOnDemand", "true"),
        new XElement(task + "Enabled", "true"),
        new XElement(task + "Hidden", "false"),
        new XElement(task + "RunOnlyIfIdle", "false"),
        new XElement(task + "WakeToRun", "false"),
        new XElement(task + "ExecutionTimeLimit", "PT10M"));
}
