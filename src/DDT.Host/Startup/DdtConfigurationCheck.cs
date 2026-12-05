// Copyright (C) 2026 Davicloud
// SPDX-License-Identifier: GPL-3.0-or-later
// Part of DDT, the Davicloud Deployment Toolkit. Additional terms under GPL section 7 apply, see NOTICE.

using DDT.Core.Configuration;
using DDT.Pxe;
using DDT.Server.Authentication;
using DDT.Server.Configuration;
using DDT.Server.Deployments;
using DDT.Server.Ldap;
using DDT.Server.LinuxBoot;
using DDT.Server.Machines;
using DDT.Server.Security;
using DDT.Server.Settings;
using DDT.Server.Updates;

namespace DDT.Host.Startup;

// Stops the server before any section is used, with every configuration mistake DDT recognises in one message. A key
// that nothing reads is silently ignored, so every key under DDT must be one that DDT reads, whatever roles run here.
public static class DdtConfigurationCheck
{
    // Listed by hand, because binding DdtOptions with ErrorOnUnknownConfiguration would refuse every section.
    private static readonly string[] s_rootKeys =
        ["Roles", "StorePath", "Database", "RequireHttps", "Https", "ImportFolders", "Deployment", "Machines", "Ldap", "Oidc", "ForwardedHeaders", "Pxe", "Agent", "LinuxBoot", "Updates"];

    public static void Validate(IConfiguration configuration, DdtOptions options, IReadOnlySet<DeploymentRole> roles)
    {
        IReadOnlyList<string> problems = FindProblems(configuration, options, roles);

        if (problems.Count > 0)
        {
            throw new InvalidOperationException(
                "The configuration is not valid:" + Environment.NewLine + string.Join(Environment.NewLine, problems));
        }
    }

    public static IReadOnlyList<string> FindProblems(IConfiguration configuration, DdtOptions options, IReadOnlySet<DeploymentRole> roles)
    {
        ArgumentNullException.ThrowIfNull(configuration);
        ArgumentNullException.ThrowIfNull(options);
        ArgumentNullException.ThrowIfNull(roles);

        List<string> problems = [];
        AddUnknownRootKeys(configuration, problems);
        PxeOptions? pxe = ReadSections(configuration, problems);

        // Checks the values that configuration sets for each settings section. The rest are set on the settings page.
        problems.AddRange(ConfiguredSettings.FindProblems(configuration, roles.Contains(DeploymentRole.Pxe)));

        // Netboot settings that only configuration decides. They're only checked where netboot is served.
        if (pxe is not null && roles.Contains(DeploymentRole.Pxe))
        {
            Add(problems, PxeOptions.SectionName, PxeSetup.FindBootDirectoryProblems(pxe, options.StorePath, configuration));
        }

        return problems;
    }

    private static void AddUnknownRootKeys(IConfiguration configuration, List<string> problems)
    {
        foreach (IConfigurationSection child in configuration.GetSection(DdtOptions.SectionName).GetChildren())
        {
            if (!s_rootKeys.Contains(child.Key, StringComparer.OrdinalIgnoreCase))
            {
                problems.Add(
                    $"{child.Path} is not a setting DDT reads. The keys under {DdtOptions.SectionName} are " +
                    $"{string.Join(", ", s_rootKeys)}.");
            }
        }
    }

    // The binder stops at the first object with an unknown key, so nested objects are read separately, and first. Their
    // section then reports the same failure again, and Report skips that duplicate.
    private static PxeOptions? ReadSections(IConfiguration configuration, List<string> problems)
    {
        _ = Read(
            configuration,
            $"{DeploymentOptions.SectionName}:{nameof(DeploymentOptions.LocalAdministrator)}",
            problems,
            (section, binder) => section.Get<LocalAdministratorOptions>(binder));
        _ = Read(
            configuration,
            $"{DeploymentOptions.SectionName}:{nameof(DeploymentOptions.Domain)}",
            problems,
            (section, binder) => section.Get<DomainOptions>(binder));

        foreach (IConfigurationSection target in configuration.GetSection($"{PxeOptions.SectionName}:{nameof(PxeOptions.BootTargets)}").GetChildren())
        {
            _ = Read(configuration, target.Path, problems, (section, binder) => section.Get<BootTargetOptions>(binder));
        }

        _ = Read(configuration, HttpsOptions.SectionName, problems, (section, binder) => section.Get<HttpsOptions>(binder));
        _ = Read(configuration, AgentReleaseOptions.SectionName, problems, (section, binder) => section.Get<AgentReleaseOptions>(binder));
        _ = Read(configuration, LinuxBootOptions.SectionName, problems, (section, binder) => section.Get<LinuxBootOptions>(binder));

        _ = Read(configuration, LdapOptions.SectionName, problems, (section, binder) => section.Get<LdapOptions>(binder) ?? new());
        _ = Read(configuration, OidcOptions.SectionName, problems, (section, binder) => section.Get<OidcOptions>(binder) ?? new());
        _ = Read(configuration, DeploymentOptions.SectionName, problems, (section, binder) => section.Get<DeploymentOptions>(binder) ?? new());
        _ = Read(configuration, MachineOptions.SectionName, problems, (section, binder) => section.Get<MachineOptions>(binder) ?? new());
        _ = Read(configuration, UpdateOptions.SectionName, problems, (section, binder) => section.Get<UpdateOptions>(binder) ?? new());
        _ = Read(
            configuration,
            DdtForwardedHeadersOptions.SectionName,
            problems,
            (section, binder) => section.Get<DdtForwardedHeadersOptions>(binder) ?? new());

        return Read(configuration, PxeOptions.SectionName, problems, (section, binder) => section.Get<PxeOptions>(binder) ?? new());
    }

    private static void Strict(BinderOptions binder) => binder.ErrorOnUnknownConfiguration = true;

    // The caller binds the concrete type, because the binding generator can't bind a type parameter. A section with an
    // unknown key is read again without the key check, so the unknown key doesn't hide the section's values.
    private static T? Read<T>(
        IConfiguration configuration,
        string sectionName,
        List<string> problems,
        Func<IConfigurationSection, Action<BinderOptions>?, T?> bind)
        where T : class
    {
        IConfigurationSection section = configuration.GetSection(sectionName);

        try
        {
            return bind(section, Strict);
        }
        catch (InvalidOperationException exception)
        {
            Report(problems, section, exception);
        }

        try
        {
            return bind(section, null);
        }
        catch (InvalidOperationException exception)
        {
            Report(problems, section, exception);

            return null;
        }
    }

    // A value that can't be converted fails both reads, and a failing nested object also fails its section's read. Each
    // message is only reported once.
    private static void Report(List<string> problems, IConfigurationSection section, InvalidOperationException exception)
    {
        if (!problems.Exists(problem => problem.EndsWith(exception.Message, StringComparison.Ordinal)))
        {
            problems.Add($"{section.Path} could not be read. Correct or remove the setting this names: {exception.Message}");
        }
    }

    private static void Add(List<string> problems, string sectionName, IReadOnlyList<SettingProblem> found) =>
        problems.AddRange(found.Select(problem => problem.Describe(sectionName)));
}
