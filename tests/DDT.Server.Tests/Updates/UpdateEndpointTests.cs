// Copyright (C) 2026 Davicloud
// SPDX-License-Identifier: GPL-3.0-or-later
// Part of DDT, the Davicloud Deployment Toolkit. Additional terms under GPL section 7 apply, see NOTICE.

using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Threading.Channels;
using DDT.Contracts.Server;
using DDT.Core;
using DDT.Server.About;
using DDT.Server.Authentication;
using DDT.Server.Live;
using DDT.Server.Updates;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace DDT.Server.Tests.Updates;

// GET /api/server/update and POST /api/server/update/check, on a server installed as a container.
public sealed class UpdateEndpointTests(ContainerApplication application) : IClassFixture<ContainerApplication>
{
    private static CancellationToken Cancellation => TestContext.Current.CancellationToken;

    [Theory]
    [InlineData(DdtRoleNames.Operator)]
    [InlineData(DdtRoleNames.Viewer)]
    public async Task OnlyAnAdministratorReadsOrChecks(string role)
    {
        using SignedInClient client = await application.SignInAsync(role);

        Assert.Equal(HttpStatusCode.Forbidden, (await client.GetAsync("/api/server/update")).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await client.PostAsync("/api/server/update/check")).StatusCode);
    }

    [Fact]
    public async Task AnAdministratorReadsWhatTheServerKnows()
    {
        SignedInClient administrator = await application.AdministratorAsync();

        UpdateView view = await RegisteredMachine.ReadAsync<UpdateView>(await administrator.GetAsync("/api/server/update"));

        Assert.Equal(application.Services.GetRequiredService<AboutCatalog>().Info.Version, view.CurrentVersion);
        Assert.Equal(InstallKind.Container, view.InstallKind);
        Assert.True(view.CheckEnabled);
        Assert.False(view.PreReleases);
    }

    [Fact]
    public async Task AnAdministratorsApiTokenMayRead()
    {
        string userName = await application.CreateUserAsync(DdtRoleNames.Administrator);
        (_, string secret) = await application.SeedTokenAsync(userName, DdtRoleNames.Administrator);
        using HttpClient client = application.CreateClient();
        using HttpRequestMessage request = new(HttpMethod.Get, new Uri("/api/server/update", UriKind.Relative));
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", secret);

        Assert.Equal(HttpStatusCode.OK, (await client.SendAsync(request, Cancellation)).StatusCode);
    }

    // The only test here that checks, because the checker asks GitHub at most once a minute.
    [Fact]
    public async Task CheckingNowAnswersWithTheViewAndPushesIt()
    {
        ReleaseVersion.TryParse(application.Services.GetRequiredService<AboutCatalog>().Info.Version, out ReleaseVersion running);
        ReleaseVersion newer = running with { Build = running.Build + 1 };
        application.Releases.Answer = new ReleaseFeedAnswer(new PublishedRelease(newer, $"v{newer}", false, null, null, null, null));
        SignedInClient administrator = await application.AdministratorAsync();
        await using LiveListener listener = await LiveListener.StartAsync(application, administrator);
        ChannelReader<UpdateView> pushed = listener.Listen<UpdateView>(LiveEvents.UpdateChanged);

        UpdateView view = await RegisteredMachine.ReadAsync<UpdateView>(await administrator.PostAsync("/api/server/update/check"));

        Assert.Equal(newer.ToString(), view.Available?.Version);
        Assert.Equal($"curl -fsSL https://github.com/Davicloud-NET/DDT/releases/download/v{newer}/install.sh | sudo sh", view.Command);
        Assert.Equal(newer.ToString(), (await LiveListener.NextAsync(pushed)).Available?.Version);
    }

    [Fact]
    public async Task CheckingNowIsRefusedWhileTheCheckIsOff()
    {
        using CheckOffApplication off = new();
        using SignedInClient administrator = await off.SignInAsync(DdtRoleNames.Administrator);

        HttpResponseMessage response = await administrator.PostAsync("/api/server/update/check");

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.Equal("updates.checkOff", (await response.Content.ReadFromJsonAsync<ProblemDetails>(TestJson.Options, Cancellation))?.Extensions["code"]?.ToString());
        Assert.Equal(0, off.Releases.Calls);
    }

    [Fact]
    public async Task CheckingNowIsRefusedForAServerBuiltFromSource()
    {
        using DdtApplication source = new();
        using SignedInClient administrator = await source.SignInAsync(DdtRoleNames.Administrator);

        HttpResponseMessage response = await administrator.PostAsync("/api/server/update/check");

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.Equal(0, source.Releases.Calls);
    }
}
