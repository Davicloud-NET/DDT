// Copyright (C) 2026 Davicloud
// SPDX-License-Identifier: GPL-3.0-or-later
// Part of DDT, the Davicloud Deployment Toolkit. Additional terms under GPL section 7 apply, see NOTICE.

using DDT.Contracts;
using DDT.Contracts.Agents;
using DDT.Contracts.Server;
using DDT.Host.Helper;
using DDT.Host.Logging;
using DDT.Host.Startup;
using DDT.Pxe;
using DDT.Server.About;
using DDT.Server.Applications;
using DDT.Server.Authentication;
using DDT.Server.Autopilot;
using DDT.Server.Certificates;
using DDT.Server.Configuration;
using DDT.Server.Data;
using DDT.Server.Deployments;
using DDT.Server.Endpoints;
using DDT.Server.Images;
using DDT.Server.Live;
using DDT.Server.Machines;
using DDT.Server.Records;
using DDT.Server.Security;
using DDT.Server.Sequences;
using DDT.Server.Settings;
using DDT.Server.Updates;
using Microsoft.Extensions.Hosting.WindowsServices;
using Microsoft.Extensions.Logging.EventLog;

// The console verbs run next to a running server. They don't start a server themselves.
if (SettingsConsole.Handles(args))
{
    Environment.ExitCode = await SettingsConsole.RunAsync(args, Console.Out);

    return;
}

if (SetupConsole.Handles(args))
{
    using StringWriter said = new();
    using EchoWriter output = new(Console.Out, said);
    Environment.ExitCode = SetupConsole.Run(args, output);

    if (OperatingSystem.IsWindows())
    {
        SetupConsole.LogOutcome(args, said.ToString().Trim(), Environment.ExitCode);
    }

    return;
}

if (HelperService.Handles(args))
{
    if (!OperatingSystem.IsWindows())
    {
        Console.Error.WriteLine("The DDT Helper is a Windows service. On Linux the boot image comes from a Windows PC.");
        Environment.ExitCode = 2;

        return;
    }

    await HelperService.RunAsync();

    return;
}

if (BackupConsole.Handles(args))
{
    Environment.ExitCode = BackupConsole.Run(args, Console.Out);

    return;
}

if (RestoreConsole.Handles(args))
{
    Environment.ExitCode = RestoreConsole.Run(args, Console.Out);

    return;
}

bool service = WindowsServiceHelpers.IsWindowsService();

// Services start in System32. wwwroot and relative paths resolve against the program folder instead.
if (service)
{
    Directory.SetCurrentDirectory(AppContext.BaseDirectory);
}

var builder = WebApplication.CreateBuilder(args);

// Only the service reads ddt.ini, so tests and dotnet run on a machine with DDT installed don't pick it up.
if (service)
{
    BootstrapFile.Add(builder.Configuration, BootstrapFile.DefaultPath);

    // Registered by the MSI
    builder.Services.Configure<EventLogSettings>(eventLog =>
    {
        if (OperatingSystem.IsWindows())
        {
            eventLog.SourceName = "DDT";
        }
    });
}

builder.Services.AddWindowsService(windows => windows.ServiceName = "DDT");

DdtOptions options = builder.Configuration.GetSection(DdtOptions.SectionName).Get<DdtOptions>() ?? new DdtOptions();

// A service has no console. The event log only gets warnings, and the Server page offers these files for download.
if (service)
{
    builder.Logging.AddProvider(new FileLoggerProvider(LogFiles.FolderIn(options.StorePath), TimeProvider.System));
}
IReadOnlySet<DeploymentRole> roles = DeploymentRoles.Parse(options.Roles);
DdtConfigurationCheck.Validate(builder.Configuration, options, roles);

builder.AddServiceDefaults();

builder.Services.Configure<DdtOptions>(builder.Configuration.GetSection(DdtOptions.SectionName));

string activeRoles = string.Join(", ", roles.Order());

// Runs before Kestrel reads Kestrel:Certificates:Default at startup, so the files exist and are current by then.
ServerCertificates? certificates = CertificateBootstrap.Create(builder.Configuration, options);
CertificateCheck? certificateCheck = null;

if (certificates is not null)
{
    certificateCheck = await certificates.CheckAsync(CancellationToken.None);
    builder.AddDdtServerCertificates(certificates);
}

builder.Services.ConfigureHttpJsonOptions(json =>
{
    // A step's "kind" may come after its other members. Setting this on the JSON contexts only changes their own
    // options, not these.
    json.SerializerOptions.AllowOutOfOrderMetadataProperties = true;
    json.SerializerOptions.TypeInfoResolverChain.Insert(0, DdtJsonContext.Default);
    json.SerializerOptions.TypeInfoResolverChain.Insert(0, AgentJsonContext.Default);
});

builder.Services.AddAntiforgery(antiforgery =>
{
    antiforgery.HeaderName = CsrfHeaderNames.RequestToken;
    antiforgery.Cookie.Name = options.RequireHttps ? "__Host-ddt-csrf" : "ddt-csrf";
    antiforgery.Cookie.SameSite = SameSiteMode.Strict;
    antiforgery.Cookie.SecurePolicy = options.RequireHttps
        ? CookieSecurePolicy.Always
        : CookieSecurePolicy.SameAsRequest;
});

