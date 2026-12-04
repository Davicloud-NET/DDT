// Copyright (C) 2026 Davicloud
// SPDX-License-Identifier: GPL-3.0-or-later
// Part of DDT, the Davicloud Deployment Toolkit. Additional terms under GPL section 7 apply, see NOTICE.

using System.Text;

namespace DDT.Agent.WindowsPhase;

// Deletes the automatic logon's LSA secret once Winlogon has used up the logons, then the task and itself. Winlogon
// leaves the secret behind. AutoAdminLogon 1 without AutoLogonCount is an unlimited automatic logon: never over.
public static class AutoLogonCleanupScript
{
    public const string FileName = "AutoLogonCleanup.ps1";

    public const string SecretName = "DefaultPassword";

    public const string Text = $$"""
        <#
        .SYNOPSIS
        Deletes the automatic logon's password, an LSA secret, once Winlogon has used up the automatic logons.

        .DESCRIPTION
        While the automatic logon is not over it changes nothing. Once it is over it deletes the secret, the task
        "{{AutoLogonCleanupTask.Name}}", this script and its folder when empty. Any failure exits with 1 and leaves the
        task and the script for the next try.

        .PARAMETER WinlogonKey
        The Winlogon key.

        .PARAMETER DecideOnly
        Decides and finishes the Winlogon values, but leaves the secret, the task and the files alone.
        #>
        [CmdletBinding()]
        param(
            [string]$WinlogonKey = 'HKLM:\{{DeploySession.WinlogonPath}}',
            [switch]$DecideOnly
        )

        Set-StrictMode -Version Latest
        $ErrorActionPreference = 'Stop'

        $secret = @'
        using System;
        using System.Runtime.InteropServices;

        public static class DdtAutoLogonSecret
        {
            [StructLayout(LayoutKind.Sequential)]
            private struct LsaUnicodeString
            {
                public ushort Length;
                public ushort MaximumLength;
                public IntPtr Buffer;
            }

            [StructLayout(LayoutKind.Sequential)]
            private struct LsaObjectAttributes
            {
                public int Length;
                public IntPtr RootDirectory;
                public IntPtr ObjectName;
                public uint Attributes;
                public IntPtr SecurityDescriptor;
                public IntPtr SecurityQualityOfService;
            }

            [DllImport("advapi32.dll")]
            private static extern uint LsaOpenPolicy(IntPtr systemName, ref LsaObjectAttributes attributes, uint access, out IntPtr policy);

            [DllImport("advapi32.dll")]
            private static extern uint LsaStorePrivateData(IntPtr policy, ref LsaUnicodeString keyName, IntPtr privateData);

            [DllImport("advapi32.dll")]
            private static extern uint LsaClose(IntPtr policy);

            [DllImport("advapi32.dll")]
            private static extern int LsaNtStatusToWinError(uint status);

            // 0 once the secret is gone, else a Win32 error. Null data deletes the secret.
            public static int Delete(string name)
            {
                LsaObjectAttributes attributes = new LsaObjectAttributes();
                attributes.Length = Marshal.SizeOf(typeof(LsaObjectAttributes));
                IntPtr policy;
                uint status = LsaOpenPolicy(IntPtr.Zero, ref attributes, 0x24, out policy);

                if (status != 0)
                {
                    return LsaNtStatusToWinError(status);
                }

                IntPtr buffer = Marshal.StringToHGlobalUni(name);

                try
                {
                    LsaUnicodeString key = new LsaUnicodeString();
                    key.Buffer = buffer;
                    key.Length = (ushort)(name.Length * 2);
                    key.MaximumLength = (ushort)(name.Length * 2 + 2);
                    status = LsaStorePrivateData(policy, ref key, IntPtr.Zero);

                    return status == 0xC0000034 ? 0 : LsaNtStatusToWinError(status);
                }
                finally
                {
                    Marshal.FreeHGlobal(buffer);
                    LsaClose(policy);
                }
            }
        }
        '@

        function Remove-AutoLogonSecret {
            Add-Type -TypeDefinition $secret
            $errorCode = [DdtAutoLogonSecret]::Delete('{{SecretName}}')

            if ($errorCode -ne 0) {
                throw "The LSA secret {{SecretName}} could not be deleted (error $errorCode)."
            }
        }

        function Remove-CleanupTask {
            & (Join-Path ([Environment]::SystemDirectory) 'schtasks.exe') /Delete /TN '{{AutoLogonCleanupTask.Name}}' /F | Out-Null

            if ($LASTEXITCODE -ne 0) {
                throw "schtasks could not delete the task (exit code $LASTEXITCODE)."
            }
        }

        # The DDT folder above goes too once it is empty. The first-logon commands' script may still be there.
        function Remove-CleanupScript {
            Remove-Item -LiteralPath $PSCommandPath -Force

            foreach ($folder in @($PSScriptRoot, (Split-Path -Parent $PSScriptRoot))) {
                if (@(Get-ChildItem -LiteralPath $folder -Force).Count -gt 0) {
                    break
                }

                Remove-Item -LiteralPath $folder -Force
            }
        }

        try {
            $winlogon = Get-Item -LiteralPath $WinlogonKey
            $autoAdminLogon = [string]$winlogon.GetValue('AutoAdminLogon')
            $count = $winlogon.GetValue('AutoLogonCount')
            $usedUp = $null -ne $count -and [string]$count -eq '0'

            if ($autoAdminLogon -eq '1' -and -not $usedUp) {
                Write-Output 'The automatic logon is not over.'
                exit 0
            }

            # What Winlogon does at the next start, so no logon is tried without the secret.
            if ($autoAdminLogon -eq '1') {
                Set-ItemProperty -LiteralPath $WinlogonKey -Name 'AutoAdminLogon' -Value '0'
                Remove-ItemProperty -LiteralPath $WinlogonKey -Name 'AutoLogonCount'
            }

            Write-Output 'The automatic logon is over.'

            if ($DecideOnly) {
                exit 0
            }

            Remove-AutoLogonSecret
            Remove-CleanupTask
            Remove-CleanupScript
            exit 0
        }
        catch {
            [Console]::Error.WriteLine($_.Exception.Message)
            exit 1
        }

        """;

    // Windows PowerShell 5.1 reads a file without a byte order mark as ANSI.
    public static byte[] File() => [.. Encoding.UTF8.GetPreamble(), .. Encoding.UTF8.GetBytes(Text.ReplaceLineEndings("\r\n"))];
}
