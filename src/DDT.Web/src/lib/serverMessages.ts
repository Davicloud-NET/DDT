// Copyright (C) 2026 Davicloud
// SPDX-License-Identifier: GPL-3.0-or-later
// Part of DDT, the Davicloud Deployment Toolkit. Additional terms under GPL section 7 apply, see NOTICE.

// Written by scripts/server-messages.mjs from scripts/server-messages.json, which the server writes from its
// catalog. Change src/DDT.Contracts/Messages/ServerMessages.cs, run the server's tests, then npm run messages.

import type { MessageDescriptor } from "@lingui/core";
import { msg } from "@lingui/core/macro";

export const serverMessages: Readonly<Record<string, MessageDescriptor>> = {
  "account.apiTokenCannotChange": msg({
    context: "account.apiTokenCannotChange",
    message: "An API token cannot change the account it belongs to. Sign in on the web to do this.",
  }),
  "account.codeNotValid": msg({
    context: "account.codeNotValid",
    message: "That code is not valid.",
  }),
  "account.codeNotValidCheckTime": msg({
    context: "account.codeNotValidCheckTime",
    message: "That code is not valid. Check the time on the device generating it.",
  }),
  "account.noExternalSignIn": msg({
    context: "account.noExternalSignIn",
    message: "No external sign in is in progress.",
  }),
  "account.noPassword": msg({
    context: "account.noPassword",
    message: "This account signs in through single sign-on and has no password in DDT.",
  }),
  "account.passwordInDirectory": msg({
    context: "account.passwordInDirectory",
    message: "This account is managed by the directory. Change the password there.",
  }),
  "application.bundleInUse": msg({
    context: "application.bundleInUse",
    message: "This bundle is used by {users}. Take it out there first.",
  }),
  "application.bundleMembers": msg({
    context: "application.bundleMembers",
    message: "A bundle holds 1 to {max} applications.",
  }),
  "application.changedMeanwhile": msg({
    context: "application.changedMeanwhile",
    message: "Someone changed it meanwhile. Look at it again.",
  }),
  "application.commandLength": msg({
    context: "application.commandLength",
    message: "The command can have at most {max} characters and no line breaks.",
  }),
  "application.commandNotUsed": msg({
    context: "application.commandNotUsed",
    message: "{kind, select, Msix {An MSIX package} other {A winget package}} needs no command. Leave it empty.",
  }),
  "application.commandRequired": msg({
    context: "application.commandRequired",
    message: "Enter the command that installs the application.",
  }),
  "application.dependencyCycle": msg({
    context: "application.dependencyCycle",
    message: "These applications depend on each other in a circle: {path}.",
  }),
  "application.dependencyGone": msg({
    context: "application.dependencyGone",
    message: "{application} depends on an application that is no longer in the library.",
  }),
  "application.dependsOnItself": msg({
    context: "application.dependsOnItself",
    message: "An application cannot depend on itself.",
  }),
  "application.detectionPath": msg({
    context: "application.detectionPath",
    message: "Enter the full path of a file, such as {example}, in at most {max} characters.",
  }),
  "application.detectionVersion": msg({
    context: "application.detectionVersion",
    message: "Enter a version of 1 to 4 numbers up to 65535, such as 1.2.3.4, or leave it empty.",
  }),
  "application.filesGone": msg({
    context: "application.filesGone",
    message: "The uploaded files are no longer on the server. Upload them again.",
  }),
  "application.filesInUse": msg({
    context: "application.filesInUse",
    message: "Machines are installing these files or are waiting to. Cancel those runs or let them finish first.",
  }),
  "application.filesNotUsed": msg({
    context: "application.filesNotUsed",
    message: "A winget package has no files. Remove them.",
  }),
  "application.filesRequired": msg({
    context: "application.filesRequired",
    message: "Upload the MSIX package.",
  }),
  "application.gone": msg({
    context: "application.gone",
    message: "This application is no longer in the library.",
  }),
  "application.inUse": msg({
    context: "application.inUse",
    message: "This application is used by {users}. Take it out there first.",
  }),
  "application.kind": msg({
    context: "application.kind",
    message: "Choose the kind of application.",
  }),
  "application.listedTwice": msg({
    context: "application.listedTwice",
    message: "This application is listed twice.",
  }),
  "application.msixNone": msg({
    context: "application.msixNone",
    message: "The files hold no MSIX or Appx package.",
  }),
  "application.msixOnlyFrameworks": msg({
    context: "application.msixOnlyFrameworks",
    message: "The files hold only framework packages. Add the package that uses them.",
  }),
  "application.msixTooMany": msg({
    context: "application.msixTooMany",
    message: "The files hold more than {max} packages.",
  }),
  "application.msixTwoLicenses": msg({
    context: "application.msixTwoLicenses",
    message: "The files hold more than one licence: {files}. Keep one.",
  }),
  "application.msixTwoMains": msg({
    context: "application.msixTwoMains",
    message: "The files hold more than one main package: {packages}. Keep one.",
  }),
  "application.msixUnreadable": msg({
    context: "application.msixUnreadable",
    message: "{file} is no MSIX or Appx package that can be read.",
  }),
  "application.nameSemicolon": msg({
    context: "application.nameSemicolon",
    message: "The name cannot contain a semicolon.",
  }),
  "application.nameTaken": msg({
    context: "application.nameTaken",
    message: "An application or bundle is already called {name}.",
  }),
  "application.packageFamily": msg({
    context: "application.packageFamily",
    message: "Enter the package family name, such as {example}.",
  }),
  "application.productCode": msg({
    context: "application.productCode",
    message: "Enter the product code as a GUID, such as {example}.",
  }),
  "application.publisherLength": msg({
    context: "application.publisherLength",
    message: "The publisher can have at most {max} characters and no control characters.",
  }),
  "application.tooManyDependencies": msg({
    context: "application.tooManyDependencies",
    message: "An application can depend on at most {max} others.",
  }),
  "application.uninstallKey": msg({
    context: "application.uninstallKey",
    message: "Enter the key name under Uninstall without a path, in at most {max} characters.",
  }),
  "application.versionLength": msg({
    context: "application.versionLength",
    message: "The version can have at most {max} characters and no control characters.",
  }),
  "application.wingetId": msg({
    context: "application.wingetId",
    message: "Enter the winget ID, such as Mozilla.Firefox, in at most {max} characters.",
  }),
  "application.wingetNotUsed": msg({
    context: "application.wingetNotUsed",
    message: "Only a winget package has a winget ID and version. Leave them empty.",
  }),
  "application.wingetVersion": msg({
    context: "application.wingetVersion",
    message: "Enter the version as winget shows it, in at most {max} characters, or leave it empty.",
  }),
  "audit.rangeEnd": msg({
    context: "audit.rangeEnd",
    message: "The end of the range must come after its start.",
  }),
  "autopilot.noHash": msg({
    context: "autopilot.noHash",
    message: "No hardware hash was collected from this machine yet.",
  }),
  "autopilot.noHashes": msg({
    context: "autopilot.noHashes",
    message: "None of these machines has a hardware hash.",
  }),
  "autopilot.notSetUp": msg({
    context: "autopilot.notSetUp",
    message: "Autopilot uploads are not set up. Enter the tenant, the client ID and the client secret in the Autopilot settings.",
  }),
  "autopilot.tooMany": msg({
    context: "autopilot.tooMany",
    message: "Intune imports at most {max} devices from one file.",
  }),
  "bootImage.busy": msg({
    context: "bootImage.busy",
    message: "A build or an install of the ADK is running already. Wait for it to end.",
  }),
  "bootImage.keyboardLayout": msg({
    context: "bootImage.keyboardLayout",
    message: "Takes an input locale and a keyboard layout, such as 0407:00000407 for German.",
  }),
  "bootImage.noAdk": msg({
    context: "bootImage.noAdk",
    message: "The Windows ADK with its Windows PE add-on is not installed on this server. Install it first.",
  }),
  "bootImage.noBuilder": msg({
    context: "bootImage.noBuilder",
    message: "This server came without the build script or the agent, so it has no builder to hand out. A release has both.",
  }),
  "bootImage.noHelper": msg({
    context: "bootImage.noHelper",
    message: "This server cannot build the boot image itself: the DDT Helper service does not answer. DDT's installer for Windows sets it up. On another server, build with Build-BootImage.ps1 on a Windows PC.",
  }),
  "bootImage.noRoot": msg({
    context: "bootImage.noRoot",
    message: "DDT has no root certificate of its own yet, which the boot image has to trust. Generate one under Server, Certificate.",
  }),
  "bootImage.noSuchBuild": msg({
    context: "bootImage.noSuchBuild",
    message: "The boot directory holds no such build.",
  }),
  "bootImage.oldAdk": msg({
    context: "bootImage.oldAdk",
    message: "The Windows PE add-on on this server is {version}, and the boot image needs {oldest} or later.",
  }),
  "bootImage.uploadBroken": msg({
    context: "bootImage.uploadBroken",
    message: "The upload is no boot image build: its zip, its boot.wim or its description cannot be read.",
  }),
  "bootImage.uploadMissingFile": msg({
    context: "bootImage.uploadMissingFile",
    message: "The upload is no boot image build: it has no {file}.",
  }),
  "bootImage.uploadStrayFile": msg({
    context: "bootImage.uploadStrayFile",
    message: "The upload is no boot image build: {file} is outside Boot, EFI and x64.",
  }),
  "bootImage.uploadToken": msg({
    context: "bootImage.uploadToken",
    message: "The builder's token is unknown, has expired or uploaded a boot image already. Download the builder again.",
  }),
  "bootImage.uploadTooLarge": msg({
    context: "bootImage.uploadTooLarge",
    message: "The boot image is larger than {max} MB.",
  }),
  "bootImage.windowSize": msg({
    context: "bootImage.windowSize",
    message: "Must be between 1 and {max}.",
  }),
  "common.descriptionLength": msg({
    context: "common.descriptionLength",
    message: "The description can have at most {max} characters.",
  }),
  "common.nameLength": msg({
    context: "common.nameLength",
    message: "The name must have 1 to {max} characters and no control characters.",
  }),
  "common.sentences": msg({
    context: "common.sentences",
    message: "{first} {rest}",
  }),
  "computerName.characters": msg({
    context: "computerName.characters",
    message: "A computer name can hold only the letters A to Z, digits and hyphens.",
  }),
  "computerName.digitsOnly": msg({
    context: "computerName.digitsOnly",
    message: "A computer name cannot consist of digits only.",
  }),
  "computerName.empty": msg({
    context: "computerName.empty",
    message: "Enter a computer name.",
  }),
  "computerName.endsWithHyphen": msg({
    context: "computerName.endsWithHyphen",
    message: "A computer name cannot end with a hyphen.",
  }),
  "computerName.startsWithHyphen": msg({
    context: "computerName.startsWithHyphen",
    message: "A computer name cannot start with a hyphen.",
  }),
  "computerName.tooLong": msg({
    context: "computerName.tooLong",
    message: "A computer name can have at most {max} characters.",
  }),
  "deployment.alreadyHasRun": msg({
    context: "deployment.alreadyHasRun",
    message: "This machine already has a run. Cancel it before assigning another sequence.",
  }),
  "deployment.answerAskedElsewhere": msg({
    context: "deployment.answerAskedElsewhere",
    message: "{where, select, web {{label} is asked on the web, not at the machine.} other {{label} is asked at the machine, not on the web.}}",
  }),
  "deployment.answerNoInput": msg({
    context: "deployment.answerNoInput",
    message: "An answer names no input. Load the page again.",
  }),
  "deployment.answerNotAChoice": msg({
    context: "deployment.answerNotAChoice",
    message: "''{value}'' is not one of the choices of {label}.",
  }),
  "deployment.answerTooLong": msg({
    context: "deployment.answerTooLong",
    message: "{label} takes at most {max} characters.",
  }),
  "deployment.answerTwice": msg({
    context: "deployment.answerTwice",
    message: "{label} is answered twice. Give one answer.",
  }),
  "deployment.answerUnknown": msg({
    context: "deployment.answerUnknown",
    message: "The sequence asks nothing called {name}. Load the page again.",
  }),
  "deployment.answerYesNo": msg({
    context: "deployment.answerYesNo",
    message: "{label} is answered with yes or no.",
  }),
  "deployment.applicationCycle": msg({
    context: "deployment.applicationCycle",
    message: "The applications {step} installs depend on each other in a circle: {path}.",
  }),
  "deployment.applicationDependencyGone": msg({
    context: "deployment.applicationDependencyGone",
    message: "{application}, which {step} installs, depends on an application that is no longer in the library.",
  }),
  "deployment.applicationFilesGone": msg({
    context: "deployment.applicationFilesGone",
    message: "The files of {application}, which {step} installs, are no longer in the library.",
  }),
  "deployment.applicationUnknown": msg({
    context: "deployment.applicationUnknown",
    message: "{step} is to install {name}, which is no application or bundle in the library.",
  }),
  "deployment.approveThenChooseDisk": msg({
    context: "deployment.approveThenChooseDisk",
    message: "{sequence} erases a disk, and this machine has more than one. Approve it without a sequence, then sign in at it and choose the disk there.",
  }),
  "deployment.approveThenName": msg({
    context: "deployment.approveThenName",
    message: "{sequence} {use, select, domain {joins the domain} other {names the machine in its cloud-init seed}}, and this machine has no name yet. Approve it without a sequence, then assign the sequence with a computer name.",
  }),
  "deployment.approveThenNameValue": msg({
    context: "deployment.approveThenNameValue",
    message: "{sequence} names the machine with its ComputerName value, and nothing gives this machine one yet. Approve it without a sequence, then assign the sequence with a computer name.",
  }),
  "deployment.enterComputerName": msg({
    context: "deployment.enterComputerName",
    message: "Enter a computer name. {use}",
  }),
  "deployment.erasesOneOfManyDisks": msg({
    context: "deployment.erasesOneOfManyDisks",
    message: "{sequence} erases a disk, and this machine has more than one. Sign in at it and choose the disk there.",
  }),
  "deployment.historyCursor": msg({
    context: "deployment.historyCursor",
    message: "The cursor is not one this server handed out. Start again from the first page.",
  }),
  "deployment.joinsDomainUnderName": msg({
    context: "deployment.joinsDomainUnderName",
    message: "The sequence joins the machine to the domain under this name.",
  }),
  "deployment.machineRejected": msg({
    context: "deployment.machineRejected",
    message: "The machine was rejected, so it cannot be given a sequence. Assign the sequence to another machine.",
  }),
  "deployment.machineRetired": msg({
    context: "deployment.machineRetired",
    message: "The machine was retired, so it cannot be given a sequence. Assign the sequence to another machine.",
  }),
  "deployment.machineRunning": msg({
    context: "deployment.machineRunning",
    message: "The machine is running a task sequence. Stop that run before assigning another sequence.",
  }),
  "deployment.notStartingWithSecureBoot": msg({
    context: "deployment.notStartingWithSecureBoot",
    message: "{image} {starting, select, maybe {may not start} other {will not start}} with Secure Boot on, and this machine has Secure Boot on. Allow it for this run, or turn Secure Boot off in the machine's firmware first.",
  }),
  "deployment.nothingToEnd": msg({
    context: "deployment.nothingToEnd",
    message: "This machine has no run that is assigned or running. Load the page again to see its current state.",
  }),
  "deployment.rulesNoLongerChoose": msg({
    context: "deployment.rulesNoLongerChoose",
    message: "The rules no longer choose that sequence for this machine. {explanation} Look at the machine again.",
  }),
  "deployment.seedNamesMachine": msg({
    context: "deployment.seedNamesMachine",
    message: "The sequence's cloud-init seed gives the machine this name.",
  }),
  "deployment.sequenceGone": msg({
    context: "deployment.sequenceGone",
    message: "The sequence no longer exists. Load the page again and choose another sequence.",
  }),
  "deployment.sequenceHasProblems": msg({
    context: "deployment.sequenceHasProblems",
    message: "{count, plural, one {{sequence} has a problem, so it cannot run. Fix it on the sequence's page first.} other {{sequence} has # problems, so it cannot run. Fix them on the sequence's page first.}}",
  }),
  "deployment.settingsHaveProblems": msg({
    context: "deployment.settingsHaveProblems",
    message: "The deployment settings have problems, so no run starts until an administrator fixes them on the settings page: {problems}",
  }),
  "deployment.signerChooses": msg({
    context: "deployment.signerChooses",
    message: "{signer} signed in at the machine and chooses its sequence there. Approve it without a sequence.",
  }),
  "deployment.untrustedCaWithSecureBoot": msg({
    context: "deployment.untrustedCaWithSecureBoot",
    message: "{image} is signed under {ca}, which this machine's firmware does not trust, and this machine has Secure Boot on. Allow it for this run, or allow that CA or turn Secure Boot off in the machine's firmware first.",
  }),
  "directory.accountDisabled": msg({
    context: "directory.accountDisabled",
    message: "The DDT account {name} is disabled, so a sign-in is refused.",
  }),
  "directory.baseDnRefused": msg({
    context: "directory.baseDnRefused",
    message: "The directory at {server} refused the search under {baseDn}: {detail} Check the base DN on the Sign-in page.",
  }),
  "directory.bindAccountRefused": msg({
    context: "directory.bindAccountRefused",
    message: "The directory at {server} refused the bind account {bindDn}. Check the bind account and its password on the Sign-in page.",
  }),
  "directory.connectionIncomplete": msg({
    context: "directory.connectionIncomplete",
    message: "The directory connection is not complete. Enter the directory server and the base DN on the Sign-in page.",
  }),
  "directory.emptyMapNewAccount": msg({
    context: "directory.emptyMapNewAccount",
    message: "The directory's group map on the Sign-in page is empty, so administrators set roles. A first sign-in makes an account without one, which reaches nothing until an administrator gives it a role.",
  }),
  "directory.emptyMapNoRole": msg({
    context: "directory.emptyMapNoRole",
    message: "The directory's group map on the Sign-in page is empty, so administrators set roles. The account has none yet, so it reaches nothing.",
  }),
  "directory.emptyMapRole": msg({
    context: "directory.emptyMapRole",
    message: "The directory's group map on the Sign-in page is empty, so administrators set roles. The account has {role}.",
  }),
  "directory.enterUserName": msg({
    context: "directory.enterUserName",
    message: "Enter the user name to check.",
  }),
  "directory.inNoMappedGroup": msg({
    context: "directory.inNoMappedGroup",
    message: "{name} is in none of the groups the directory's group map on the Sign-in page gives a role, so a sign-in is refused.",
  }),
  "directory.localAccount": msg({
    context: "directory.localAccount",
    message: "{name} is a local account in DDT, so a sign-in with this name checks its DDT password and never asks the directory.",
  }),
  "directory.lockedOut": msg({
    context: "directory.lockedOut",
    message: "{reason} The account is locked out for now, so a sign-in waits until the lockout ends.",
  }),
  "directory.manyMatchingEntries": msg({
    context: "directory.manyMatchingEntries",
    message: "More than one entry under {baseDn} matches {name} with the user filter, so a sign-in with it is refused.",
  }),
  "directory.noImmutableId": msg({
    context: "directory.noImmutableId",
    message: "The entry has no {attribute} value to key the account on, so a sign-in is refused.",
  }),
  "directory.noMatchingEntry": msg({
    context: "directory.noMatchingEntry",
    message: "No entry under {baseDn} matches {name} with the user filter, so a sign-in with it is refused.",
  }),
  "directory.roleFromGroup": msg({
    context: "directory.roleFromGroup",
    message: "{name} gets {role} from {group}.",
  }),
  "directory.roleFromGroups": msg({
    context: "directory.roleFromGroups",
    message: "{name} is in {count} mapped groups and gets the highest role they give, {role} from {group}.",
  }),
  "directory.singleSignOnAccount": msg({
    context: "directory.singleSignOnAccount",
    message: "{name} is a single sign-on account in DDT, so a sign-in with this name and a password is refused.",
  }),
  "directory.turnedOff": msg({
    context: "directory.turnedOff",
    message: "Sign-in through a directory is off. Turn it on and set its connection on the Sign-in page first.",
  }),
  "directory.unreachable": msg({
    context: "directory.unreachable",
    message: "The directory at {server} could not be reached: {detail}",
  }),
  "domain.accountDisabled": msg({
    context: "domain.accountDisabled",
    message: "{user} is disabled.",
  }),
  "domain.accountExpired": msg({
    context: "domain.accountExpired",
    message: "{user} has expired.",
  }),
  "domain.checkError": msg({
    context: "domain.checkError",
    message: "{controller} answered the check with an error: {detail}",
  }),
  "domain.controllerOf": msg({
    context: "domain.controllerOf",
    message: "{controller} is a domain controller of {domain}.",
  }),
  "domain.controllerUnreachable": msg({
    context: "domain.controllerUnreachable",
    message: "{controller} could not be reached over LDAP. If this server's DNS does not know {domain}, enter a domain controller's name or address for the check on the Deployment defaults page. The machines find their domain controller through their own DNS.",
  }),
  "domain.controllerUnreachableWithDetail": msg({
    context: "domain.controllerUnreachableWithDetail",
    message: "{controller} could not be reached over LDAP ({detail}). If this server's DNS does not know {domain}, enter a domain controller's name or address for the check on the Deployment defaults page. The machines find their domain controller through their own DNS.",
  }),
  "domain.joinAccountUnknown": msg({
    context: "domain.joinAccountUnknown",
    message: "{controller} knows no account {user}. Correct the join account on the Deployment defaults page.",
  }),
  "domain.joinPasswordExpired": msg({
    context: "domain.joinPasswordExpired",
    message: "The password of {user} has expired. Give it a new one, in the domain and on the Deployment defaults page.",
  }),
  "domain.joinPasswordMustChange": msg({
    context: "domain.joinPasswordMustChange",
    message: "{user} has to change its password before it can sign in. Give it a new one, in the domain and on the Deployment defaults page.",
  }),
  "domain.joinPasswordRefused": msg({
    context: "domain.joinPasswordRefused",
    message: "{controller} did not accept the password of {user}. Correct the join account password on the Deployment defaults page.",
  }),
  "domain.lockedOut": msg({
    context: "domain.lockedOut",
    message: "{user} is locked out.",
  }),
  "domain.logonHours": msg({
    context: "domain.logonHours",
    message: "{user} may not sign in at this time of day (logon hours).",
  }),
  "domain.logonWorkstations": msg({
    context: "domain.logonWorkstations",
    message: "{user} may not sign in from the DDT server (Log On To workstations).",
  }),
  "domain.mayCreate": msg({
    context: "domain.mayCreate",
    message: "{user} may create computer objects in {container}, as many as it needs.",
  }),
  "domain.mayNotCreateInUnit": msg({
    context: "domain.mayNotCreateInUnit",
    message: "{user} may not create computer objects in {container}, and the machine account quota does not reach an organizational unit. Delegate \"Create Computer objects\" on it to the account, for example with the Delegation of Control wizard of Active Directory Users and Computers.",
  }),
  "domain.noComputersContainer": msg({
    context: "domain.noComputersContainer",
    message: "The default Computers container of {domain} was not found, or {user} may not read it.",
  }),
  "domain.noJoinAccountSet": msg({
    context: "domain.noJoinAccountSet",
    message: "The join account is not set. Set it and its password on the Deployment defaults page.",
  }),
  "domain.noSecureConnection": msg({
    context: "domain.noSecureConnection",
    message: "{controller} offers no LDAPS on port 636 that this server trusts, and on this operating system only LDAPS keeps the join account's password secret during the check. Give the domain controllers a certificate, for example from Active Directory Certificate Services, and trust its CA on this server. Joining does not depend on this check.",
  }),
  "domain.notSet": msg({
    context: "domain.notSet",
    message: "No domain is set. Set the domain and the join account on the Deployment defaults page.",
  }),
  "domain.organizationalUnitMissing": msg({
    context: "domain.organizationalUnitMissing",
    message: "{domain} has no organizational unit {organizationalUnit}, or {user} may not read it. Correct the organizational unit of the Join the domain step, or the one on the Deployment defaults page when the step names none.",
  }),
  "domain.quotaLeft": msg({
    context: "domain.quotaLeft",
    message: "{user} may not create computer objects in {container} by a right of its own, so it joins within the domain's machine account quota: {created} of {quota} used, {left} left. That also needs the user right \"Add workstations to domain\", which Authenticated Users hold by default and this check cannot read. Delegate \"Create Computer objects\" on the container to the account to join more.",
  }),
  "domain.quotaUnknown": msg({
    context: "domain.quotaUnknown",
    message: "{user} may not create computer objects in {container} by a right of its own, and the domain's machine account quota could not be read. Delegate \"Create Computer objects\" on the container to the account.",
  }),
  "domain.quotaUsed": msg({
    context: "domain.quotaUsed",
    message: "{user} may not create computer objects in {container} by a right of its own, and has used its machine account quota: {created} of {quota} (ms-DS-MachineAccountQuota). Delegate \"Create Computer objects\" on the container to the account.",
  }),
  "domain.servesOtherDomain": msg({
    context: "domain.servesOtherDomain",
    message: "{controller} serves the domain {namingContext}, not {domain} ({expected}). Correct the domain on the Deployment defaults page, or name a domain controller of that domain for the check there.",
  }),
  "domain.signInRefused": msg({
    context: "domain.signInRefused",
    message: "{controller} did not accept the user name or password of {user}.",
  }),
  "domain.signInRefusedWithReason": msg({
    context: "domain.signInRefusedWithReason",
    message: "{controller} did not accept the user name or password of {user} (reason {reason}).",
  }),
  "domain.signedIn": msg({
    context: "domain.signedIn",
    message: "Signed in to {controller} as {user} over {connection}.",
  }),
  "gpt.damaged": msg({
    context: "gpt.damaged",
    message: "The GUID partition table of the disk image is damaged.",
  }),
  "gpt.damagedEndsInTable": msg({
    context: "gpt.damagedEndsInTable",
    message: "The GUID partition table of the disk image is damaged. The file ends inside the partition table.",
  }),
  "gpt.damagedEntries": msg({
    context: "gpt.damagedEntries",
    message: "The GUID partition table of the disk image is damaged. Its partition entries are laid out in a way DDT does not read.",
  }),
  "gpt.damagedHeader": msg({
    context: "gpt.damagedHeader",
    message: "The GUID partition table of the disk image is damaged. Its header has a revision or size DDT does not know.",
  }),
  "gpt.damagedOverlap": msg({
    context: "gpt.damagedOverlap",
    message: "The GUID partition table of the disk image is damaged. Partitions {first} and {second} overlap.",
  }),
  "gpt.damagedPartitionOutside": msg({
    context: "gpt.damagedPartitionOutside",
    message: "The GUID partition table of the disk image is damaged. Partition {number} lies outside the usable sectors.",
  }),
  "gpt.damagedUsableRange": msg({
    context: "gpt.damagedUsableRange",
    message: "The GUID partition table of the disk image is damaged. Its usable range does not fit its own headers.",
  }),
  "gpt.fourKilobyteSectors": msg({
    context: "gpt.fourKilobyteSectors",
    message: "The disk image is made for disks with 4 KiB sectors. DDT writes images for disks with 512-byte sectors, which is what distributions publish.",
  }),
  "gpt.incomplete": msg({
    context: "gpt.incomplete",
    message: "The disk image holds {length} bytes, but its partitions reach to byte {end}. The file is incomplete.",
  }),
  "gpt.noTable": msg({
    context: "gpt.noTable",
    message: "The file has no GUID partition table, so it is not a UEFI disk image. Upload a disk image such as a distribution's cloud image.",
  }),
  "identity.concurrencyFailure": msg({
    context: "identity.concurrencyFailure",
    message: "Optimistic concurrency failure, object has been modified.",
  }),
  "identity.defaultError": msg({
    context: "identity.defaultError",
    message: "An unknown failure has occurred.",
  }),
  "identity.duplicateEmail": msg({
    context: "identity.duplicateEmail",
    message: "Email ''{email}'' is already taken.",
  }),
  "identity.duplicateRoleName": msg({
    context: "identity.duplicateRoleName",
    message: "Role name ''{role}'' is already taken.",
  }),
  "identity.duplicateUserName": msg({
    context: "identity.duplicateUserName",
    message: "Username ''{name}'' is already taken.",
  }),
  "identity.invalidEmail": msg({
    context: "identity.invalidEmail",
    message: "Email ''{email}'' is invalid.",
  }),
  "identity.invalidRoleName": msg({
    context: "identity.invalidRoleName",
    message: "Role name ''{role}'' is invalid.",
  }),
  "identity.invalidToken": msg({
    context: "identity.invalidToken",
    message: "Invalid token.",
  }),
  "identity.invalidUserName": msg({
    context: "identity.invalidUserName",
    message: "Username ''{name}'' is invalid, can only contain letters or digits.",
  }),
  "identity.loginAlreadyAssociated": msg({
    context: "identity.loginAlreadyAssociated",
    message: "A user with this login already exists.",
  }),
  "identity.other": msg({
    context: "identity.other",
    message: "{description}",
  }),
  "identity.passwordMismatch": msg({
    context: "identity.passwordMismatch",
    message: "Incorrect password.",
  }),
  "identity.passwordRequiresDigit": msg({
    context: "identity.passwordRequiresDigit",
    message: "Passwords must have at least one digit ('0'-'9').",
  }),
  "identity.passwordRequiresLower": msg({
    context: "identity.passwordRequiresLower",
    message: "Passwords must have at least one lowercase ('a'-'z').",
  }),
  "identity.passwordRequiresNonAlphanumeric": msg({
    context: "identity.passwordRequiresNonAlphanumeric",
    message: "Passwords must have at least one non alphanumeric character.",
  }),
  "identity.passwordRequiresUniqueChars": msg({
    context: "identity.passwordRequiresUniqueChars",
    message: "Passwords must use at least {count} different characters.",
  }),
  "identity.passwordRequiresUpper": msg({
    context: "identity.passwordRequiresUpper",
    message: "Passwords must have at least one uppercase ('A'-'Z').",
  }),
  "identity.passwordTooShort": msg({
    context: "identity.passwordTooShort",
    message: "Passwords must be at least {length} characters.",
  }),
  "identity.recoveryCodeRedemptionFailed": msg({
    context: "identity.recoveryCodeRedemptionFailed",
    message: "Recovery code redemption failed.",
  }),
  "identity.userAlreadyHasPassword": msg({
    context: "identity.userAlreadyHasPassword",
    message: "User already has a password set.",
  }),
  "identity.userAlreadyInRole": msg({
    context: "identity.userAlreadyInRole",
    message: "User already in role ''{role}''.",
  }),
  "identity.userLockoutNotEnabled": msg({
    context: "identity.userLockoutNotEnabled",
    message: "Lockout is not enabled for this user.",
  }),
  "identity.userNotInRole": msg({
    context: "identity.userNotInRole",
    message: "User is not in role ''{role}''.",
  }),
  "image.inUse": msg({
    context: "image.inUse",
    message: "Runs that are assigned or running use this image. Cancel them or let them finish, then delete it.",
  }),
  "image.otherArchitecture": msg({
    context: "image.otherArchitecture",
    message: "{image} is an {architecture} image, and DDT deploys only x64 Windows. Choose an x64 image.",
  }),
  "image.rawForOtherArchitecture": msg({
    context: "image.rawForOtherArchitecture",
    message: "{image} starts {architecture} machines, and DDT writes images for x64 machines. Choose an x64 image.",
  }),
  "image.withoutArchitecture": msg({
    context: "image.withoutArchitecture",
    message: "{image} does not say which processor it is for, and DDT deploys only x64 Windows. Choose an x64 image.",
  }),
  "import.bundleEmpty": msg({
    context: "import.bundleEmpty",
    message: "None of its applications is in the library.",
  }),
  "import.busy": msg({
    context: "import.busy",
    message: "An import is running already. Wait for it to end.",
  }),
  "import.dependencyCycle": msg({
    context: "import.dependencyCycle",
    message: "Its dependency {dependency} would close a circle, so it was left out.",
  }),
  "import.dependencyMissing": msg({
    context: "import.dependencyMissing",
    message: "Its dependency {dependency} is not in the library, so it was left out.",
  }),
  "import.failed": msg({
    context: "import.failed",
    message: "The server could not add it. Its log says why.",
  }),
  "import.mdtName": msg({
    context: "import.mdtName",
    message: "Its command uses MDT's {name}, which DDT does not have.",
  }),
  "import.noSuchFile": msg({
    context: "import.noSuchFile",
    message: "{path} is no longer there.",
  }),
  "import.notAShare": msg({
    context: "import.notAShare",
    message: "{path} is no MDT deployment share in one of this server's import folders: a share has Control\\OperatingSystems.xml.",
  }),
  "import.notAllowed": msg({
    context: "import.notAllowed",
    message: "{path} is no WIM, ESD or ISO in one of this server's import folders.",
  }),
  "import.notAnIso": msg({
    context: "import.notAnIso",
    message: "{path} is not an ISO in one of this server's import folders.",
  }),
  "import.nothing": msg({
    context: "import.nothing",
    message: "Nothing was chosen to import.",
  }),
  "import.suffix": msg({
    context: "import.suffix",
    message: "The end of the names has at most {max} characters and no control characters.",
  }),
  "import.unreadable": msg({
    context: "import.unreadable",
    message: "The server could not read it: {reason}",
  }),
  "import.workingDirectory": msg({
    context: "import.workingDirectory",
    message: "MDT ran it in {folder}. DDT runs it in the folder of its files.",
  }),
  "iso.noLanguages": msg({
    context: "iso.noLanguages",
    message: "This ISO has no LanguagesAndOptionalFeatures folder, so it is not the Languages and Optional Features ISO.",
  }),
  "iso.noWindowsImage": msg({
    context: "iso.noWindowsImage",
    message: "This ISO holds no sources\\install.wim or install.esd, so it is no Windows installation medium.",
  }),
  "linuxBoot.damaged": msg({
    context: "linuxBoot.damaged",
    message: "The Linux boot environment in {folder} is damaged: {reason, select, unreadable {its description, {name}, cannot be read} incomplete {its description does not list {name}} missing {{name} is not there} size {{name} has another size than its description says} hash {{name} is not the file its description names} changed {{name} was replaced or removed after the server had checked it} signatures {{name} carries other signatures than its description says} other {{name} cannot be read}}. Install this release of DDT again, which brings the folder anew.",
  }),
  "linuxBoot.missing": msg({
    context: "linuxBoot.missing",
    message: "This server has no Linux boot environment: {folder} holds no ddt-linux-boot.json. A release of DDT brings the folder with it.",
  }),
  "linuxBoot.noRoot": msg({
    context: "linuxBoot.noRoot",
    message: "The Linux boot environment cannot be started, because this server has no root certificate of its own to hand to the machines: its certificate comes from an administrator. A machine in that environment trusts the server only through the root it is handed. Let DDT issue the server's certificate, or start machines in Windows PE.",
  }),
  "mac.enterFull": msg({
    context: "mac.enterFull",
    message: "Enter a MAC address of 12 hex digits, such as 00:15:5D:01:02:03.",
  }),
  "mac.enterPart": msg({
    context: "mac.enterPart",
    message: "Enter 1 to 12 hex digits of a MAC address, such as 00:15:5D.",
  }),
  "machine.cannotBeRemoved": msg({
    context: "machine.cannotBeRemoved",
    message: "Only a rejected machine, or a waiting machine that was never approved and has no assigned run, can be removed.",
  }),
  "machine.changedWhileAssigning": msg({
    context: "machine.changedWhileAssigning",
    message: "The machine changed while the sequence was assigned. Look at it again before assigning.",
  }),
  "machine.changedWhileDeciding": msg({
    context: "machine.changedWhileDeciding",
    message: "The machine changed while this decision was made. Look at it again before deciding.",
  }),
  "machine.changedWhileRemoving": msg({
    context: "machine.changedWhileRemoving",
    message: "A machine changed while it was being removed. Look at it again before removing it.",
  }),
  "machine.inState": msg({
    context: "machine.inState",
    message: "The machine is {state}.",
  }),
  "machine.nobodySignedIn": msg({
    context: "machine.nobodySignedIn",
    message: "Nobody has signed in at this machine yet.",
  }),
  "machine.removeRecoveryKeys": msg({
    context: "machine.removeRecoveryKeys",
    message: "{count, plural, one {The machine has a recovery key, which is deleted with it.} other {The machine has # recovery keys, which are deleted with it.}} Confirm to remove it.",
  }),
  "machine.runChangedWhileStopping": msg({
    context: "machine.runChangedWhileStopping",
    message: "The run changed while it was being stopped. Look at the machine again.",
  }),
  "machineRole.givenByRules": msg({
    context: "machineRole.givenByRules",
    message: "{count, plural, one {A rule gives this machine role. Take it out of the rule, then delete the role.} other {# rules give this machine role. Take it out of them, then delete the role.}}",
  }),
  "machineRole.nameTaken": msg({
    context: "machineRole.nameTaken",
    message: "Another machine role is already called {name}. Choose another name.",
  }),
  "machineRole.tooMany": msg({
    context: "machineRole.tooMany",
    message: "There can be at most {max} machine roles. Delete one before adding another.",
  }),
  "machineState.approved": msg({
    context: "machineState.approved",
    message: "Approved",
  }),
  "machineState.deploying": msg({
    context: "machineState.deploying",
    message: "Deploying",
  }),
  "machineState.done": msg({
    context: "machineState.done",
    message: "Done",
  }),
  "machineState.failed": msg({
    context: "machineState.failed",
    message: "Failed",
  }),
  "machineState.pending": msg({
    context: "machineState.pending",
    message: "Pending",
  }),
  "machineState.rejected": msg({
    context: "machineState.rejected",
    message: "Rejected",
  }),
  "machineState.retired": msg({
    context: "machineState.retired",
    message: "Retired",
  }),
  "model.enter": msg({
    context: "model.enter",
    message: "Enter the model as the machine reports it.",
  }),
  "model.manufacturerWhole": msg({
    context: "model.manufacturerWhole",
    message: "A manufacturer is matched whole, without {wildcard}.",
  }),
  "model.nameLength": msg({
    context: "model.nameLength",
    message: "A name here has at most {max} characters and no control characters.",
  }),
  "model.placeholder": msg({
    context: "model.placeholder",
    message: "{value} is what firmware reports when the field was never filled in. It says nothing about the machine.",
  }),
  "model.wildcardLast": msg({
    context: "model.wildcardLast",
    message: "Only the last character can be {wildcard}.",
  }),
  "model.wildcardPrefix": msg({
    context: "model.wildcardPrefix",
    message: "Put at least {min} characters before {wildcard}, so it matches only one family of models.",
  }),
  "namedValue.nameEmpty": msg({
    context: "namedValue.nameEmpty",
    message: "Enter the value's name.",
  }),
  "namedValue.nameInvalid": msg({
    context: "namedValue.nameInvalid",
    message: "''{name}'' cannot name a value. Start with a letter, and use only letters, digits and _, at most {max} characters.",
  }),
  "namedValue.repeated": msg({
    context: "namedValue.repeated",
    message: "{name} is set more than once here. Keep one.",
  }),
  "namedValue.reserved": msg({
    context: "namedValue.reserved",
    message: "Names that start with ddt are DDT's own. Choose another name.",
  }),
  "namedValue.tooLong": msg({
    context: "namedValue.tooLong",
    message: "A value's name can have at most {name} characters, and its text at most {text}.",
  }),
  "namedValue.tooMany": msg({
    context: "namedValue.tooMany",
    message: "Set at most {max} values here.",
  }),
  "netboot.helperFailed": msg({
    context: "netboot.helperFailed",
    message: "The DDT Helper service could not do it: {reason}",
  }),
  "netboot.noHelper": msg({
    context: "netboot.noHelper",
    message: "DDT cannot change this computer's DHCP server or WDS itself: the DDT Helper service does not answer. DDT's installer for Windows sets it up.",
  }),
  "netboot.scopes": msg({
    context: "netboot.scopes",
    message: "Choose the scopes to set, each by its address.",
  }),
  "organizationalUnit.isComputers": msg({
    context: "organizationalUnit.isComputers",
    message: "The default Computers container is no organizational unit and cannot be named. Leave this empty to use it.",
  }),
  "organizationalUnit.notDistinguished": msg({
    context: "organizationalUnit.notDistinguished",
    message: "''{value}'' is not a distinguished name. Write it like OU=Workstations,DC=example,DC=com.",
  }),
  "organizationalUnit.withPrefix": msg({
    context: "organizationalUnit.withPrefix",
    message: "Must be a distinguished name without the LDAP:// prefix, such as OU=Workstations,DC=example,DC=com.",
  }),
  "package.bootImageDriversOnly": msg({
    context: "package.bootImageDriversOnly",
    message: "Only a driver package can go into the Windows PE boot image.",
  }),
  "package.build": msg({
    context: "package.build",
    message: "A Windows build is a number such as 26100.",
  }),
  "package.builds": msg({
    context: "package.builds",
    message: "Enter up to {max} Windows builds.",
  }),
  "package.buildsWindowsOnly": msg({
    context: "package.buildsWindowsOnly",
    message: "Only a Windows package has builds.",
  }),
  "package.entryAtRoot": msg({
    context: "package.entryAtRoot",
    message: "The entry {entry} starts at the root of a drive.",
  }),
  "package.entryChecksum": msg({
    context: "package.entryChecksum",
    message: "The entry {entry} does not unpack to the bytes the zip says it holds. Create the zip again.",
  }),
  "package.entryCompression": msg({
    context: "package.entryCompression",
    message: "The entry {entry} is compressed in a way DDT cannot unpack. Create the zip with Deflate.",
  }),
  "package.entryControlCharacter": msg({
    context: "package.entryControlCharacter",
    message: "The entry {entry} has a control character in its name.",
  }),
  "package.entryDamaged": msg({
    context: "package.entryDamaged",
    message: "The entry {entry} is damaged. Create the zip again.",
  }),
  "package.entryDeviceName": msg({
    context: "package.entryDeviceName",
    message: "The entry {entry} has a name Windows keeps for a device, such as CON or NUL.",
  }),
  "package.entryEmptyName": msg({
    context: "package.entryEmptyName",
    message: "The entry {entry} has an empty name, or a folder name that points out of the package.",
  }),
  "package.entryEncrypted": msg({
    context: "package.entryEncrypted",
    message: "The entry {entry} is encrypted. Upload a zip without a password.",
  }),
  "package.entryForbiddenCharacter": msg({
    context: "package.entryForbiddenCharacter",
    message: "The entry {entry} has a character Windows does not allow in names, such as : for a drive or a data stream.",
  }),
  "package.entryNameTooLong": msg({
    context: "package.entryNameTooLong",
    message: "The entry {entry} has a name longer than {max} characters.",
  }),
  "package.entrySize": msg({
    context: "package.entrySize",
    message: "The entry {entry} unpacks to {actual} bytes, but the zip says {declared}. Create the zip again.",
  }),
  "package.entrySymbolicLink": msg({
    context: "package.entrySymbolicLink",
    message: "The entry {entry} is a symbolic link. Put the file itself in the zip.",
  }),
  "package.entryTooDeep": msg({
    context: "package.entryTooDeep",
    message: "The entry {entry} is more than {max} folders deep.",
  }),
  "package.entryTrailingDot": msg({
    context: "package.entryTrailingDot",
    message: "The entry {entry} has a name that ends in a dot or a space, which Windows cannot create.",
  }),
  "package.entryTwice": msg({
    context: "package.entryTwice",
    message: "The entry {entry} is in the zip twice, if case is ignored as Windows ignores it.",
  }),
  "package.fileAndFolder": msg({
    context: "package.fileAndFolder",
    message: "The zip has a file {entry} and a folder of the same name.",
  }),
  "package.fileMissing": msg({
    context: "package.fileMissing",
    message: "The package's file is missing from the server's library. Upload it again.",
  }),
  "package.filesHaveNoTargets": msg({
    context: "package.filesHaveNoTargets",
    message: "A Files package is unpacked for the Run script steps that name it, not by the machine's model, so it has no targets.",
  }),
  "package.inUse": msg({
    context: "package.inUse",
    message: "Machines are waiting to install this package or are installing it. Cancel those runs or let them finish, then delete it.",
  }),
  "package.noInf": msg({
    context: "package.noInf",
    message: "A driver package needs at least one .inf file. Zip the folder that holds the drivers' .inf files.",
  }),
  "package.notZip": msg({
    context: "package.notZip",
    message: "The file is not a zip archive, or it is damaged. Upload a zip file.",
  }),
  "package.targetEmpty": msg({
    context: "package.targetEmpty",
    message: "A target is empty.",
  }),
  "package.targetTwice": msg({
    context: "package.targetTwice",
    message: "{model} is a target twice.",
  }),
  "package.targetsMissing": msg({
    context: "package.targetsMissing",
    message: "Send the list of targets, empty for none.",
  }),
  "package.tooLargeUnpacked": msg({
    context: "package.tooLargeUnpacked",
    message: "Unpacked, the zip would take more than {max} GB.",
  }),
  "package.tooManyEntries": msg({
    context: "package.tooManyEntries",
    message: "The zip holds {count} entries. A package can hold at most {max}.",
  }),
  "package.tooManyTargets": msg({
    context: "package.tooManyTargets",
    message: "A package can have at most {max} targets.",
  }),
  "package.windowsEmpty": msg({
    context: "package.windowsEmpty",
    message: "The zip holds no .msu or .cab file.",
  }),
  "package.windowsFile": msg({
    context: "package.windowsFile",
    message: "{entry} is not a .msu or .cab file. A Windows package holds nothing else.",
  }),
  "package.windowsFolder": msg({
    context: "package.windowsFolder",
    message: "{entry} lies in a folder. Put the .msu and .cab files at the top of the zip.",
  }),
  "package.windowsNoTargets": msg({
    context: "package.windowsNoTargets",
    message: "A Windows package goes to the machines whose sequence names it, not by their model, so it has no targets.",
  }),
  "person.someOperator": msg({
    context: "person.someOperator",
    message: "An operator",
  }),
  "recoveryKey.current": msg({
    context: "recoveryKey.current",
    message: "Only a replaced key can be deleted. This one is the volume's current key.",
  }),
  "recoveryKey.unreadable": msg({
    context: "recoveryKey.unreadable",
    message: "The server can't decrypt this key. Its key ring is not the one that saved it.",
  }),
  "resolution.assignedOnWeb": msg({
    context: "resolution.assignedOnWeb",
    message: "{by} assigned {sequence} on the web, which comes before every rule.",
  }),
  "resolution.cannotRun": msg({
    context: "resolution.cannotRun",
    message: "{explanation} {count, plural, one {{sequence} has # problem, so it cannot run until it is fixed.} other {{sequence} has # problems, so it cannot run until they are fixed.}}",
  }),
  "resolution.chosenAtMachine": msg({
    context: "resolution.chosenAtMachine",
    message: "{by} chose {sequence} at the machine, which comes before every rule.",
  }),
  "resolution.noRule": msg({
    context: "resolution.noRule",
    message: "No rule matches the MAC addresses or the model of this machine, so an operator chooses its sequence.",
  }),
  "resolution.noRuleChooses": msg({
    context: "resolution.noRuleChooses",
    message: "No rule chooses a sequence for this machine, so an operator chooses its sequence.",
  }),
  "resolution.ruleChooses": msg({
    context: "resolution.ruleChooses",
    message: "The rule for {rule} chooses {sequence}. A rule only chooses: the machine still needs an approval on the web, or someone who signs in at it, where the sequence is offered.",
  }),
  "resolution.ruleNumbered": msg({
    context: "resolution.ruleNumbered",
    message: "Rule {number}, {rule}, chooses {sequence}. A rule only chooses: the machine still needs an approval on the web, or someone who signs in at it, where the sequence is offered.",
  }),
  "role.aViewer": msg({
    context: "role.aViewer",
    message: "a Viewer",
  }),
  "role.administrator": msg({
    context: "role.administrator",
    message: "Administrator",
  }),
  "role.anAdministrator": msg({
    context: "role.anAdministrator",
    message: "an Administrator",
  }),
  "role.anOperator": msg({
    context: "role.anOperator",
    message: "an Operator",
  }),
  "role.operator": msg({
    context: "role.operator",
    message: "Operator",
  }),
  "role.viewer": msg({
    context: "role.viewer",
    message: "Viewer",
  }),
  "rule.chooseKind": msg({
    context: "rule.chooseKind",
    message: "Choose a rule by MAC address or by model.",
  }),
  "rule.conditionAddress": msg({
    context: "rule.conditionAddress",
    message: "Enter an IPv4 address, such as 10.0.0.1.",
  }),
  "rule.conditionChooseName": msg({
    context: "rule.conditionChooseName",
    message: "Choose a fact or a value to test.",
  }),
  "rule.conditionNumber": msg({
    context: "rule.conditionNumber",
    message: "Enter a number, such as 8192.",
  }),
  "rule.conditionOperatorType": msg({
    context: "rule.conditionOperatorType",
    message: "This comparison does not fit {name}, which holds {type, select, number {a number} yesNo {yes or no} ipv4 {an IPv4 address} mac {a MAC address} other {any text}}.",
  }),
  "rule.conditionRunVariable": msg({
    context: "rule.conditionRunVariable",
    message: "{name} has a value only while a run goes on, so a rule cannot test it.",
  }),
  "rule.conditionSubnet": msg({
    context: "rule.conditionSubnet",
    message: "Write the network as an address and a prefix length, such as 10.0.0.0/24.",
  }),
  "rule.conditionTooLarge": msg({
    context: "rule.conditionTooLarge",
    message: "A rule's condition can have at most {tests} tests, with groups nested at most {depth} deep.",
  }),
  "rule.conditionUnknownName": msg({
    context: "rule.conditionUnknownName",
    message: "{name} is not a fact of the machine or a value that a rule or a machine role sets. Check the spelling.",
  }),
  "rule.conditionUnreadable": msg({
    context: "rule.conditionUnreadable",
    message: "DDT cannot read this rule's condition. Build it again.",
  }),
  "rule.conditionYesNo": msg({
    context: "rule.conditionYesNo",
    message: "Enter yes or no.",
  }),
  "rule.exists": msg({
    context: "rule.exists",
    message: "There is a rule for {rule} already. It chooses {sequence}; change that rule instead.",
  }),
  "rule.forMac": msg({
    context: "rule.forMac",
    message: "MAC address {mac}",
  }),
  "rule.forModel": msg({
    context: "rule.forModel",
    message: "model {manufacturer} {model}",
  }),
  "rule.forModelOfAnyMaker": msg({
    context: "rule.forModelOfAnyMaker",
    message: "model {model} of any maker",
  }),
  "rule.orderRepeats": msg({
    context: "rule.orderRepeats",
    message: "The order names a rule more than once.",
  }),
  "rule.roleGone": msg({
    context: "rule.roleGone",
    message: "A machine role this rule gives no longer exists. Take it out of the rule.",
  }),
  "rule.sequenceGone": msg({
    context: "rule.sequenceGone",
    message: "The sequence no longer exists. Choose another one.",
  }),
  "rule.tooMany": msg({
    context: "rule.tooMany",
    message: "There can be at most {max} rules. Delete one before adding another.",
  }),
  "rule.tooManyRoles": msg({
    context: "rule.tooManyRoles",
    message: "A rule can give at most {max} machine roles.",
  }),
  "sequence.accountChoose": msg({
    context: "sequence.accountChoose",
    message: "Choose a stored account or an Account input.",
  }),
  "sequence.accountGone": msg({
    context: "sequence.accountGone",
    message: "The account is no longer on the Accounts page. Choose another one.",
  }),
  "sequence.accountHostNotAllowed": msg({
    context: "sequence.accountHostNotAllowed",
    message: "The account {account} may not connect to {host}. Add the server to it on the Accounts page, or choose another account.",
  }),
  "sequence.accountInputAsValue": msg({
    context: "sequence.accountInputAsValue",
    message: "{name} is an Account input. Its answer holds a password, which DDT never uses as a value.",
  }),
  "sequence.accountInputHostNotAllowed": msg({
    context: "sequence.accountInputHostNotAllowed",
    message: "The input {input} does not let the account given for it connect to {host}. Add the server to the input.",
  }),
  "sequence.accountInputNoDomain": msg({
    context: "sequence.accountInputNoDomain",
    message: "The input {input} names no domain, so the account given for it cannot join one. Name the domain in the input.",
  }),
  "sequence.accountInputNoRunAs": msg({
    context: "sequence.accountInputNoRunAs",
    message: "The input {input} does not let scripts run as the account given for it. Allow that in the input.",
  }),
  "sequence.accountInputUnknown": msg({
    context: "sequence.accountInputUnknown",
    message: "{name} is not an Account input of this sequence.",
  }),
  "sequence.accountNoDomain": msg({
    context: "sequence.accountNoDomain",
    message: "The account {account} names no domain, so it cannot join one. Enter its domain on the Accounts page, or choose another account.",
  }),
  "sequence.accountNoPassword": msg({
    context: "sequence.accountNoPassword",
    message: "The account {account} has no password. Set it on the Accounts page.",
  }),
  "sequence.accountNoRunAs": msg({
    context: "sequence.accountNoRunAs",
    message: "The account {account} does not let scripts run as it. Allow that on the Accounts page, or choose another account.",
  }),
  "sequence.accountPasswordUnreadable": msg({
    context: "sequence.accountPasswordUnreadable",
    message: "The password of the account {account} no longer decrypts with this server's key ring. Enter it again on the Accounts page.",
  }),
  "sequence.applicationEmpty": msg({
    context: "sequence.applicationEmpty",
    message: "Choose an application or a bundle.",
  }),
  "sequence.applicationRepeated": msg({
    context: "sequence.applicationRepeated",
    message: "This application or bundle is listed twice.",
  }),
  "sequence.applicationsChoose": msg({
    context: "sequence.applicationsChoose",
    message: "Choose applications or bundles, or a value that names them.",
  }),
  "sequence.applicationsTooMany": msg({
    context: "sequence.applicationsTooMany",
    message: "A step installs at most {max} applications and bundles.",
  }),
  "sequence.applicationsVariableSetBySteps": msg({
    context: "sequence.applicationsVariableSetBySteps",
    message: "Steps set {name}, but applications are chosen when the run starts.",
  }),
  "sequence.autoLogonCount": msg({
    context: "sequence.autoLogonCount",
    message: "Use a number from 1 to {max}.",
  }),
  "sequence.autoLogonNeedsAdministrator": msg({
    context: "sequence.autoLogonNeedsAdministrator",
    message: "Add the local administrator to sign in as it.",
  }),
  "sequence.autopilotGroupTag": msg({
    context: "sequence.autopilotGroupTag",
    message: "A group tag has at most {max} characters, without commas or quotation marks.",
  }),
  "sequence.autopilotWaitMinutes": msg({
    context: "sequence.autopilotWaitMinutes",
    message: "Wait 1 to {max} minutes.",
  }),
  "sequence.bitLockerAfterImage": msg({
    context: "sequence.bitLockerAfterImage",
    message: "BitLocker can be pre-provisioned only before the image is applied.",
  }),
  "sequence.bitLockerBeforePartition": msg({
    context: "sequence.bitLockerBeforePartition",
    message: "BitLocker can be pre-provisioned only after a step that partitions the disk.",
  }),
  "sequence.bitLockerWaitMinutes": msg({
    context: "sequence.bitLockerWaitMinutes",
    message: "Wait 1 to {max} minutes.",
  }),
  "sequence.cannotGoOn": msg({
    context: "sequence.cannotGoOn",
    message: "The sequence cannot go on when {activity, select, partition {partitioning the disk} image {applying the image} other {writing the raw disk image}} fails.",
  }),
  "sequence.cannotSkip": msg({
    context: "sequence.cannotSkip",
    message: "The sequence cannot skip {activity, select, partition {partitioning the disk} image {applying the image} other {writing the raw disk image}}, so this step cannot have conditions.",
  }),
  "sequence.changedWhileDeleting": msg({
    context: "sequence.changedWhileDeleting",
    message: "The sequence changed, or a rule chose it, while it was being deleted. Look at it again before deleting it.",
  }),
  "sequence.chooseImage": msg({
    context: "sequence.chooseImage",
    message: "Choose the image to apply.",
  }),
  "sequence.chooseRawImage": msg({
    context: "sequence.chooseRawImage",
    message: "Choose the raw disk image to write.",
  }),
  "sequence.chosenByRules": msg({
    context: "sequence.chosenByRules",
    message: "{count, plural, one {A rule chooses this sequence. Delete the rule or let it choose another sequence, then delete this one.} other {# rules choose this sequence. Delete them or let them choose another sequence, then delete this one.}}",
  }),
  "sequence.conditionEmpty": msg({
    context: "sequence.conditionEmpty",
    message: "The condition is empty.",
  }),
  "sequence.conditionIPv4": msg({
    context: "sequence.conditionIPv4",
    message: "{list, select, yes {Enter IPv4 addresses separated by semicolons, such as 10.0.0.1;10.0.0.2.} other {Enter an IPv4 address, such as 10.0.0.1.}}",
  }),
  "sequence.conditionName": msg({
    context: "sequence.conditionName",
    message: "Choose a machine fact or a value to test.",
  }),
  "sequence.conditionNumber": msg({
    context: "sequence.conditionNumber",
    message: "{list, select, yes {Enter numbers separated by semicolons, such as 8192;16384.} other {Enter a number, such as 8192.}}",
  }),
  "sequence.conditionOperator": msg({
    context: "sequence.conditionOperator",
    message: "Choose an operator.",
  }),
  "sequence.conditionSubnet": msg({
    context: "sequence.conditionSubnet",
    message: "Enter a network as an address and the length of its prefix, such as 10.0.0.0/24.",
  }),
  "sequence.conditionTooDeep": msg({
    context: "sequence.conditionTooDeep",
    message: "A condition can nest groups at most {max} levels deep.",
  }),
  "sequence.conditionValue": msg({
    context: "sequence.conditionValue",
    message: "Enter the value to compare with.",
  }),
  "sequence.conditionVariable": msg({
    context: "sequence.conditionVariable",
    message: "Choose one of the variables {variables}.",
  }),
  "sequence.conditionYesNo": msg({
    context: "sequence.conditionYesNo",
    message: "Enter true or false.",
  }),
  "sequence.conditionsMissing": msg({
    context: "sequence.conditionsMissing",
    message: "The conditions are missing.",
  }),
  "sequence.declarationEmpty": msg({
    context: "sequence.declarationEmpty",
    message: "The declaration is empty.",
  }),
  "sequence.diskChoiceDiffers": msg({
    context: "sequence.diskChoiceDiffers",
    message: "Every step that erases the disk needs the same disk choice, because the run picks the disk before it starts.",
  }),
  "sequence.diskChoiceUnknown": msg({
    context: "sequence.diskChoiceUnknown",
    message: "This disk choice is unknown.",
  }),
  "sequence.driversBeforeImage": msg({
    context: "sequence.driversBeforeImage",
    message: "Drivers can be added only after the image is applied.",
  }),
  "sequence.emptyContainerWarning": msg({
    context: "sequence.emptyContainerWarning",
    message: "{kind, select, if {This IF has no steps in Then or Else} repeat {This repeat has no steps} other {This group has no steps}}, so it does nothing.",
  }),
  "sequence.exitCodeMeansBoth": msg({
    context: "sequence.exitCodeMeansBoth",
    message: "An exit code cannot mean both success and a restart: {codes}.",
  }),
  "sequence.featureName": msg({
    context: "sequence.featureName",
    message: "A feature name has up to {max} letters, digits, dots, dashes and underscores, as DISM lists it.",
  }),
  "sequence.featureRepeated": msg({
    context: "sequence.featureRepeated",
    message: "This feature is listed twice.",
  }),
  "sequence.featuresChoose": msg({
    context: "sequence.featuresChoose",
    message: "Add a feature.",
  }),
  "sequence.featuresTooMany": msg({
    context: "sequence.featuresTooMany",
    message: "A step enables at most {max} features.",
  }),
  "sequence.firstLogonCommandEmpty": msg({
    context: "sequence.firstLogonCommandEmpty",
    message: "Enter a command.",
  }),
  "sequence.firstLogonCommandTooLong": msg({
    context: "sequence.firstLogonCommandTooLong",
    message: "Use at most {max} characters.",
  }),
  "sequence.firstLogonCommandsTooMany": msg({
    context: "sequence.firstLogonCommandsTooMany",
    message: "Use at most {max} commands.",
  }),
  "sequence.ifNeedsTest": msg({
    context: "sequence.ifNeedsTest",
    message: "Enter the condition the IF tests.",
  }),
  "sequence.ifOnlyTest": msg({
    context: "sequence.ifOnlyTest",
    message: "An IF decides by its test alone. Move this condition into the test.",
  }),
  "sequence.imageBeforePartition": msg({
    context: "sequence.imageBeforePartition",
    message: "The image can be applied only after a step that partitions the disk.",
  }),
  "sequence.imageGone": msg({
    context: "sequence.imageGone",
    message: "The image is no longer in the library. Choose another image.",
  }),
  "sequence.imageIsRaw": msg({
    context: "sequence.imageIsRaw",
    message: "{image} is a raw disk image, which a Write raw disk image step writes. Choose a Windows image.",
  }),
  "sequence.imageIsWindows": msg({
    context: "sequence.imageIsWindows",
    message: "{image} is a Windows image, which an Apply image step applies. Choose a raw disk image.",
  }),
  "sequence.inputApplicationGone": msg({
    context: "sequence.inputApplicationGone",
    message: "{input} offers an application or bundle that is no longer in the library.",
  }),
  "sequence.inputAskAt": msg({
    context: "sequence.inputAskAt",
    message: "Choose where the input is asked: on the web, at the machine, or both.",
  }),
  "sequence.inputChoiceEmpty": msg({
    context: "sequence.inputChoiceEmpty",
    message: "Enter the value of the choice.",
  }),
  "sequence.inputChoiceRepeated": msg({
    context: "sequence.inputChoiceRepeated",
    message: "Another choice already has the value {value}.",
  }),
  "sequence.inputChoiceSemicolon": msg({
    context: "sequence.inputChoiceSemicolon",
    message: "A choice of an input with several answers cannot hold a semicolon, which separates the answers.",
  }),
  "sequence.inputChoices": msg({
    context: "sequence.inputChoices",
    message: "Enter 1 to {max} choices.",
  }),
  "sequence.inputDefaultNotChoice": msg({
    context: "sequence.inputDefaultNotChoice",
    message: "The default has to be one of the choices.",
  }),
  "sequence.inputKind": msg({
    context: "sequence.inputKind",
    message: "Choose the kind of answer.",
  }),
  "sequence.inputLabel": msg({
    context: "sequence.inputLabel",
    message: "Enter a label of 1 to {max} characters.",
  }),
  "sequence.inputMaxLength": msg({
    context: "sequence.inputMaxLength",
    message: "The longest answer can have 1 to {max} characters.",
  }),
  "sequence.inputNotForApplications": msg({
    context: "sequence.inputNotForApplications",
    message: "An Applications input {field, select, choices {takes no choices} default {takes no default} other {takes no longest answer}}.",
  }),
  "sequence.inputOffered": msg({
    context: "sequence.inputOffered",
    message: "Offer 1 to {max} applications and bundles.",
  }),
  "sequence.inputOfferedOnlyApplications": msg({
    context: "sequence.inputOfferedOnlyApplications",
    message: "Only an Applications input offers applications.",
  }),
  "sequence.inputTickedNotOffered": msg({
    context: "sequence.inputTickedNotOffered",
    message: "Tick only applications and bundles the input offers.",
  }),
  "sequence.keyboard": msg({
    context: "sequence.keyboard",
    message: "''{keyboard}'' is not an input locale. Use a name such as de-DE or a code such as 0407:00000407.",
  }),
  "sequence.linuxBootAfterLinux": msg({
    context: "sequence.linuxBootAfterLinux",
    message: "Steps in the Linux boot environment come first, and an earlier step already runs in the installed Linux.",
  }),
  "sequence.linuxNeedsSeed": msg({
    context: "sequence.linuxNeedsSeed",
    message: "A step in the installed Linux needs an earlier step that writes the cloud-init seed, without conditions and without going on when it fails. The seed takes DDT's agent into the installed Linux.",
  }),
  "sequence.linuxNeedsSeedOnEveryPath": msg({
    context: "sequence.linuxNeedsSeedOnEveryPath",
    message: "A step in the installed Linux needs the cloud-init seed written before it on every path through the sequence, and on some path no step writes it.",
  }),
  "sequence.linuxNeedsShell": msg({
    context: "sequence.linuxNeedsShell",
    message: "The Linux boot environment and the installed Linux run only shell scripts. Choose the shell and rewrite the script for it.",
  }),
  "sequence.linuxPhaseWithoutRawImage": msg({
    context: "sequence.linuxPhaseWithoutRawImage",
    message: "The Linux boot environment and the installed Linux only run sequences that write a raw disk image. Choose Windows PE or Windows.",
  }),
  "sequence.locale": msg({
    context: "sequence.locale",
    message: "''{locale}'' is not a language and region that Windows knows. Use a name such as de-DE.",
  }),
  "sequence.nameTaken": msg({
    context: "sequence.nameTaken",
    message: "Another sequence is already called {name}. Choose another name.",
  }),
  "sequence.namesMachineWithValue": msg({
    context: "sequence.namesMachineWithValue",
    message: "The sequence names the machine by its ComputerName variable.",
  }),
  "sequence.noAdministratorWarning": msg({
    context: "sequence.noAdministratorWarning",
    message: "The sequence continues in Windows, but no Write answer file step adds the local administrator. Windows setup then stops at the account page, and the sequence waits there until someone finishes it.",
  }),
  "sequence.noDomainSet": msg({
    context: "sequence.noDomainSet",
    message: "No domain is set on the Deployment defaults page, so the machine has no domain to join. Set one there or remove this step.",
  }),
  "sequence.noLocalAdministratorSet": msg({
    context: "sequence.noLocalAdministratorSet",
    message: "No local administrator is set on the Deployment defaults page, so the answer file cannot add one.",
  }),
  "sequence.nodeCount": msg({
    context: "sequence.nodeCount",
    message: "A sequence can have at most {max} steps, groups, IFs and repeats together.",
  }),
  "sequence.onceInRepeat": msg({
    context: "sequence.onceInRepeat",
    message: "This step can run only once in a run, so it cannot be inside a repeat.",
  }),
  "sequence.oneBitLocker": msg({
    context: "sequence.oneBitLocker",
    message: "A sequence can enable BitLocker only once.",
  }),
  "sequence.oneBitLockerPreprovision": msg({
    context: "sequence.oneBitLockerPreprovision",
    message: "A sequence can pre-provision BitLocker only once.",
  }),
  "sequence.oneDomainJoin": msg({
    context: "sequence.oneDomainJoin",
    message: "A sequence can join the domain only once.",
  }),
  "sequence.oneImage": msg({
    context: "sequence.oneImage",
    message: "A sequence can apply only one image.",
  }),
  "sequence.onePartition": msg({
    context: "sequence.onePartition",
    message: "A sequence can partition the disk only once.",
  }),
  "sequence.oneRawImage": msg({
    context: "sequence.oneRawImage",
    message: "A sequence can write only one raw disk image.",
  }),
  "sequence.oneSeed": msg({
    context: "sequence.oneSeed",
    message: "A sequence can write the cloud-init seed only once.",
  }),
  "sequence.oneUnattend": msg({
    context: "sequence.oneUnattend",
    message: "A sequence can write the answer file only once.",
  }),
  "sequence.operatorDoesNotFit": msg({
    context: "sequence.operatorDoesNotFit",
    message: "This operator does not fit {name}, which holds {type, select, Number {a number} YesNo {yes or no} IPv4 {an IPv4 address} Mac {a MAC address} other {plain text}}.",
  }),
  "sequence.packageBeforePartition": msg({
    context: "sequence.packageBeforePartition",
    message: "In Windows PE, a script with a package runs only after the disk is partitioned, where the package is put.",
  }),
  "sequence.packageGone": msg({
    context: "sequence.packageGone",
    message: "The package is no longer in the library. Choose another package, or none.",
  }),
  "sequence.packageIsDrivers": msg({
    context: "sequence.packageIsDrivers",
    message: "{package} is a driver package. A script runs with a files package.",
  }),
  "sequence.packageWithRawImage": msg({
    context: "sequence.packageWithRawImage",
    message: "The Linux boot environment has no partition to unpack a package on, so a script there cannot have one. A script in the installed Linux can.",
  }),
  "sequence.partitionAfterImage": msg({
    context: "sequence.partitionAfterImage",
    message: "The disk has to be partitioned before the image is applied.",
  }),
  "sequence.pauseBeforePartitionWarning": msg({
    context: "sequence.pauseBeforePartitionWarning",
    message: "The run's state is kept only in memory here, so the run ends if the machine restarts while it is paused.",
  }),
  "sequence.pauseMinutes": msg({
    context: "sequence.pauseMinutes",
    message: "A pause can go on by itself after 1 to {max} minutes.",
  }),
  "sequence.phaseChangeInRepeat": msg({
    context: "sequence.phaseChangeInRepeat",
    message: "{kind, select, Linux {A run cannot change between the Linux boot environment and the installed Linux inside a repeat.} other {A run cannot change between Windows PE and Windows inside a repeat.}} Move this step, or the steps before it, out of the repeat.",
  }),
  "sequence.phaseValueOtherKindWarning": msg({
    context: "sequence.phaseValueOtherKindWarning",
    message: "{kind, select, Linux {This sequence writes a raw disk image, so its phase is LinuxBoot or Linux and never {value}.} other {This sequence installs Windows, so its phase is WindowsPE or Windows and never {value}.}}",
  }),
  "sequence.rawImageNotStarting": msg({
    context: "sequence.rawImageNotStarting",
    message: "{image} {starting, select, maybe {may not start} other {will not start}} with Secure Boot on. {detail} Turn Secure Boot off in the firmware of the machines it goes to, or enroll your own key. Assigning the sequence then asks to allow it.",
  }),
  "sequence.rebootExitCodes": msg({
    context: "sequence.rebootExitCodes",
    message: "Enter at most {max} exit codes that ask for a restart.",
  }),
  "sequence.recoveryPartitionSize": msg({
    context: "sequence.recoveryPartitionSize",
    message: "The recovery partition needs {min} to {max} MB.",
  }),
  "sequence.registeredTooLong": msg({
    context: "sequence.registeredTooLong",
    message: "Use at most {max} characters.",
  }),
  "sequence.repeatNeedsUntil": msg({
    context: "sequence.repeatNeedsUntil",
    message: "Enter the condition that ends the repeat.",
  }),
  "sequence.repeatTimes": msg({
    context: "sequence.repeatTimes",
    message: "A repeat runs 1 to {max} times.",
  }),
  "sequence.requestTooLarge": msg({
    context: "sequence.requestTooLarge",
    message: "A sequence request can have at most {max} KiB.",
  }),
  "sequence.restartAfterRestart": msg({
    context: "sequence.restartAfterRestart",
    message: "A restart step restarts anyway, so it cannot restart again after it.",
  }),
  "sequence.restartBeforePartition": msg({
    context: "sequence.restartBeforePartition",
    message: "Windows PE can restart only after the disk is partitioned, because the run's state is kept on the disk.",
  }),
  "sequence.restartLimitWindowsOnly": msg({
    context: "sequence.restartLimitWindowsOnly",
    message: "This step can go on after a restart only in Windows.",
  }),
  "sequence.restartWithRawImage": msg({
    context: "sequence.restartWithRawImage",
    message: "The Linux boot environment keeps the run's state in memory, so it cannot restart during a run. The installed Linux can.",
  }),
  "sequence.runAsWindowsOnly": msg({
    context: "sequence.runAsWindowsOnly",
    message: "A script runs as an account only in Windows. {phase, select, LinuxBoot {In the Linux boot environment it runs as root.} Linux {In the installed Linux it runs as root.} other {In Windows PE it runs as SYSTEM.}}",
  }),
  "sequence.scriptEmpty": msg({
    context: "sequence.scriptEmpty",
    message: "Enter the script.",
  }),
  "sequence.scriptInterpreter": msg({
    context: "sequence.scriptInterpreter",
    message: "Choose cmd, PowerShell or the shell.",
  }),
  "sequence.scriptPhase": msg({
    context: "sequence.scriptPhase",
    message: "Choose where the script runs.",
  }),
  "sequence.scriptTimeout": msg({
    context: "sequence.scriptTimeout",
    message: "The timeout has to be 1 to {max} minutes.",
  }),
  "sequence.scriptTooLarge": msg({
    context: "sequence.scriptTooLarge",
    message: "A script can have at most {max} KiB.",
  }),
  "sequence.secretValueWarning": msg({
    context: "sequence.secretValueWarning",
    message: "{name} looks like a password or another secret, and everyone who can sign in to DDT can read the values of sequences and runs. Keep it in an account, stored or asked for the run, which only the step that uses it gets.",
  }),
  "sequence.seedBeforeRawImage": msg({
    context: "sequence.seedBeforeRawImage",
    message: "The cloud-init seed can be written only after a step that writes a raw disk image.",
  }),
  "sequence.seedFileMissing": msg({
    context: "sequence.seedFileMissing",
    message: "The {file} file is missing. It can be empty.",
  }),
  "sequence.seedFileTooLarge": msg({
    context: "sequence.seedFileTooLarge",
    message: "The {file} file can have at most {max} KiB.",
  }),
  "sequence.sendJson": msg({
    context: "sequence.sendJson",
    message: "Send the sequence as JSON.",
  }),
  "sequence.servicingBeforeImage": msg({
    context: "sequence.servicingBeforeImage",
    message: "Windows packages can be added only after the image is applied.",
  }),
  "sequence.servicingChoose": msg({
    context: "sequence.servicingChoose",
    message: "Add a Windows package, or turn on the matching updates.",
  }),
  "sequence.servicingNotWindows": msg({
    context: "sequence.servicingNotWindows",
    message: "{package} is not a Windows package.",
  }),
  "sequence.servicingPackageGone": msg({
    context: "sequence.servicingPackageGone",
    message: "The package is no longer in the library. Take it out of the list.",
  }),
  "sequence.servicingRepeated": msg({
    context: "sequence.servicingRepeated",
    message: "This package is listed twice.",
  }),
  "sequence.servicingTooMany": msg({
    context: "sequence.servicingTooMany",
    message: "A step adds at most {max} Windows packages.",
  }),
  "sequence.setVariableChoose": msg({
    context: "sequence.setVariableChoose",
    message: "Choose the variable to set.",
  }),
  "sequence.shareHostAddressWarning": msg({
    context: "sequence.shareHostAddressWarning",
    message: "{host} is an IP address, with which Windows cannot use Kerberos, so the account signs in with NTLM, which another machine on the network can relay. Name the server instead, best by its full DNS name.",
  }),
  "sequence.shareHostFixed": msg({
    context: "sequence.shareHostFixed",
    message: "The host of a share can be made only of values fixed when the run starts, and {name} can change while it runs.",
  }),
  "sequence.sharePath": msg({
    context: "sequence.sharePath",
    message: "Enter the share as \\\\host\\share, such as \\\\files.example.com\\drivers.",
  }),
  "sequence.sharesNotInLinuxBoot": msg({
    context: "sequence.sharesNotInLinuxBoot",
    message: "The Linux boot environment cannot connect shares. Only a step in the installed Linux can have them.",
  }),
  "sequence.sharesOnlyOnSteps": msg({
    context: "sequence.sharesOnlyOnSteps",
    message: "Only a step connects shares, for as long as it runs. Give them to the steps inside that need them.",
  }),
  "sequence.shellExitCodes": msg({
    context: "sequence.shellExitCodes",
    message: "A shell script ends with an exit code from 0 to 255.",
  }),
  "sequence.shellNeedsLinux": msg({
    context: "sequence.shellNeedsLinux",
    message: "Windows PE and Windows run no shell scripts. Choose cmd or PowerShell.",
  }),
  "sequence.shellRebootExitCodes": msg({
    context: "sequence.shellRebootExitCodes",
    message: "A shell script ends with an exit code from 0 to 255. For a restart use 194, which is what a shell makes of exit 3010.",
  }),
  "sequence.stepApplicationGone": msg({
    context: "sequence.stepApplicationGone",
    message: "{step} names an application or bundle that is no longer in the library.",
  }),
  "sequence.stepCount": msg({
    context: "sequence.stepCount",
    message: "A sequence needs 1 to {max} steps.",
  }),
  "sequence.stepEmpty": msg({
    context: "sequence.stepEmpty",
    message: "A step is empty.",
  }),
  "sequence.stepIdRepeated": msg({
    context: "sequence.stepIdRepeated",
    message: "Step {number} has the id of an earlier step.",
  }),
  "sequence.stepNameEmpty": msg({
    context: "sequence.stepNameEmpty",
    message: "Enter a name for the step.",
  }),
  "sequence.stepNameTooLong": msg({
    context: "sequence.stepNameTooLong",
    message: "A step name can have at most {max} characters.",
  }),
  "sequence.stepWithoutId": msg({
    context: "sequence.stepWithoutId",
    message: "Step {number} has no id.",
  }),
  "sequence.successExitCodes": msg({
    context: "sequence.successExitCodes",
    message: "Enter 1 to {max} exit codes that mean success.",
  }),
  "sequence.systemPartitionSize": msg({
    context: "sequence.systemPartitionSize",
    message: "The system partition needs {min} to {max} MB.",
  }),
  "sequence.timeZone": msg({
    context: "sequence.timeZone",
    message: "''{timeZone}'' is not a Windows time zone id. Use a name that tzutil /l lists, such as W. Europe Standard Time.",
  }),
  "sequence.tooDeep": msg({
    context: "sequence.tooDeep",
    message: "Groups, IFs and repeats can be nested at most {max} levels deep.",
  }),
  "sequence.tooManyConditions": msg({
    context: "sequence.tooManyConditions",
    message: "A step can have at most {max} conditions.",
  }),
  "sequence.tooManyInputs": msg({
    context: "sequence.tooManyInputs",
    message: "A sequence can ask at most {max} inputs.",
  }),
  "sequence.tooManyShares": msg({
    context: "sequence.tooManyShares",
    message: "A step can connect at most {max} shares.",
  }),
  "sequence.tooManyTests": msg({
    context: "sequence.tooManyTests",
    message: "The conditions of a step can have at most {max} tests together.",
  }),
  "sequence.tooManyVariables": msg({
    context: "sequence.tooManyVariables",
    message: "A sequence can have at most {max} variables.",
  }),
  "sequence.uiLanguage": msg({
    context: "sequence.uiLanguage",
    message: "''{value}'' is not a language tag such as de-DE.",
  }),
  "sequence.unattendBeforeImage": msg({
    context: "sequence.unattendBeforeImage",
    message: "The answer file can be written only after the image is applied.",
  }),
  "sequence.unknownPlaceholders": msg({
    context: "sequence.unknownPlaceholders",
    message: "{count, plural, one {{named} is not one of DDT's placeholders, so it stays as it is. DDT fills in {known}.} other {{named} are not DDT's placeholders, so they stay as they are. DDT fills in {known}.}}",
  }),
  "sequence.unknownStep": msg({
    context: "sequence.unknownStep",
    message: "This version of DDT does not know this kind of step.",
  }),
  "sequence.unreadable": msg({
    context: "sequence.unreadable",
    message: "The sequence is not a document DDT can read. Every step needs an id and a kind this version of DDT knows.",
  }),
  "sequence.updatesKb": msg({
    context: "sequence.updatesKb",
    message: "Enter a KB number, such as KB5031234.",
  }),
  "sequence.updatesKbRepeated": msg({
    context: "sequence.updatesKbRepeated",
    message: "This update is listed twice.",
  }),
  "sequence.updatesRestarts": msg({
    context: "sequence.updatesRestarts",
    message: "Allow 1 to {max} restarts.",
  }),
  "sequence.updatesTooManyKbs": msg({
    context: "sequence.updatesTooManyKbs",
    message: "A step leaves out at most {max} updates.",
  }),
  "sequence.userDataFinalModulesWarning": msg({
    context: "sequence.userDataFinalModulesWarning",
    message: "{how, select, missing {The user-data sets cloud_final_modules, and the list names neither scripts_vendor nor scripts-vendor, so cloud-init runs no vendor scripts.} other {DDT could not read what the user-data sets cloud_final_modules to. If the list does not name scripts_vendor, cloud-init runs no vendor scripts.}} DDT's script, which installs the agent in the installed Linux, is a vendor script, and without it the steps there never run. Add scripts_vendor to the list.",
  }),
  "sequence.userDataNotCheckedWarning": msg({
    context: "sequence.userDataNotCheckedWarning",
    message: "DDT could not check this user-data: it reads only a #cloud-config document whose top level has one key per line. The run goes on in the installed Linux only if cloud-init runs vendor scripts there, so vendor_data has to stay enabled, and cloud_final_modules, if set, has to name scripts_vendor.",
  }),
  "sequence.userDataPowerStateNote": msg({
    context: "sequence.userDataPowerStateNote",
    message: "{mode, select, reboot {The user-data restarts the machine with power_state. The run waits for that restart and then goes on with its steps in the installed Linux.} off {The user-data shuts the machine down with power_state. The run waits until someone switches the machine on again, and then goes on with its steps in the installed Linux.} other {The user-data sets power_state, so cloud-init may restart the machine or shut it down. The run waits for that before its steps in the installed Linux, and after a shutdown until someone switches the machine on again.}}",
  }),
  "sequence.userDataVendorDataWarning": msg({
    context: "sequence.userDataVendorDataWarning",
    message: "{how, select, notMapping {The user-data sets vendor_data to something that is not a mapping, so cloud-init reads no vendor data.} notEnabled {The user-data sets enabled under vendor_data to something other than true, so cloud-init reads no vendor data.} other {DDT could not read what the user-data sets vendor_data to. It may switch vendor data off.}} DDT's agent gets into the installed Linux as vendor data, and without it the steps there never run. Leave vendor_data out, or set its enabled to true.",
  }),
  "sequence.userDataVendorHandlersWarning": msg({
    context: "sequence.userDataVendorHandlersWarning",
    message: "{how, select, named {The user-data names text/x-shellscript in disabled_handlers under vendor_data, so cloud-init runs no shell script from vendor data.} other {DDT could not read what the user-data sets disabled_handlers under vendor_data to. If it names text/x-shellscript, cloud-init runs no shell script from vendor data.}} DDT's script, which installs the agent in the installed Linux, is a shell script, and without it the steps there never run. Leave text/x-shellscript out of disabled_handlers.",
  }),
  "sequence.userDataVendorPrefixWarning": msg({
    context: "sequence.userDataVendorPrefixWarning",
    message: "The user-data sets prefix under vendor_data, so cloud-init starts vendor scripts through that command. One of them is DDT's, which installs the agent in the installed Linux. If the command does not run it to its end, the steps there never run.",
  }),
  "sequence.valueName": msg({
    context: "sequence.valueName",
    message: "A name starts with a letter and has at most {max} letters, digits and underscores.",
  }),
  "sequence.valueNameRepeated": msg({
    context: "sequence.valueNameRepeated",
    message: "{name} is declared already. Names ignore case.",
  }),
  "sequence.valueNameReserved": msg({
    context: "sequence.valueNameReserved",
    message: "Names that start with DDT are kept for DDT's own values. Choose another name.",
  }),
  "sequence.valueUndefined": msg({
    context: "sequence.valueUndefined",
    message: "{name} is used, but neither the sequence nor a rule or a machine role gives it a value. A run fails where it needs it.",
  }),
  "sequence.variableNotDeclared": msg({
    context: "sequence.variableNotDeclared",
    message: "{name} is not a variable of this sequence. Declare it first.",
  }),
  "sequence.variableNotSetBySteps": msg({
    context: "sequence.variableNotSetBySteps",
    message: "Steps cannot set {name}. Let steps set it where the variable is declared.",
  }),
  "sequence.versionTooLow": msg({
    context: "sequence.versionTooLow",
    message: "The sequence has steps of version {required}, but says it is of version {version}.",
  }),
  "sequence.versionUnsupported": msg({
    context: "sequence.versionUnsupported",
    message: "This version of DDT runs sequences of version 1 to {current}, not {version}.",
  }),
  "sequence.windowsNeedsImage": msg({
    context: "sequence.windowsNeedsImage",
    message: "A step in Windows needs an earlier step that applies the image without conditions.",
  }),
  "sequence.windowsNeedsImageOnEveryPath": msg({
    context: "sequence.windowsNeedsImageOnEveryPath",
    message: "A step in Windows needs the image applied before it on every path through the sequence, and on some path no step applies it.",
  }),
  "sequence.windowsPEAfterWindows": msg({
    context: "sequence.windowsPEAfterWindows",
    message: "Steps in Windows PE come first, and an earlier step already runs in Windows.",
  }),
  "sequence.windowsScriptInLinux": msg({
    context: "sequence.windowsScriptInLinux",
    message: "This script was written for Windows PE, which no longer runs Linux sequences. Rewrite it for the shell and let it run in the Linux boot environment or in the installed Linux.",
  }),
  "sequence.windowsWithRawImage": msg({
    context: "sequence.windowsWithRawImage",
    message: "A sequence either installs Windows or writes a raw disk image. This step belongs to installing Windows.",
  }),
  "sequence.wingetNeedsSession": msg({
    context: "sequence.wingetNeedsSession",
    message: "{application} installs with winget, which needs a Write answer file step.",
  }),
  "settings.agent.configured": msg({
    context: "settings.agent.configured",
    message: "DDT:Agent:BinaryPath names the agent in configuration, so it cannot be uploaded here. Remove the key to upload it on this page.",
  }),
  "settings.agent.notExecutable": msg({
    context: "settings.agent.notExecutable",
    message: "That is not a Windows executable. Upload ddt-agent.exe as Publish-Agent.ps1 builds it.",
  }),
  "settings.agent.tooLarge": msg({
    context: "settings.agent.tooLarge",
    message: "The agent may be at most {max} MB.",
  }),
  "settings.apply.oidcClosed": msg({
    context: "settings.apply.oidcClosed",
    message: "Single sign-on is off on this host while the section has problems: {problems}",
  }),
  "settings.apply.oidcFailed": msg({
    context: "settings.apply.oidcFailed",
    message: "Single sign-on is off on this host: {error}",
  }),
  "settings.apply.proxiesClosed": msg({
    context: "settings.apply.proxiesClosed",
    message: "No proxy is trusted on this host while the section has problems: {problems}",
  }),
  "settings.apply.pxeBindFailed": msg({
    context: "settings.apply.pxeBindFailed",
    message: "DDT could not bind UDP {port} for {protocol, select, proxyDhcp {ProxyDHCP} bootServer {PXE boot server} tftp {TFTP} tftpSinglePort {TFTP (single port)} other {{protocol}}} ({error}). {advice, select, privilegedPort {The process may not bind a privileged port. Grant NET_BIND_SERVICE, as build/compose.yaml does.} heldOnWindows {Another service holds this port for itself, usually WDS or the DHCP server. Stop it, or run DDT without the pxe role here.} inUse {Another DHCP, PXE or TFTP service already holds this port on this host. Stop it, or run DDT without the pxe role here.} dhcpServerHere {A DHCP server on this computer holds the port. Turn on LeaveDhcpPort, and DDT answers on UDP 4011 alone, which machines reach once that DHCP server sends option 60, PXEClient. UDP 4011 and TFTP are serving meanwhile.} other {Check that no other service holds the port.}}",
  }),
  "settings.apply.pxeClosed": msg({
    context: "settings.apply.pxeClosed",
    message: "The pxe settings have problems, so nothing is served until they are fixed: {problems}",
  }),
  "settings.atLeastOne": msg({
    context: "settings.atLeastOne",
    message: "Must be at least 1.",
  }),
  "settings.autopilot.both": msg({
    context: "settings.autopilot.both",
    message: "Set the tenant and the client ID together, or neither.",
  }),
  "settings.autopilot.clientId": msg({
    context: "settings.autopilot.clientId",
    message: "Use the application (client) ID of the app registration, a GUID.",
  }),
  "settings.autopilot.groupTag": msg({
    context: "settings.autopilot.groupTag",
    message: "A group tag has at most {max} characters, without commas or quotation marks.",
  }),
  "settings.autopilot.tenantId": msg({
    context: "settings.autopilot.tenantId",
    message: "Use the tenant ID, a GUID, or the tenant's domain, such as contoso.onmicrosoft.com.",
  }),
  "settings.certificate.addHostFirst": msg({
    context: "settings.certificate.addHostFirst",
    message: "Add {host}, the name this page is reached by, to the server names first.",
  }),
  "settings.certificate.generateOff": msg({
    context: "settings.certificate.generateOff",
    message: "DDT:Https:GenerateSelfSignedCertificate is false, so DDT issues no certificate. Upload one instead.",
  }),
  "settings.certificate.keyAlgorithm": msg({
    context: "settings.certificate.keyAlgorithm",
    message: "Its key is neither RSA nor ECDSA.",
  }),
  "settings.certificate.keyMismatch": msg({
    context: "settings.certificate.keyMismatch",
    message: "The certificate does not load with this key: {error}",
  }),
  "settings.certificate.missingNames": msg({
    context: "settings.certificate.missingNames",
    message: "It does not name {names}, which the server is reached by, so browsers and agents would refuse it.",
  }),
  "settings.certificate.nameInvalid": msg({
    context: "settings.certificate.nameInvalid",
    message: "''{name}'' is not a host name or an address. Write each name alone, such as ddt.corp.example or 10.0.0.5.",
  }),
  "settings.certificate.newRootGenerate": msg({
    context: "settings.certificate.newRootGenerate",
    message: "DDT has no root yet, so Generate makes one: build every boot image again with it, and trust it in the browsers that manage DDT.",
  }),
  "settings.certificate.newRootUpload": msg({
    context: "settings.certificate.newRootUpload",
    message: "This certificate does not come from DDT's root, which every boot image pins: build every boot image again with its root, and trust that root in the browsers that manage DDT.",
  }),
  "settings.certificate.notBase64": msg({
    context: "settings.certificate.notBase64",
    message: "Is not base64.",
  }),
  "settings.certificate.notManageable": msg({
    context: "settings.certificate.notManageable",
    message: "The page manages the certificate only when Kestrel:Certificates:Default:Path and KeyPath both name PEM files and no Password is set. A PFX, a key under a password, or TLS at a proxy is managed by hand.",
  }),
  "settings.certificate.notServedNew": msg({
    context: "settings.certificate.notServedNew",
    message: "This connection was served the certificate before the new one, so it proves nothing about the new one. Load the page again, which connects anew, and confirm from there.",
  }),
  "settings.certificate.notValidNow": msg({
    context: "settings.certificate.notValidNow",
    message: "It is valid from {from} to {until}, not now.",
  }),
  "settings.certificate.nothingToConfirm": msg({
    context: "settings.certificate.nothingToConfirm",
    message: "No certificate waits for a confirmation.",
  }),
  "settings.certificate.pfxPassword": msg({
    context: "settings.certificate.pfxPassword",
    message: "Does not open with this password: {error}",
  }),
  "settings.certificate.pfxWithoutKey": msg({
    context: "settings.certificate.pfxWithoutKey",
    message: "Holds no certificate with its private key.",
  }),
  "settings.certificate.sendPair": msg({
    context: "settings.certificate.sendPair",
    message: "Send the certificate and its key, or a PFX.",
  }),
  "settings.certificate.sendPem": msg({
    context: "settings.certificate.sendPem",
    message: "Send the certificate with its intermediates and its key as PEM, or a PFX.",
  }),
  "settings.configurationUnreadable": msg({
    context: "settings.configurationUnreadable",
    message: "{section} cannot be read from configuration: {error}",
  }),
  "settings.console.configured": msg({
    context: "settings.console.configured",
    message: "DDT:Agent:ConsolePath names the console in configuration, so it cannot be uploaded here. Remove the key to upload it on this page.",
  }),
  "settings.console.notAPackage": msg({
    context: "settings.console.notAPackage",
    message: "That is not the console. Upload a zip of the folder Publish-Console.ps1 writes, with ddt-console.exe, libSkiaSharp.dll and libHarfBuzzSharp.dll and nothing else.",
  }),
  "settings.console.tooLarge": msg({
    context: "settings.console.tooLarge",
    message: "The console may be at most {max} MB, zipped and unpacked.",
  }),
  "settings.consoleLogo.dimensions": msg({
    context: "settings.consoleLogo.dimensions",
    message: "The logo is {width} by {height} pixels. It may be at most {max} pixels wide and high.",
  }),
  "settings.consoleLogo.notPng": msg({
    context: "settings.consoleLogo.notPng",
    message: "That is not a PNG image. Upload the logo as a PNG file.",
  }),
  "settings.consoleLogo.tooLarge": msg({
    context: "settings.consoleLogo.tooLarge",
    message: "The logo may be at most {max} KB.",
  }),
  "settings.deployment.administratorNameInvalid": msg({
    context: "settings.deployment.administratorNameInvalid",
    message: "''{value}'' is not a valid account name. Use 1 to {max} characters and none of \" / \\ [ ] : ; | = , + * ? < >.",
  }),
  "settings.deployment.administratorPasswordRequired": msg({
    context: "settings.deployment.administratorPasswordRequired",
    message: "Required when Domain:Name is set. Without a local administrator, a domain machine stops at the account page of its first start.",
  }),
  "settings.deployment.consoleLanguageUnknown": msg({
    context: "settings.deployment.consoleLanguageUnknown",
    message: "''{value}'' is not a language the console at the machine speaks. Use en or de, or leave it empty for the language of Windows PE.",
  }),
  "settings.deployment.controllerInvalid": msg({
    context: "settings.deployment.controllerInvalid",
    message: "''{value}'' is not a host name or an address. Name the domain controller alone, such as dc1.corp.example or 10.0.0.10, without a scheme or a port.",
  }),
  "settings.deployment.domainUserNameForm": msg({
    context: "settings.deployment.domainUserNameForm",
    message: "''{value}'' must be written as DOMAIN\\user or user@domain.example.",
  }),
  "settings.deployment.domainUserNameRequired": msg({
    context: "settings.deployment.domainUserNameRequired",
    message: "Required when Domain:Name is set. Name the account that joins the machines, as DOMAIN\\user or user@domain.example.",
  }),
  "settings.deployment.keyboardLayoutInvalid": msg({
    context: "settings.deployment.keyboardLayoutInvalid",
    message: "''{value}'' is not the name of a keyboard layout. Use one the Linux boot environment has, such as us or de, or leave it empty for us.",
  }),
  "settings.deployment.keyboardLayoutUnknown": msg({
    context: "settings.deployment.keyboardLayoutUnknown",
    message: "The Linux boot environment of this server has no keyboard layout ''{value}''. It has {layouts}.",
  }),
  "settings.deployment.localeUnknown": msg({
    context: "settings.deployment.localeUnknown",
    message: "''{value}'' is not a culture name. Use one such as de-DE or en-US, or leave it empty for the image's own language.",
  }),
  "settings.deployment.productKeyInvalid": msg({
    context: "settings.deployment.productKeyInvalid",
    message: "A product key is five groups of five letters or digits: XXXXX-XXXXX-XXXXX-XXXXX-XXXXX.",
  }),
  "settings.deployment.registeredTooLong": msg({
    context: "settings.deployment.registeredTooLong",
    message: "Use at most {max} characters.",
  }),
  "settings.deployment.requiredWithDomain": msg({
    context: "settings.deployment.requiredWithDomain",
    message: "Required when Domain:Name is set.",
  }),
  "settings.deployment.timeZoneUnknown": msg({
    context: "settings.deployment.timeZoneUnknown",
    message: "''{value}'' is not a Windows time zone id. Use a name that tzutil /l lists, such as W. Europe Standard Time, or leave it empty so that Windows picks the zone of the locale.",
  }),
  "settings.enterPasswordAgain": msg({
    context: "settings.enterPasswordAgain",
    message: "Enter your password again to change {fields}.",
  }),
  "settings.fieldProblem": msg({
    context: "settings.fieldProblem",
    message: "{field}: {problem}",
  }),
  "settings.keyRingUnreadable": msg({
    context: "settings.keyRingUnreadable",
    message: "This server cannot read the key ring the stored settings secrets were encrypted with, so it saves no settings. Every DDT process on one database has to share the key ring in DDT:StorePath/keys.",
  }),
  "settings.ldap.hostRequired": msg({
    context: "settings.ldap.hostRequired",
    message: "Required while directory sign-in is on. Name the directory server, such as dc1.corp.example.",
  }),
  "settings.ldap.nestedGroupsOff": msg({
    context: "settings.ldap.nestedGroupsOff",
    message: "false reads no groups, so every directory user would be refused. Turn it on, or empty GroupRoleMap.",
  }),
  "settings.ldap.noAdministrator": msg({
    context: "settings.ldap.noAdministrator",
    message: "No group maps to Administrator, so every directory account that is an administrator loses the role at its next sign-in.",
  }),
  "settings.ldap.portInvalid": msg({
    context: "settings.ldap.portInvalid",
    message: "{port} is not a port number. LDAPS uses 636, and StartTLS 389.",
  }),
  "settings.ldap.rekey": msg({
    context: "settings.ldap.rekey",
    message: "Every directory account is keyed on {current}. With {next} each one is taken for a new person at its next sign-in, and its roles and history stay with the old account.",
  }),
  "settings.ldap.testOwnSignIn": msg({
    context: "settings.ldap.testOwnSignIn",
    message: "You sign in through the directory, and these values decide whether you still can. Test your own sign-in with them first; the save is accepted while a test that kept you an administrator is less than 5 minutes old.",
  }),
  "settings.ldap.timeoutNotPositive": msg({
    context: "settings.ldap.timeoutNotPositive",
    message: "Must be longer than zero, such as 00:00:10.",
  }),
  "settings.ldap.transportInvalid": msg({
    context: "settings.ldap.transportInvalid",
    message: "Must be Ldaps, StartTls or UnencryptedDangerous.",
  }),
  "settings.ldap.unencrypted": msg({
    context: "settings.ldap.unencrypted",
    message: "The bind password and every password typed at sign-in cross the network in clear text.",
  }),
  "settings.ldap.userFilterBraces": msg({
    context: "settings.ldap.userFilterBraces",
    message: "Is not a valid template: a brace that is not part of {placeholder} has to be written twice, as {open} or {close}.",
  }),
  "settings.ldap.userFilterPlaceholder": msg({
    context: "settings.ldap.userFilterPlaceholder",
    message: "Must contain {placeholder}, which DDT replaces with the user name, such as (&(objectClass=user)(sAMAccountName={placeholder})).",
  }),
  "settings.ldapTest.accountDisabled": msg({
    context: "settings.ldapTest.accountDisabled",
    message: "{name} is disabled, so a sign-in is refused before the directory is asked.",
  }),
  "settings.ldapTest.bindFailed": msg({
    context: "settings.ldapTest.bindFailed",
    message: "The bind as {account} to {server} failed: {error}",
  }),
  "settings.ldapTest.bound": msg({
    context: "settings.ldapTest.bound",
    message: "The bind as {account} to {server} succeeded.",
  }),
  "settings.ldapTest.found": msg({
    context: "settings.ldapTest.found",
    message: "{entry} was found, in {count, plural, one {# group} other {# groups}}.",
  }),
  "settings.ldapTest.lockedOut": msg({
    context: "settings.ldapTest.lockedOut",
    message: "{name} is locked out, so a sign-in is refused before the directory is asked.",
  }),
  "settings.ldapTest.manyEntries": msg({
    context: "settings.ldapTest.manyEntries",
    message: "More than one entry under {baseDn} matches {name} with the user filter, so a sign-in is refused.",
  }),
  "settings.ldapTest.noEntry": msg({
    context: "settings.ldapTest.noEntry",
    message: "No entry under {baseDn} matches {name} with the user filter.",
  }),
  "settings.ldapTest.noImmutableId": msg({
    context: "settings.ldapTest.noImmutableId",
    message: "{entry} has no {attribute}, so a sign-in is refused.",
  }),
  "settings.ldapTest.noRole": msg({
    context: "settings.ldapTest.noRole",
    message: "{result} The group map gives no role, so a sign-in is refused.",
  }),
  "settings.ldapTest.notDirectoryAccount": msg({
    context: "settings.ldapTest.notDirectoryAccount",
    message: "{name} is not a directory account, so its password is not sent to the directory.",
  }),
  "settings.ldapTest.passwordRefused": msg({
    context: "settings.ldapTest.passwordRefused",
    message: "{entry} was found, but the directory refused the password.",
  }),
  "settings.ldapTest.role": msg({
    context: "settings.ldapTest.role",
    message: "{result} The group map makes the account {role}.",
  }),
  "settings.ldapTest.searchFailed": msg({
    context: "settings.ldapTest.searchFailed",
    message: "The search for {name} under {baseDn} failed: {error}",
  }),
  "settings.ldapTest.sendValues": msg({
    context: "settings.ldapTest.sendValues",
    message: "Send the values to test.",
  }),
  "settings.linuxAgent.configured": msg({
    context: "settings.linuxAgent.configured",
    message: "DDT:Agent:LinuxBinaryPath names the agent for Linux in configuration, so it cannot be uploaded here. Remove the key to upload it on this page.",
  }),
  "settings.linuxAgent.notExecutable": msg({
    context: "settings.linuxAgent.notExecutable",
    message: "That is not a 64-bit Linux program for x86-64. Upload ddt-agent as Publish-LinuxAgent.ps1 builds it, or ddt-agent-linux-x64 from a DDT release.",
  }),
  "settings.logging.levelUnknown": msg({
    context: "settings.logging.levelUnknown",
    message: "''{value}'' is not a log level. Use Trace, Debug, Information, Warning, Error, Critical or None.",
  }),
  "settings.machines.networkEverything": msg({
    context: "settings.machines.networkEverything",
    message: "''{value}'' is every address there is. Name the provisioning networks themselves.",
  }),
  "settings.machines.networkHoldsProxy": msg({
    context: "settings.machines.networkHoldsProxy",
    message: "The zero touch network {network} contains the proxy {proxy}. A request the proxy forwards without the client's address would count as one from that network.",
  }),
  "settings.machines.networkInvalid": msg({
    context: "settings.machines.networkInvalid",
    message: "''{value}'' is not a network. Write each one as an address and a prefix length with no address bits set after the prefix, such as 10.20.0.0/16, fd00:20::/64 or 10.20.1.5/32 for one machine.",
  }),
  "settings.machines.networkOverlapsProxies": msg({
    context: "settings.machines.networkOverlapsProxies",
    message: "The zero touch network {network} overlaps the proxy network {proxies}. A request a proxy there forwards without the client's address would count as one from that network.",
  }),
  "settings.machines.networkWide": msg({
    context: "settings.machines.networkWide",
    message: "{network} is wider than a /{prefix}. Every address in it counts as a zero touch address.",
  }),
  "settings.machines.perAddressRange": msg({
    context: "settings.machines.perAddressRange",
    message: "Must be between 1 and MaxWaiting, which is {max}.",
  }),
  "settings.noLocalAdministrator": msg({
    context: "settings.noLocalAdministrator",
    message: "No local administrator account is enabled. Should the directory or the provider stop granting the Administrator role, only the console command settings create-admin could let anyone in again.",
  }),
  "settings.noSuchSecret": msg({
    context: "settings.noSuchSecret",
    message: "{section} has no secret called {name}.",
  }),
  "settings.oidc.authorityRequired": msg({
    context: "settings.oidc.authorityRequired",
    message: "Required while single sign-on is on: the provider's https address, such as https://login.example.com/realms/ddt.",
  }),
  "settings.oidc.cannotStart": msg({
    context: "settings.oidc.cannotStart",
    message: "Single sign-on cannot start with these values: {error}",
  }),
  "settings.oidc.clientIdRequired": msg({
    context: "settings.oidc.clientIdRequired",
    message: "Required while single sign-on is on: the client id the provider shows for DDT.",
  }),
  "settings.oidc.groupsClaimRequired": msg({
    context: "settings.oidc.groupsClaimRequired",
    message: "GroupRoleMap needs the claim that carries the groups, such as groups.",
  }),
  "settings.oidc.operatorRole": msg({
    context: "settings.oidc.operatorRole",
    message: "Every identity the provider signs in that DDT has not seen becomes an operator, and operators can read the deployment passwords by deploying a machine they control.",
  }),
  "settings.oidc.provisionAdministrator": msg({
    context: "settings.oidc.provisionAdministrator",
    message: "{administrator} would make every identity the provider signs in that DDT has not seen an administrator. Use {viewer} or {operator}, or map a group to {administrator} in GroupRoleMap.",
  }),
  "settings.oidc.provisionRoleUnknown": msg({
    context: "settings.oidc.provisionRoleUnknown",
    message: "''{role}'' is not a DDT role. Use {viewer} or {operator}.",
  }),
  "settings.oidc.scopesWithoutOpenid": msg({
    context: "settings.oidc.scopesWithoutOpenid",
    message: "Must contain openid, which is what makes the sign-in OpenID Connect.",
  }),
  "settings.oidc.signInScheme": msg({
    context: "settings.oidc.signInScheme",
    message: "The handler would sign into ''{scheme}'', which bypasses local account linking entirely.",
  }),
  "settings.oidcTest.answered": msg({
    context: "settings.oidcTest.answered",
    message: "{url} answered {status} {reason}.",
  }),
  "settings.oidcTest.authorityInvalid": msg({
    context: "settings.oidcTest.authorityInvalid",
    message: "Enter the provider's https address, such as https://login.example.com/realms/ddt.",
  }),
  "settings.oidcTest.notDiscovery": msg({
    context: "settings.oidcTest.notDiscovery",
    message: "{url} is not the discovery document of an OpenID Connect provider.",
  }),
  "settings.oidcTest.otherIssuer": msg({
    context: "settings.oidcTest.otherIssuer",
    message: "The provider names itself {issuer}, not {authority}. Enter {issuer} as the authority.",
  }),
  "settings.oidcTest.reached": msg({
    context: "settings.oidcTest.reached",
    message: "The provider answered as {issuer}. Register {redirectUri} as the redirect URI of DDT's client there.",
  }),
  "settings.oidcTest.unreadable": msg({
    context: "settings.oidcTest.unreadable",
    message: "{url} could not be read: {error}",
  }),
  "settings.proxies.addressInvalid": msg({
    context: "settings.proxies.addressInvalid",
    message: "''{value}'' is not an IP address.",
  }),
  "settings.proxies.networkEverything": msg({
    context: "settings.proxies.networkEverything",
    message: "''{value}'' is every address there is, so any client could claim any address. Name the proxies' own network.",
  }),
  "settings.proxies.networkInvalid": msg({
    context: "settings.proxies.networkInvalid",
    message: "''{value}'' is not a network such as 10.20.0.0/24 with no address bits set past the prefix length.",
  }),
  "settings.proxies.networkWide": msg({
    context: "settings.proxies.networkWide",
    message: "{network} is wider than a /{prefix}. Every address in it counts as a trusted proxy address.",
  }),
  "settings.pxe.architectureUnknown": msg({
    context: "settings.pxe.architectureUnknown",
    message: "''{value}'' is not a client architecture. Use one of: {architectures}.",
  }),
  "settings.pxe.asciiMaxLength": msg({
    context: "settings.pxe.asciiMaxLength",
    message: "Must be ASCII and at most {max} characters.",
  }),
  "settings.pxe.bootDirectoryEmpty": msg({
    context: "settings.pxe.bootDirectoryEmpty",
    message: "Must not be empty. Leave it out for the folder boot in DDT:StorePath.",
  }),
  "settings.pxe.bootDirectoryHoldsKey": msg({
    context: "settings.pxe.bootDirectoryHoldsKey",
    message: "''{directory}'' holds the folder of the TLS certificate or key {file}, which would serve the key. Use a directory of its own, such as {suggested}.",
  }),
  "settings.pxe.bootDirectoryHoldsStore": msg({
    context: "settings.pxe.bootDirectoryHoldsStore",
    message: "''{directory}'' holds DDT:StorePath, {store}, which would serve the database and the key ring. Use a directory of its own, such as {suggested}.",
  }),
  "settings.pxe.bootDirectoryInKeys": msg({
    context: "settings.pxe.bootDirectoryInKeys",
    message: "''{directory}'' is in the key ring folder {keys}, which would serve its keys. Use a directory of its own, such as {suggested}.",
  }),
  "settings.pxe.bootDirectoryIsRoot": msg({
    context: "settings.pxe.bootDirectoryIsRoot",
    message: "''{directory}'' is the root of a filesystem, which would serve every file on it. Use a directory of its own, such as {suggested}.",
  }),
  "settings.pxe.bootEnvironmentInvalid": msg({
    context: "settings.pxe.bootEnvironmentInvalid",
    message: "''{value}'' is not a boot environment. Use Auto, WindowsPE or Linux.",
  }),
  "settings.pxe.bootFileRequired": msg({
    context: "settings.pxe.bootFileRequired",
    message: "Must be set.",
  }),
  "settings.pxe.bootFileUrl": msg({
    context: "settings.pxe.bootFileUrl",
    message: "Must be an absolute http or https URL.",
  }),
  "settings.pxe.bootUrl": msg({
    context: "settings.pxe.bootUrl",
    message: "{url} is not where DDT serves boot files, which is http://<server>:{port}/boot/. Keep it only if another server serves this file.",
  }),
  "settings.pxe.httpBootPortInvalid": msg({
    context: "settings.pxe.httpBootPortInvalid",
    message: "{port} is not a port number.",
  }),
  "settings.pxe.interfaceNotFound": msg({
    context: "settings.pxe.interfaceNotFound",
    message: "''{name}'' names no interface on {host}, which serves nothing for it.",
  }),
  "settings.pxe.kernelArgumentsInvalid": msg({
    context: "settings.pxe.kernelArgumentsInvalid",
    message: "''{word}'' cannot be added to the kernel command line. Use words of letters, digits and _ . : , = + / @ - with spaces between them, and start none with a hyphen. Nothing else is taken, because the words go into the boot loader's script.",
  }),
  "settings.pxe.kernelArgumentsLength": msg({
    context: "settings.pxe.kernelArgumentsLength",
    message: "Use at most {max} characters.",
  }),
  "settings.pxe.kernelArgumentsReserved": msg({
    context: "settings.pxe.kernelArgumentsReserved",
    message: "''{word}'' would replace what DDT sets itself. Leave out init, rdinit, initrd, BOOT_IMAGE and every word that starts with ddt., except ddt.shell, which opens a root shell at the machine.",
  }),
  "settings.pxe.linuxDefaultUnavailable": msg({
    context: "settings.pxe.linuxDefaultUnavailable",
    message: "Linux is the default, but this server cannot start the Linux boot environment, so machines without a run are named the Windows PE boot file. {problem}",
  }),
  "settings.pxe.methodForArchitecture": msg({
    context: "settings.pxe.methodForArchitecture",
    message: "Must be {method} for {architecture} clients.",
  }),
  "settings.pxe.methodInvalid": msg({
    context: "settings.pxe.methodInvalid",
    message: "Must be Tftp or Http.",
  }),
  "settings.pxe.notIpv4Address": msg({
    context: "settings.pxe.notIpv4Address",
    message: "''{value}'' is not an IPv4 address.",
  }),
  "settings.pxe.serverAddressRequired": msg({
    context: "settings.pxe.serverAddressRequired",
    message: "Required while EnableTftp is false, because this target uses Tftp. Name the TFTP server that serves it.",
  }),
  "settings.pxe.windowSizeRange": msg({
    context: "settings.pxe.windowSizeRange",
    message: "Must be between 1 and {max}.",
  }),
  "settings.reauthenticate.codeNeeded": msg({
    context: "settings.reauthenticate.codeNeeded",
    message: "Enter the code of your authenticator as well.",
  }),
  "settings.reauthenticate.lockedOut": msg({
    context: "settings.reauthenticate.lockedOut",
    message: "The account is locked out. Try again later.",
  }),
  "settings.reauthenticate.noPassword": msg({
    context: "settings.reauthenticate.noPassword",
    message: "This account signs in without a password DDT can check, so it cannot change these settings. Use an account with a local or directory password.",
  }),
  "settings.reauthenticate.notRight": msg({
    context: "settings.reauthenticate.notRight",
    message: "The password or the code is not right.",
  }),
  "settings.roleUnknown": msg({
    context: "settings.roleUnknown",
    message: "''{role}'' is not a DDT role. Use {roles}.",
  }),
  "settings.savedSince": msg({
    context: "settings.savedSince",
    message: "Someone saved {section} since you loaded it. Load it again.",
  }),
  "settings.secretCannotBeKept": msg({
    context: "settings.secretCannotBeKept",
    message: "No longer decrypts with this server's key ring, so it cannot be kept. Enter it again or clear it.",
  }),
  "settings.secretForNewServer": msg({
    context: "settings.secretForNewServer",
    message: "Enter it again for the new server: a stored secret goes only to the server it was entered for.",
  }),
  "settings.sendValues": msg({
    context: "settings.sendValues",
    message: "Send the values of the section.",
  }),
  "settings.storedSecretUnreadable": msg({
    context: "settings.storedSecretUnreadable",
    message: "The stored value no longer decrypts with this server's key ring. Enter it again.",
  }),
  "settings.storedValueUnreadable": msg({
    context: "settings.storedValueUnreadable",
    message: "The stored value cannot be read, so the default applies: {error}",
  }),
  "settings.valuesCannotBeChecked": msg({
    context: "settings.valuesCannotBeChecked",
    message: "The values cannot be checked: {error}",
  }),
  "stepAccount.apiToken": msg({
    context: "stepAccount.apiToken",
    message: "An API token cannot change the accounts that steps use. Sign in on the web to do this.",
  }),
  "stepAccount.changedMeanwhile": msg({
    context: "stepAccount.changedMeanwhile",
    message: "Someone changed the account meanwhile. Look at it again.",
  }),
  "stepAccount.domainInvalid": msg({
    context: "stepAccount.domainInvalid",
    message: "''{value}'' is not a domain name. Enter one such as corp.example, or leave it empty.",
  }),
  "stepAccount.hostInvalid": msg({
    context: "stepAccount.hostInvalid",
    message: "''{value}'' is not a server name. Enter it as share paths name it, such as files.corp.example.",
  }),
  "stepAccount.hostRepeated": msg({
    context: "stepAccount.hostRepeated",
    message: "{value} is listed twice.",
  }),
  "stepAccount.inUse": msg({
    context: "stepAccount.inUse",
    message: "{count, plural, one {The sequence {sequences} uses this account. Choose another account there first.} other {The sequences {sequences} use this account. Choose another account there first.}}",
  }),
  "stepAccount.nameTaken": msg({
    context: "stepAccount.nameTaken",
    message: "Another account is already called {name}. Choose another name.",
  }),
  "stepAccount.passwordForNewDestination": msg({
    context: "stepAccount.passwordForNewDestination",
    message: "Enter the password again: a stored password goes only to the user name, domain and servers it was entered for.",
  }),
  "stepAccount.passwordLength": msg({
    context: "stepAccount.passwordLength",
    message: "The password can have at most {max} characters.",
  }),
  "stepAccount.passwordRequired": msg({
    context: "stepAccount.passwordRequired",
    message: "Enter the password.",
  }),
  "stepAccount.passwordUnreadable": msg({
    context: "stepAccount.passwordUnreadable",
    message: "The stored password no longer decrypts with this server's key ring, so it cannot be kept. Enter it again or clear it.",
  }),
  "stepAccount.reauthenticate": msg({
    context: "stepAccount.reauthenticate",
    message: "Enter your password again to change the accounts that steps use.",
  }),
  "stepAccount.tooManyHosts": msg({
    context: "stepAccount.tooManyHosts",
    message: "An account can name at most {max} servers.",
  }),
  "stepAccount.userNameForm": msg({
    context: "stepAccount.userNameForm",
    message: "Enter the user name with its domain, as DOMAIN\\user or user@corp.example, in at most {max} characters.",
  }),
  "template.installLinux": msg({
    context: "template.installLinux",
    message: "Install Linux",
  }),
  "template.installLinuxDescription": msg({
    context: "template.installLinuxDescription",
    message: "Writes a raw disk image, such as a distribution's cloud image, and a cloud-init seed that names the machine, then runs a script in the installed Linux.",
  }),
  "template.installWindows": msg({
    context: "template.installWindows",
    message: "Install Windows",
  }),
  "template.installWindowsDescription": msg({
    context: "template.installWindowsDescription",
    message: "Partitions the disk, applies an image, adds the drivers for the machine's model and writes the answer file.",
  }),
  "template.installWindowsJoinDescription": msg({
    context: "template.installWindowsJoinDescription",
    message: "Partitions the disk, applies an image, adds the drivers for the machine's model and writes the answer file, then joins the domain in Windows.",
  }),
  "token.lifetime": msg({
    context: "token.lifetime",
    message: "A token lasts 1 to {max} days.",
  }),
  "token.nameTaken": msg({
    context: "token.nameTaken",
    message: "You have a token of that name already. Choose another name, or revoke that token first.",
  }),
  "token.noRole": msg({
    context: "token.noRole",
    message: "Your account has no role, so it cannot have a token.",
  }),
  "token.onlyOwnerRevokes": msg({
    context: "token.onlyOwnerRevokes",
    message: "Only the token's owner or an administrator can revoke it.",
  }),
  "token.roleTooHigh": msg({
    context: "token.roleTooHigh",
    message: "A token can do at most what you can, and you are {role}.",
  }),
  "uefiCa.name": msg({
    context: "uefiCa.name",
    message: "{cas, select, ca2011 {Microsoft's third-party UEFI CA 2011} ca2023 {Microsoft's third-party UEFI CA 2023} both {Microsoft's third-party UEFI CAs 2011 and 2023} other {Microsoft's third-party UEFI CA}}",
  }),
  "updates.badAnswer": msg({
    context: "updates.badAnswer",
    message: "GitHub's answer could not be read.",
  }),
  "updates.checkOff": msg({
    context: "updates.checkOff",
    message: "Update checks are switched off in the Updates settings.",
  }),
  "updates.fromSource": msg({
    context: "updates.fromSource",
    message: "This server was built from source, so it does not check for updates.",
  }),
  "updates.gitHubFailed": msg({
    context: "updates.gitHubFailed",
    message: "GitHub answered with an error ({status}).",
  }),
  "updates.noNetwork": msg({
    context: "updates.noNetwork",
    message: "GitHub could not be reached.",
  }),
  "updates.rateLimited": msg({
    context: "updates.rateLimited",
    message: "GitHub turned the check down for now. Too many requests came from this address.",
  }),
  "updates.timeout": msg({
    context: "updates.timeout",
    message: "GitHub did not answer in time.",
  }),
  "upload.beingChecked": msg({
    context: "upload.beingChecked",
    message: "This upload is being checked or written to. Ask again in a few seconds.",
  }),
  "upload.beyondLength": msg({
    context: "upload.beyondLength",
    message: "This chunk ends past the end of the file. Upload the file this session was created for.",
  }),
  "upload.chunkBusy": msg({
    context: "upload.chunkBusy",
    message: "Another request is using this upload. Wait a few seconds, then send the chunk again.",
  }),
  "upload.chunkSize": msg({
    context: "upload.chunkSize",
    message: "A chunk holds 1 to {max} bytes. Send the file in smaller chunks.",
  }),
  "upload.complete": msg({
    context: "upload.complete",
    message: "This upload is complete. Nothing more needs to be sent.",
  }),
  "upload.compressedDamaged": msg({
    context: "upload.compressedDamaged",
    message: "The compressed file is damaged: {detail}",
  }),
  "upload.contentLength": msg({
    context: "upload.contentLength",
    message: "Send every chunk with a Content-Length header.",
  }),
  "upload.conversionFailed": msg({
    context: "upload.conversionFailed",
    message: "The image could not be converted. {detail}",
  }),
  "upload.conversionOutOfSpace": msg({
    context: "upload.conversionOutOfSpace",
    message: "The store volume ran out of space while the image was converted. Free some space and complete the upload again.",
  }),
  "upload.cutOff": msg({
    context: "upload.cutOff",
    message: "The chunk ended before all of it arrived. Send it again.",
  }),
  "upload.diskFull": msg({
    context: "upload.diskFull",
    message: "The image store is full. Free space on the server's store volume, then continue the upload.",
  }),
  "upload.failed": msg({
    context: "upload.failed",
    message: "The upload could not be added to the library. Look at the server log, then complete the upload again.",
  }),
  "upload.fileName": msg({
    context: "upload.fileName",
    message: "The file name must have 1 to {max} characters and no control characters.",
  }),
  "upload.gone": msg({
    context: "upload.gone",
    message: "This upload no longer exists. Select the file again to upload it.",
  }),
  "upload.inUse": msg({
    context: "upload.inUse",
    message: "This upload is in use. Try again in a few seconds.",
  }),
  "upload.incomplete": msg({
    context: "upload.incomplete",
    message: "Not all of the file has arrived. Continue the upload from the offset in the Upload-Offset header.",
  }),
  "upload.kind": msg({
    context: "upload.kind",
    message: "Choose an image, a driver package or a files package.",
  }),
  "upload.length": msg({
    context: "upload.length",
    message: "The file must not be empty and must fit on the server's store volume.",
  }),
  "upload.noQemuImg": msg({
    context: "upload.noQemuImg",
    message: "This is a qcow2 image, and qemu-img is not installed on the server. Install qemu-img there and complete the upload again, or convert the file with qemu-img convert -O raw <file> disk.raw and upload disk.raw.",
  }),
  "upload.noSpace": msg({
    context: "upload.noSpace",
    message: "The image store needs {required} free for this upload but has {available}. Free space on the server's store volume or discard unfinished uploads, then try again.",
  }),
  "upload.noXz": msg({
    context: "upload.noXz",
    message: "This file is compressed with xz, which is not installed on the server. Install xz there and complete the upload again, or unpack the file with xz -d and upload the disk image it holds.",
  }),
  "upload.notAnImage": msg({
    context: "upload.notAnImage",
    message: "This file is neither a WIM image nor a disk image with a GUID partition table. Upload a WIM or ESD file, or a disk image such as a distribution's cloud image.",
  }),
  "upload.offsetHeader": msg({
    context: "upload.offsetHeader",
    message: "Send the position of the chunk in the file in the Upload-Offset header.",
  }),
  "upload.offsetMismatch": msg({
    context: "upload.offsetMismatch",
    message: "The server holds a different part of this file. Continue from the offset in the Upload-Offset header.",
  }),
  "upload.qcow2Backing": msg({
    context: "upload.qcow2Backing",
    message: "The qcow2 image depends on a backing file. Make a standalone image with qemu-img convert -O qcow2 <file> standalone.qcow2 and upload that.",
  }),
  "upload.qcow2Encrypted": msg({
    context: "upload.qcow2Encrypted",
    message: "The qcow2 image is encrypted. Upload an image that is not.",
  }),
  "upload.qcow2ExternalData": msg({
    context: "upload.qcow2ExternalData",
    message: "The qcow2 image keeps its data in an external file. Convert it with qemu-img convert -O raw <file> disk.raw and upload disk.raw.",
  }),
  "upload.qcow2TooShort": msg({
    context: "upload.qcow2TooShort",
    message: "The qcow2 image is too short to be one.",
  }),
  "upload.restarted": msg({
    context: "upload.restarted",
    message: "The server lost part of this upload. Send the file again from the start.",
  }),
  "upload.serverStopping": msg({
    context: "upload.serverStopping",
    message: "The server is stopping. Complete the upload again once it is back.",
  }),
  "upload.stalled": msg({
    context: "upload.stalled",
    message: "The chunk stopped arriving for too long. Send it again.",
  }),
  "upload.unreadableFormat": msg({
    context: "upload.unreadableFormat",
    message: "This is a {format} disk image, which DDT does not read. Convert it with qemu-img convert -O raw <file> disk.raw and upload disk.raw, or upload the distribution's raw or qcow2 image.",
  }),
  "upload.windowsPackageFile": msg({
    context: "upload.windowsPackageFile",
    message: "Upload a .msu or .cab file, a zip of them, or the Languages and Optional Features ISO.",
  }),
  "user.changedWhileSaving": msg({
    context: "user.changedWhileSaving",
    message: "The account changed while this was saved. Look at it again.",
  }),
  "user.directoryPassword": msg({
    context: "user.directoryPassword",
    message: "{name} signs in with its directory password. Reset it in the directory.",
  }),
  "user.directoryProvidesNames": msg({
    context: "user.directoryProvidesNames",
    message: "The directory provides the display name and email address of {name}. Change them there; DDT takes them over at its next sign-in.",
  }),
  "user.displayNameEmpty": msg({
    context: "user.displayNameEmpty",
    message: "Enter the name DDT shows for the account.",
  }),
  "user.displayNameTooLong": msg({
    context: "user.displayNameTooLong",
    message: "A display name can have at most {max} characters.",
  }),
  "user.email": msg({
    context: "user.email",
    message: "Enter an email address such as jane@corp.example, or leave it empty.",
  }),
  "user.lastAdministrator": msg({
    context: "user.lastAdministrator",
    message: "{name} is the last enabled administrator. Make another account an administrator first.",
  }),
  "user.nameEmpty": msg({
    context: "user.nameEmpty",
    message: "Enter a user name.",
  }),
  "user.nameTaken": msg({
    context: "user.nameTaken",
    message: "There is an account named {name} already.",
  }),
  "user.nameTooLong": msg({
    context: "user.nameTooLong",
    message: "A user name can have at most {max} characters.",
  }),
  "user.ownAdministratorRole": msg({
    context: "user.ownAdministratorRole",
    message: "You cannot take the Administrator role from your own account. Another administrator can.",
  }),
  "user.ownDelete": msg({
    context: "user.ownDelete",
    message: "You cannot delete your own account. Another administrator can.",
  }),
  "user.ownDisable": msg({
    context: "user.ownDisable",
    message: "You cannot disable your own account. Another administrator can.",
  }),
  "user.ownPassword": msg({
    context: "user.ownPassword",
    message: "Change your own password on the Account page.",
  }),
  "user.ownSecondFactor": msg({
    context: "user.ownSecondFactor",
    message: "Turn off your own second factor on the Account page.",
  }),
  "user.role": msg({
    context: "user.role",
    message: "Choose Administrator, Operator or Viewer.",
  }),
  "user.roleFromDirectoryGroupMap": msg({
    context: "user.roleFromDirectoryGroupMap",
    message: "The role of {name} comes from its directory groups through the directory's group map, at each sign-in. Change its groups in the directory, or the map on the Sign-in page.",
  }),
  "user.roleFromSingleSignOnGroupMap": msg({
    context: "user.roleFromSingleSignOnGroupMap",
    message: "The role of {name} comes from its single sign-on groups through the single sign-on group map, at each sign-in. Change its groups at the provider, or the map on the Sign-in page.",
  }),
  "user.singleSignOnPassword": msg({
    context: "user.singleSignOnPassword",
    message: "{name} signs in through single sign-on and has no password in DDT.",
  }),
  "valueTemplate.filterNeedsCount": msg({
    context: "valueTemplate.filterNeedsCount",
    message: "In {placeholder}, {filter} needs a number of characters from 1 to {max}, such as {filter}:12.",
  }),
  "valueTemplate.filterTakesNoCount": msg({
    context: "valueTemplate.filterTakesNoCount",
    message: "In {placeholder}, {filter} takes no number. Remove the colon and what follows it.",
  }),
  "valueTemplate.noValue": msg({
    context: "valueTemplate.noValue",
    message: "The machine has no value for {placeholder}.",
  }),
  "valueTemplate.unknownFilter": msg({
    context: "valueTemplate.unknownFilter",
    message: "{placeholder} uses the filter ''{filter}'', which DDT does not have. The filters are {filters}.",
  }),
  "valueTemplate.unknownName": msg({
    context: "valueTemplate.unknownName",
    message: "{placeholder} uses {name}, which is not a machine fact or a declared value. Check the spelling.",
  }),
  "values.cannotWorkOut": msg({
    context: "values.cannotWorkOut",
    message: "{name} cannot be worked out. {problem}",
  }),
  "values.computerName": msg({
    context: "values.computerName",
    message: "The computer name ''{value}'' cannot be used. {problem}",
  }),
  "values.cycle": msg({
    context: "values.cycle",
    message: "{name} cannot be worked out, because it is made from itself: {path}.",
  }),
  "values.fact": msg({
    context: "values.fact",
    message: "{name} is a fact of the machine, which a value cannot set.",
  }),
  "values.inputRequired": msg({
    context: "values.inputRequired",
    message: "{label} needs an answer before the run can start.",
  }),
  "wim.compressedList": msg({
    context: "wim.compressedList",
    message: "This WIM file stores its image list compressed, which DDT cannot read.",
  }),
  "wim.encrypted": msg({
    context: "wim.encrypted",
    message: "This image is encrypted (an ESD from Windows Update) and cannot be applied.",
  }),
  "wim.incomplete": msg({
    context: "wim.incomplete",
    message: "This WIM file is incomplete or damaged.",
  }),
  "wim.listDamaged": msg({
    context: "wim.listDamaged",
    message: "The image list in this WIM file is damaged.",
  }),
  "wim.listMismatch": msg({
    context: "wim.listMismatch",
    message: "The image list in this WIM file does not match its header.",
  }),
  "wim.listNotUtf16": msg({
    context: "wim.listNotUtf16",
    message: "The image list in this WIM file is not UTF-16 text, which DDT cannot read.",
  }),
  "wim.listTooLarge": msg({
    context: "wim.listTooLarge",
    message: "The image list in this WIM file is too large.",
  }),
  "wim.noX64Image": msg({
    context: "wim.noX64Image",
    message: "This WIM holds no x64 Windows image.",
  }),
  "wim.notAWim": msg({
    context: "wim.notAWim",
    message: "This file is not a WIM image.",
  }),
  "wim.pipable": msg({
    context: "wim.pipable",
    message: "Pipable WIM files are not supported. Export the image into a regular WIM first.",
  }),
  "wim.split": msg({
    context: "wim.split",
    message: "Split WIM files (.swm) are not supported. Export the image into a single WIM first.",
  }),
  "wim.version": msg({
    context: "wim.version",
    message: "This WIM file uses format version 0x{version}, which DDT does not support.",
  }),
};
