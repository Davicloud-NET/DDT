// Copyright (C) 2026 Davicloud
// SPDX-License-Identifier: GPL-3.0-or-later
// Part of DDT, the Davicloud Deployment Toolkit. Additional terms under GPL section 7 apply, see NOTICE.

using System.Text;
using System.Xml.Linq;
using DDT.Agent.Deployment;
using DDT.Agent.Sequences;
using DDT.Agent.WindowsPhase;
using Xunit;

namespace DDT.Agent.Tests;

public sealed class AutoLogonCleanupTaskTests
{
    private const string PowerShell = @"C:\Windows\System32\WindowsPowerShell\v1.0\powershell.exe";
    private const string Script = @"C:\Program Data\DDT\First Logon\AutoLogonCleanup.ps1";

    private static readonly XNamespace s_task = AutoLogonCleanupTask.Namespace;

    private static XElement Definition => Root(AutoLogonCleanupTask.Xml(PowerShell, Script));

    private static XElement Root(XDocument document) => document.Root ?? throw new InvalidOperationException("The XML has no root.");

    private static XElement Element(XElement parent, params string[] path) =>
        path.Aggregate(parent, (element, name) => element.Element(s_task + name) ?? throw new InvalidOperationException($"{name} is missing."));

    [Fact]
    public void RunsAsSystemWithTheHighestRights()
    {
        XElement principal = Element(Definition, "Principals", "Principal");

        Assert.Equal("S-1-5-18", Element(principal, "UserId").Value);
        Assert.Equal("HighestAvailable", Element(principal, "RunLevel").Value);
        Assert.Equal((string?)principal.Attribute("id"), (string?)Element(Definition, "Actions").Attribute("Context"));
    }

    [Fact]
    public void StartsAMinuteAfterEachStartOfWindowsAndEachLogonOfAnyone()
    {
        XElement triggers = Element(Definition, "Triggers");

        Assert.Equal(["BootTrigger", "LogonTrigger"], triggers.Elements().Select(trigger => trigger.Name.LocalName));
        Assert.All(triggers.Elements(), trigger => Assert.Equal("PT1M", Element(trigger, "Delay").Value));
        Assert.Null(Element(triggers, "LogonTrigger").Element(s_task + "UserId"));
    }

    [Fact]
    public void RunsTheScriptWithWindowsPowerShell()
    {
        XElement exec = Element(Definition, "Actions", "Exec");

        Assert.Equal(PowerShell, Element(exec, "Command").Value);
        Assert.Equal($"-NoProfile -NonInteractive -ExecutionPolicy Bypass -File \"{Script}\"", Element(exec, "Arguments").Value);
    }

    [Fact]
    public void RunsOnBatteryForTenMinutesAtMostAndCatchesUpAMissedStart()
    {
        XElement settings = Element(Definition, "Settings");

        Assert.Equal("false", Element(settings, "DisallowStartIfOnBatteries").Value);
        Assert.Equal("false", Element(settings, "StopIfGoingOnBatteries").Value);
        Assert.Equal("false", Element(settings, "RunOnlyIfIdle").Value);
        Assert.Equal("true", Element(settings, "StartWhenAvailable").Value);
        Assert.Equal("PT10M", Element(settings, "ExecutionTimeLimit").Value);
    }

    [Fact]
    public async Task RegistersTheTaskFromAUtf16FileItDeletesAfter()
    {
        string folder = Directory.CreateTempSubdirectory("ddt-cleanup-task-").FullName;

        try
        {
            string script = Path.Combine(folder, AutoLogonCleanupScript.FileName);
            string xml = SchtasksCleanupRegistration.XmlPathFor(script);
            RecordingToolRunner tools = new();
            string written = "";
            tools.Answer = (_, _) =>
            {
                byte[] bytes = File.ReadAllBytes(xml);
                Assert.Equal(Encoding.Unicode.GetPreamble(), bytes[..2]);
                written = Encoding.Unicode.GetString(bytes, 2, bytes.Length - 2);

                return [];
            };

            await new SchtasksCleanupRegistration(tools).RegisterAsync(script, TestContext.Current.CancellationToken);

            Assert.Equal(
                [RecordingToolRunner.CommandLine(SchtasksCleanupRegistration.SchtasksPath, "/Create", "/TN", AutoLogonCleanupTask.Name, "/XML", xml, "/F")],
                tools.Calls);
            Assert.StartsWith("<?xml version=\"1.0\" encoding=\"utf-16\"?>", written, StringComparison.Ordinal);
            Assert.Equal(WindowsScriptLauncher.PowerShellPath, Element(Root(XDocument.Parse(written)), "Actions", "Exec", "Command").Value);
            Assert.False(File.Exists(xml));
        }
        finally
        {
            Directory.Delete(folder, recursive: true);
        }
    }

    [Fact]
    public async Task DeletesTheFileWhenSchtasksFails()
    {
        string folder = Directory.CreateTempSubdirectory("ddt-cleanup-task-").FullName;

        try
        {
            string script = Path.Combine(folder, AutoLogonCleanupScript.FileName);
            RecordingToolRunner tools = new() { Answer = (_, _) => throw new DeploymentStepException("schtasks.exe exited with code 1.") };

            await Assert.ThrowsAsync<DeploymentStepException>(
                () => new SchtasksCleanupRegistration(tools).RegisterAsync(script, TestContext.Current.CancellationToken));

            Assert.Empty(Directory.GetFiles(folder));
        }
        finally
        {
            Directory.Delete(folder, recursive: true);
        }
    }
}
