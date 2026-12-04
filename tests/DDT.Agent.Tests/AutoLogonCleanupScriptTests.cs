// Copyright (C) 2026 Davicloud
// SPDX-License-Identifier: GPL-3.0-or-later
// Part of DDT, the Davicloud Deployment Toolkit. Additional terms under GPL section 7 apply, see NOTICE.

using System.Diagnostics;
using System.Text;
using DDT.Agent.Sequences;
using DDT.Agent.WindowsPhase;
using Microsoft.Win32;
using Xunit;

namespace DDT.Agent.Tests;

// The decision runs with -DecideOnly against a test key in the current user's hive, so no LSA secret, task or real
// Winlogon value is touched. The test deletes the key and the script's folder.
public sealed class AutoLogonCleanupScriptTests : IDisposable
{
    private readonly string _path = $@"Software\DDT-test-{Guid.NewGuid():N}";
    private readonly string _folder = Directory.CreateTempSubdirectory("ddt-cleanup-script-").FullName;
    private readonly RegistryKey _winlogon;

    public AutoLogonCleanupScriptTests()
    {
        _winlogon = Registry.CurrentUser.CreateSubKey(_path);
    }

    public void Dispose()
    {
        _winlogon.Dispose();
        Registry.CurrentUser.DeleteSubKeyTree(_path, throwOnMissingSubKey: false);
        Directory.Delete(_folder, recursive: true);
    }

    [Fact]
    public void NamesWinlogonItsValuesTheSecretAndTheTask()
    {
        string text = AutoLogonCleanupScript.Text;

        Assert.Contains($@"'HKLM:\{DeploySession.WinlogonPath}'", text, StringComparison.Ordinal);
        Assert.Contains("GetValue('AutoAdminLogon')", text, StringComparison.Ordinal);
        Assert.Contains("GetValue('AutoLogonCount')", text, StringComparison.Ordinal);
        Assert.Contains("::Delete('DefaultPassword')", text, StringComparison.Ordinal);
        Assert.Contains($"/Delete /TN '{AutoLogonCleanupTask.Name}' /F", text, StringComparison.Ordinal);
    }

    [Fact]
    public void NoLineCanPrintAPassword()
    {
        string text = AutoLogonCleanupScript.Text;

        Assert.DoesNotContain("LsaRetrievePrivateData", text, StringComparison.Ordinal);
        Assert.DoesNotContain("GetValue('DefaultPassword')", text, StringComparison.Ordinal);
        Assert.All(
            text.Split('\n').Where(line => line.Contains("Write-", StringComparison.Ordinal)),
            line => Assert.Matches(@"^\s*Write-Output '[^'$]*'\s*$", line));
    }

    [Fact]
    public void IsUtf8WithAByteOrderMarkAndWindowsLineEnds()
    {
        byte[] file = AutoLogonCleanupScript.File();

        Assert.Equal(Encoding.UTF8.GetPreamble(), file[..3]);
        Assert.DoesNotContain("\n", Encoding.UTF8.GetString(file).Replace("\r\n", "", StringComparison.Ordinal), StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("1", 2, "not over", "1", true)]
    [InlineData("1", null, "not over", "1", false)]
    [InlineData("0", null, "over", "0", false)]
    [InlineData("1", 0, "over", "0", false)]
    public async Task DecidesWhetherTheAutomaticLogonIsOver(string autoAdminLogon, int? count, string decision, string autoAdminLogonAfter, bool countAfter)
    {
        Assert.SkipUnless(OperatingSystem.IsWindows(), "The script runs with Windows PowerShell.");

        _winlogon.SetValue("AutoAdminLogon", autoAdminLogon);

        if (count is { } value)
        {
            _winlogon.SetValue("AutoLogonCount", value, RegistryValueKind.DWord);
        }

        (int exitCode, string output) = await RunAsync();

        Assert.Equal(0, exitCode);
        Assert.Equal($"The automatic logon is {decision}.", output.Trim());
        Assert.Equal(autoAdminLogonAfter, _winlogon.GetValue("AutoAdminLogon"));
        Assert.Equal(countAfter, _winlogon.GetValue("AutoLogonCount") is not null);
        Assert.True(File.Exists(Path.Combine(_folder, AutoLogonCleanupScript.FileName)));
    }

    [Fact]
    public async Task FailsWithoutTheWinlogonKey()
    {
        Assert.SkipUnless(OperatingSystem.IsWindows(), "The script runs with Windows PowerShell.");

        Registry.CurrentUser.DeleteSubKeyTree(_path);

        (int exitCode, _) = await RunAsync();

        Assert.Equal(1, exitCode);
    }

    private async Task<(int ExitCode, string Output)> RunAsync()
    {
        string script = Path.Combine(_folder, AutoLogonCleanupScript.FileName);
        await File.WriteAllBytesAsync(script, AutoLogonCleanupScript.File(), TestContext.Current.CancellationToken);

        ProcessStartInfo start = new(WindowsScriptLauncher.PowerShellPath)
        {
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
        };

        foreach (string argument in (string[])["-NoProfile", "-NonInteractive", "-ExecutionPolicy", "Bypass", "-File", script, "-WinlogonKey", $@"HKCU:\{_path}", "-DecideOnly"])
        {
            start.ArgumentList.Add(argument);
        }

        using Process process = Process.Start(start) ?? throw new InvalidOperationException("PowerShell did not start.");
        Task<string> error = process.StandardError.ReadToEndAsync(TestContext.Current.CancellationToken);
        string output = await process.StandardOutput.ReadToEndAsync(TestContext.Current.CancellationToken);
        await process.WaitForExitAsync(TestContext.Current.CancellationToken);
        _ = await error;

        return (process.ExitCode, output);
    }
}
