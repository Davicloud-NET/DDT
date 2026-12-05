// Copyright (C) 2026 Davicloud
// SPDX-License-Identifier: GPL-3.0-or-later
// Part of DDT, the Davicloud Deployment Toolkit. Additional terms under GPL section 7 apply, see NOTICE.

using System.Collections.Concurrent;
using DDT.Server.Live;
using Microsoft.AspNetCore.SignalR;

namespace DDT.Server.Tests.Updates;

// The live hub without connections. It keeps every event that was sent, with the groups it went to.
public sealed class RecordingHub : IHubContext<LiveHub>, IHubClients
{
    public ConcurrentQueue<(IReadOnlyList<string> Groups, string Event, object? Payload)> Sent { get; } = new();

    public IHubClients Clients => this;

    public IGroupManager Groups => throw new NotSupportedException();

    public IClientProxy All => To(["*"]);

    public IClientProxy AllExcept(IReadOnlyList<string> excludedConnectionIds) => To(["*"]);

    public IClientProxy Client(string connectionId) => To([connectionId]);

    IClientProxy IHubClients<IClientProxy>.Clients(IReadOnlyList<string> connectionIds) => To(connectionIds);

    public IClientProxy Group(string groupName) => To([groupName]);

    public IClientProxy GroupExcept(string groupName, IReadOnlyList<string> excludedConnectionIds) => To([groupName]);

    IClientProxy IHubClients<IClientProxy>.Groups(IReadOnlyList<string> groupNames) => To(groupNames);

    public IClientProxy User(string userId) => To([userId]);

    public IClientProxy Users(IReadOnlyList<string> userIds) => To(userIds);

    private Proxy To(IReadOnlyList<string> groups) => new(this, groups);

    private sealed class Proxy(RecordingHub hub, IReadOnlyList<string> groups) : IClientProxy
    {
        public Task SendCoreAsync(string method, object?[] args, CancellationToken cancellationToken = default)
        {
            hub.Sent.Enqueue((groups, method, args.FirstOrDefault()));

            return Task.CompletedTask;
        }
    }
}
