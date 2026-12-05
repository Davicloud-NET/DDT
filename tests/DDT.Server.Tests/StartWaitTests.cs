// Copyright (C) 2026 Davicloud
// SPDX-License-Identifier: GPL-3.0-or-later
// Part of DDT, the Davicloud Deployment Toolkit. Additional terms under GPL section 7 apply, see NOTICE.

using DDT.Host.Startup;
using Microsoft.Extensions.Configuration;
using Xunit;

namespace DDT.Server.Tests;

// The wait that decides whether Windows Installer keeps an upgrade.
public sealed class StartWaitTests
{
    private static readonly Uri s_address = new("https://localhost:8443/");

    private readonly ManualTimeProvider _time = new();

    [Fact]
    public void AServerThatListensAfterAWhileIsUp()
    {
        int asked = 0;
        StartWait wait = new(() => (true, 7), _ => ++asked == 4, _time.Advance, _time);

        Assert.Null(wait.Run(s_address));
        Assert.Equal(4, asked);
    }

    [Fact]
    public void AServiceThatWindowsRestartedDidNotStart()
    {
        int process = 7;
        StartWait wait = new(() => (true, process), _ => false, _ => process = 8, _time);

        Assert.Contains("stopped while it was starting", wait.Run(s_address), StringComparison.Ordinal);
    }

    [Fact]
    public void AServiceThatStoppedDidNotStart()
    {
        bool running = true;
        StartWait wait = new(() => (running, 7), _ => false, _ => running = false, _time);

        Assert.Contains("stopped while it was starting", wait.Run(s_address), StringComparison.Ordinal);
    }

    // Something else on the port must not pass for the server.
    [Fact]
    public void AListeningPortOfAServiceThatStoppedIsNoStart()
    {
        bool running = true;
        StartWait wait = new(() => (running, 7), _ => !(running = false), _ => { }, _time);

        Assert.Contains("stopped while it was starting", wait.Run(s_address), StringComparison.Ordinal);
    }

    [Fact]
    public void AServerThatNeverListensRunsOutOfPatience()
    {
        DateTimeOffset started = _time.GetUtcNow();
        StartWait wait = new(() => (true, 7), _ => false, _time.Advance, _time);

        Assert.Contains("didn't listen on https://localhost:8443/", wait.Run(s_address), StringComparison.Ordinal);
        Assert.Equal(StartWait.Patience, _time.GetUtcNow() - started);
    }

    [Theory]
    [InlineData("https://*:8443", "https://localhost:8443/")]
    [InlineData("https://+:8443", "https://localhost:8443/")]
    [InlineData("https://0.0.0.0:7152", "https://127.0.0.1:7152/")]
    [InlineData("https://[::]:7152", "https://[::1]:7152/")]
    [InlineData("https://10.75.35.2:443", "https://10.75.35.2/")]
    public void TheAddressIsTheEndpointAsThisComputerReachesIt(string url, string address)
    {
        Assert.Equal(address, StartWait.AddressIn(Configuration(("Kestrel:Endpoints:Https:Url", url)))?.AbsoluteUri);
    }

    [Fact]
    public void TheBootEndpointAloneIsNoAddress()
    {
        Assert.Null(StartWait.AddressIn(Configuration(("Kestrel:Endpoints:Boot:Url", "http://*:8080"))));
        Assert.Equal(
            "http://localhost:5000/",
            StartWait.AddressIn(Configuration(("Kestrel:Endpoints:Boot:Url", "http://*:8080"), ("Kestrel:Endpoints:Http:Url", "http://*:5000")))?.AbsoluteUri);
    }

    private static IConfiguration Configuration(params (string Key, string Value)[] settings) =>
        new ConfigurationBuilder().AddInMemoryCollection(settings.Select(setting => new KeyValuePair<string, string?>(setting.Key, setting.Value))).Build();
}
