// Copyright (C) 2026 Davicloud
// SPDX-License-Identifier: GPL-3.0-or-later
// Part of DDT, the Davicloud Deployment Toolkit. Additional terms under GPL section 7 apply, see NOTICE.

using System.Text.Json.Serialization.Metadata;
using DDT.Contracts.Settings;
using DDT.Server.Updates;
using Microsoft.Extensions.Configuration;

namespace DDT.Server.Settings;

public sealed class UpdateSettingsSection() : SettingsSectionDefinition<UpdateOptions>(
    SettingsSectionNames.Updates,
    UpdateOptions.SectionName,
    SettingsSectionKind.Live,
    [
        new("Check"),
        new("PreReleases"),
    ])
{
    protected override JsonTypeInfo<UpdateOptions> TypeInfo => SettingsJsonContext.Default.UpdateOptions;

    protected override UpdateOptions? Bind(IConfigurationSection section) => section.Get<UpdateOptions>();
}
