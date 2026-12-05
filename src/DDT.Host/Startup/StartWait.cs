// Copyright (C) 2026 Davicloud
// SPDX-License-Identifier: GPL-3.0-or-later
// Part of DDT, the Davicloud Deployment Toolkit. Additional terms under GPL section 7 apply, see NOTICE.

using System.Net.Sockets;
using DDT.Core.Windows;

namespace DDT.Host.Startup;

// Waits for the server an upgrade just started. Windows Installer puts the version before back when this fails.
public sealed class StartWait(Func<(bool Running, int ProcessId)> service, Func<Uri, bool> listens, Action<TimeSpan> pause, TimeProvider time)
{
    // The backup and the migrations take their time on a large database.
    public static readonly TimeSpan Patience = TimeSpan.FromMinutes(10);

    public static readonly TimeSpan Step = TimeSpan.FromSeconds(2);

    // The address on this computer of the endpoint the server listens on, or null when none is configured.
    public static Uri? AddressIn(IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(configuration);

        IConfigurationSection[] endpoints = [.. configuration.GetSection("Kestrel:Endpoints").GetChildren()];
        string? url = (endpoints.FirstOrDefault(endpoint => endpoint.Key.Equals("Https", StringComparison.OrdinalIgnoreCase))
            ?? endpoints.FirstOrDefault(endpoint => !endpoint.Key.Equals("Boot", StringComparison.OrdinalIgnoreCase)))?["Url"];

        if (url is null || !Uri.TryCreate(url.Replace("*", "localhost", StringComparison.Ordinal).Replace("+", "localhost", StringComparison.Ordinal), UriKind.Absolute, out Uri? uri))
        {
            return null;
        }

        string host = uri.Host switch
        {
            "0.0.0.0" => "127.0.0.1",
            "[::]" => "[::1]",
            var named => named,
        };

        return new UriBuilder(uri.Scheme, host, uri.Port).Uri;
    }

    public static StartWait ForThisServer() => new(
        () =>
        {
            (_, bool running, int processId) = WindowsServices.State("DDT");

            return (running, processId);
        },
        Listens,
        Thread.Sleep,
        TimeProvider.System);

    // Returns what went wrong, or null once the server listens.
    public string? Run(Uri address)
    {
        ArgumentNullException.ThrowIfNull(address);

        (bool running, int processId) = service();

        if (!running)
        {
            return "The DDT service isn't running.";
        }

        DateTimeOffset deadline = time.GetUtcNow() + Patience;

        while (true)
        {
            bool up = listens(address);
            (bool stillRunning, int now) = service();

            // Windows restarts a service that failed, so a new process means the first one didn't make it.
            if (!stillRunning || now != processId)
            {
                return "The DDT service stopped while it was starting. The Application event log says why.";
            }

            if (up)
            {
                return null;
            }

            if (time.GetUtcNow() >= deadline)
            {
                return $"The DDT service runs, but didn't listen on {address} within {Patience.TotalMinutes:0} minutes.";
            }

            pause(Step);
        }
    }

    // The server listens once the database is migrated and every service of it has started.
    private static bool Listens(Uri address)
    {
        using CancellationTokenSource timeout = new(TimeSpan.FromSeconds(5));
        using TcpClient client = new();

        try
        {
            client.ConnectAsync(address.DnsSafeHost, address.Port, timeout.Token).AsTask().GetAwaiter().GetResult();

            return true;
        }
        catch (Exception exception) when (exception is SocketException or OperationCanceledException)
        {
            return false;
        }
    }
}
