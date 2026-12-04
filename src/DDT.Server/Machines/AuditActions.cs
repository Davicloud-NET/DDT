// Copyright (C) 2026 Davicloud
// SPDX-License-Identifier: GPL-3.0-or-later
// Part of DDT, the Davicloud Deployment Toolkit. Additional terms under GPL section 7 apply, see NOTICE.

namespace DDT.Server.Machines;

public static class AuditActions
{
    public const string MachineRegistered = "machine.registered";
    public const string MachineReregistered = "machine.reregistered";
    public const string MachineSignedIn = "machine.signed-in";
    public const string MachineApproved = "machine.approved";
    public const string MachineRejected = "machine.rejected";
    public const string MachineRemoved = "machine.removed";

    // Name the key ID, never the password.
    public const string RecoveryKeyRecorded = "recovery-key.recorded";
    public const string RecoveryKeyRevealed = "recovery-key.revealed";
    public const string RecoveryKeyDeleted = "recovery-key.deleted";

    // A machine said that it restarts into the other boot environment.
    public const string MachineEnvironmentRequested = "machine.environment-requested";
    public const string ImageUploaded = "image.uploaded";
    public const string ImageDeleted = "image.deleted";
    public const string DeploymentAssigned = "deployment.assigned";
    public const string DeploymentCancelled = "deployment.cancelled";
    public const string DeploymentStarted = "deployment.started";
    public const string DeploymentDone = "deployment.done";
    public const string DeploymentFailed = "deployment.failed";
    public const string DeploymentSecretRead = "deployment.secret-read";
    public const string DeploymentResumed = "deployment.resumed";
    public const string DeploymentRunTokenRefused = "deployment.run-token-refused";

    // A start from the network the server counted while the run goes on in the installed Linux.
    public const string DeploymentDetoured = "deployment.detoured";

    // Names the inputs only, never an answer.
    public const string DeploymentInputsAnswered = "deployment.inputs-answered";

    // Someone continued a run that waits at a Pause step.
    public const string DeploymentContinued = "deployment.continued";
    public const string CertificateAnchorAcknowledged = "certificate.anchor-acknowledged";
    public const string DomainJoinChecked = "domain.join-checked";
    public const string SequenceCreated = "sequence.created";
    public const string SequenceChanged = "sequence.changed";
    public const string SequenceDeleted = "sequence.deleted";
    public const string PackageUploaded = "package.uploaded";
    public const string ImportStarted = "image.import-started";
    public const string PackageChanged = "package.changed";
    public const string PackageDeleted = "package.deleted";
    public const string RuleCreated = "rule.created";
    public const string RuleChanged = "rule.changed";
    public const string RuleDeleted = "rule.deleted";
    public const string RuleReordered = "rule.reordered";

    // Machine roles, which rules give machines. Not user roles.
    public const string RoleCreated = "role.created";
    public const string RoleChanged = "role.changed";
    public const string RoleDeleted = "role.deleted";
    public const string UserCreated = "user.created";
    public const string UserChanged = "user.changed";
    public const string UserDisabled = "user.disabled";
    public const string UserEnabled = "user.enabled";
    public const string UserDeleted = "user.deleted";
    public const string UserPasswordReset = "user.password-reset";
    public const string UserTwoFactorReset = "user.two-factor-reset";
    public const string TokenCreated = "token.created";
    public const string TokenRevoked = "token.revoked";
    public const string SettingsImported = "settings.imported";
    public const string SettingsChanged = "settings.changed";
    public const string SettingsRefused = "settings.refused";
    public const string SettingsReset = "settings.reset";
    public const string SettingsApplied = "settings.applied";
    public const string SettingsApplyFailed = "settings.apply-failed";
    public const string AgentUploaded = "agent.uploaded";
    public const string ConsoleUploaded = "console.uploaded";
    public const string AgentUploadRemoved = "agent.upload-removed";
    public const string ConsoleUploadRemoved = "console.upload-removed";
    public const string LinuxAgentUploaded = "agent.linux.uploaded";
    public const string LinuxAgentUploadRemoved = "agent.linux.upload-removed";
    public const string LinuxConsoleUploaded = "console.linux.uploaded";
    public const string LinuxConsoleUploadRemoved = "console.linux.upload-removed";
    public const string BootImageBuildStarted = "boot-image.build-started";
    public const string BootImageBuildChosen = "boot-image.build-chosen";
    public const string AdkInstallStarted = "boot-image.adk-install-started";
    public const string BootImageBuilderDownloaded = "boot-image.builder-downloaded";
    public const string DhcpOptionsSet = "netboot.dhcp-options-set";
    public const string DhcpPxeOn = "netboot.dhcp-pxe-on";
    public const string DhcpPxeOff = "netboot.dhcp-pxe-off";
    public const string WdsReplaced = "netboot.wds-replaced";
    public const string WdsRestored = "netboot.wds-restored";
    public const string WdsBootImageAdded = "netboot.wds-boot-image-added";
    public const string BootImageUploaded = "boot-image.uploaded";
    public const string ConsoleLogoUploaded = "console.logo.uploaded";
    public const string ConsoleLogoRemoved = "console.logo.removed";
    public const string AdministratorCreated = "administrator.created";

    // A start put back the backup from before a failed update.
    public const string DatabaseRestored = "database.restored";

    public const string CertificateReplaced = "certificate.replaced";
    public const string CertificateConfirmed = "certificate.confirmed";
    public const string CertificateRolledBack = "certificate.rolled-back";
    public const string AccountCreated = "account.created";
    public const string AccountChanged = "account.changed";
    public const string AccountDeleted = "account.deleted";
    public const string AccountRefused = "account.refused";
    public const string ApplicationCreated = "application.created";
    public const string ApplicationChanged = "application.changed";
    public const string ApplicationDeleted = "application.deleted";
    public const string ApplicationBundleCreated = "application.bundle-created";
    public const string ApplicationBundleChanged = "application.bundle-changed";
    public const string ApplicationBundleDeleted = "application.bundle-deleted";
}
