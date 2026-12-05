// Copyright (C) 2026 Davicloud
// SPDX-License-Identifier: GPL-3.0-or-later
// Part of DDT, the Davicloud Deployment Toolkit. Additional terms under GPL section 7 apply, see NOTICE.

using DDT.Contracts.Server;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace DDT.Server.Updates;

public static class UpdatesServiceCollectionExtensions
{
    // The client for GitHub's REST API.
    public const string GitHubClient = "github-releases";

    // The daily check for a newer release. Tests put their own feed in place of GitHub.
    public static IServiceCollection AddDdtUpdates(this IServiceCollection services, InstallKind kind)
    {
        ArgumentNullException.ThrowIfNull(services);

        services.TryAddSingleton(TimeProvider.System);
        services.AddSingleton(typeof(InstallKind), kind);
        services.AddHttpClient(GitHubClient, client => client.Timeout = GitHubReleaseFeed.Timeout);
        services.TryAddSingleton<IReleaseFeed, GitHubReleaseFeed>();
        services.AddSingleton<UpdateState>();
        services.AddSingleton<UpdateViews>();
        services.AddSingleton<UpdateChecker>();
        services.AddHostedService(provider => provider.GetRequiredService<UpdateChecker>());

        return services;
    }
}