builder.Services.AddDdtData(builder.Configuration, options, new DatabaseStart(HostVersion.Informational, MayRestore: true));
builder.Services.AddDdtSettings();
builder.Services.AddDdtAuthentication(builder.Configuration, options);
builder.Services.AddDdtAuthorization();
builder.Services.AddDdtRateLimiting();
builder.Services.AddDdtForwardedHeaders();
builder.Services.AddDdtMachines();
builder.Services.AddDdtImages();
builder.Services.AddDdtDeployments();
builder.Services.AddDdtSequences();
builder.Services.AddDdtApplications();
builder.Services.AddDdtRecords();
builder.Services.AddDdtAutopilot();

// The MSI installs a service, and the container image sets DDT_INSTALL. Anything else runs from source.
InstallKind installKind = service ? InstallKind.Msi
    : string.Equals(Environment.GetEnvironmentVariable("DDT_INSTALL"), "container", StringComparison.OrdinalIgnoreCase) ? InstallKind.Container
    : InstallKind.Source;
builder.Services.AddDdtUpdates(installKind);

builder.Services.AddSingleton(AboutCatalog.Load(HostVersion.Informational, Path.Combine(AppContext.BaseDirectory, "legal")));

// Comes after the data services, so hosted services start in dependency order. Comes before the endpoint check,
// because the pxe role adds a Kestrel endpoint, and that changes which settings Kestrel honours.
PxeBootstrap? pxe = roles.Contains(DeploymentRole.Pxe) ? builder.AddDdtPxe(options.StorePath, PxeSettingsSource.Create) : null;

HttpsConfigurationCheck.Validate(builder.Configuration, options, roles);

var app = builder.Build();

HostLog.ActiveRoles(app.Logger, activeRoles);

if (certificates is not null && certificateCheck is not null)
{
    CertificateLog.Checked(app.Logger, certificates, certificateCheck);
}

app.MapDefaultEndpoints();

// Goes first, so everything after it sees the client's address and scheme instead of the proxy's. That includes the
// boot file log, HSTS, the rate limiter, Secure cookies and the same origin filters.
app.UseDdtForwardedHeaders();

app.UseRouting();

if (pxe is not null)
{
    app.UseDdtBootListener(pxe);
}

if (!app.Environment.IsDevelopment())
{
    app.UseHsts();
}

app.UseDefaultFiles();
app.UseStaticFiles();

// The rate limiter runs after authorization, so a request without a valid token can't use up the window of the
// machine named in its route. Anonymous endpoints pass authorization and are still limited per address.
app.UseAuthentication();
app.UseAuthorization();
app.UseRateLimiter();

// DisableCookieRedirect makes an unauthenticated API call return 401 instead of redirecting to a login page.
// ASP.NET Core infers the redirect per endpoint from metadata, so we can't rely on it.
RouteGroupBuilder api = app.MapGroup("/api")
    .DisableCookieRedirect()
    .AddEndpointFilter<SameOriginEndpointFilter>()
    .AddEndpointFilter<AntiforgeryEndpointFilter>();

api.MapGroup("/auth").MapAuthEndpoints();
api.MapGroup("/auth/2fa").MapTwoFactorEndpoints();
api.MapGroup("/auth/external").MapExternalLoginEndpoints();
api.MapGroup("/machines").MapMachineEndpoints().MapMachineRecordEndpoints().MapAutopilotEndpoints();
api.MapGroup("/images").MapImageEndpoints();
api.MapGroup("/images/import").MapImageImportEndpoints();
api.MapGroup("/deployments").MapDeploymentEndpoints();
api.MapGroup("/sequences").MapSequenceEndpoints();
api.MapGroup("/packages").MapPackageEndpoints();
api.MapGroup("/rules").MapRuleEndpoints();
api.MapGroup("/machine-roles").MapMachineRoleEndpoints();
api.MapGroup("/accounts").MapAccountEndpoints();
api.MapGroup("/applications").MapApplicationEndpoints();
api.MapGroup("/application-bundles").MapApplicationBundleEndpoints();
api.MapGroup("/about").MapAboutEndpoints();
api.MapGroup("/server").MapServerEndpoints();
api.MapGroup("/users").MapUserEndpoints();
api.MapGroup("/directory").MapDirectoryEndpoints();
api.MapGroup("/audit").MapAuditEndpoints();
api.MapGroup("/tokens").MapApiTokenEndpoints();
api.MapGroup("/boot-image").MapBootImageEndpoints();
api.MapGroup("/netboot").MapNetbootEndpoints();
api.MapGroup("/settings").MapSettingsEndpoints();

app.MapGroup("/api/agents").MapAgentEndpoints().MapAgentDeploymentEndpoints().MapAgentEnvironmentEndpoints().MapAgentRecordEndpoints();
app.MapBootImageUpload();

app.MapHub<LiveHub>("/hubs/live")
    .DisableCookieRedirect()
    .RequireAuthorization(DdtPolicies.Viewer)
    .AddEndpointFilter(new SameOriginHubFilter());

// An API route that doesn't exist is no page of the web: callers like an older agent take 404 as "none". GET alone,
// since a POST whose optional body has no content type would land here instead of on its endpoint.
app.MapFallback("api/{**rest}", () => Results.NotFound())
    .WithMetadata(new HttpMethodMetadata([HttpMethods.Get, HttpMethods.Head]))
    .AllowAnonymous();
app.MapFallbackToFile("index.html").AllowAnonymous();

app.Run();
