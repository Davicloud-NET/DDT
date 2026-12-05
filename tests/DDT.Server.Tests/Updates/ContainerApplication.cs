// Copyright (C) 2026 Davicloud
// SPDX-License-Identifier: GPL-3.0-or-later
// Part of DDT, the Davicloud Deployment Toolkit. Additional terms under GPL section 7 apply, see NOTICE.

using DDT.Contracts.Server;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;

namespace DDT.Server.Tests.Updates;

// A server that runs as the container image does, so it checks for updates.
public class ContainerApplication : SettingsApplication
{
    public ContainerApplication()
        : this([])
    {
    }

    protected ContainerApplication(params (string Key, string Value)[] settings)
        : base(settings)
    {
    }

    protected override void ConfigureTestHost(IWebHostBuilder builder)
    {
        base.ConfigureTestHost(builder);
        builder.ConfigureTestServices(services => services.AddSingleton(typeof(InstallKind), InstallKind.Container));
    }
}
