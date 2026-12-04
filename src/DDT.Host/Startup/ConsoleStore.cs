// Copyright (C) 2026 Davicloud
// SPDX-License-Identifier: GPL-3.0-or-later
// Part of DDT, the Davicloud Deployment Toolkit. Additional terms under GPL section 7 apply, see NOTICE.

using DDT.Server.Configuration;
using DDT.Server.Data;

namespace DDT.Host.Startup;

// The database and store a console verb works on, from the same configuration the service reads.
public static class ConsoleStore
{
    // Tests pass configuration, so they don't read the machine's ddt.ini.
    public static (DatabaseProvider Provider, string StorePath) Read(IConfiguration? configuration)
    {
        configuration ??= Configuration();
        DdtOptions options = configuration.GetSection(DdtOptions.SectionName).Get<DdtOptions>() ?? new DdtOptions();

        return (DatabaseProviders.Choose(options.Database, configuration.GetConnectionString(DatabaseProviders.ConnectionStringName)), options.StorePath);
    }

    private static IConfiguration Configuration()
    {
        ConfigurationBuilder builder = new();
        builder.AddJsonFile(Path.Combine(AppContext.BaseDirectory, "appsettings.json"), optional: true);
        builder.AddEnvironmentVariables();
        BootstrapFile.Add(builder, BootstrapFile.DefaultPath);

        return builder.Build();
    }
}
