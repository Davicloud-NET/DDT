// Copyright (C) 2026 Davicloud
// SPDX-License-Identifier: GPL-3.0-or-later
// Part of DDT, the Davicloud Deployment Toolkit. Additional terms under GPL section 7 apply, see NOTICE.

using DDT.Contracts.Server;
using DDT.Server.Authentication;
using DDT.Server.Updates;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Routing;

namespace DDT.Server.Endpoints;

// Whether a newer release of the server is out. Installing it comes later.
public static class ServerUpdateEndpoints
{
    public static RouteGroupBuilder MapServerUpdateEndpoints(this RouteGroupBuilder group)
    {
        ArgumentNullException.ThrowIfNull(group);

        group.MapGet("/update", ReadUpdate).RequireAuthorization(DdtPolicies.Administrator);
        group.MapPost("/update/check", CheckAsync).RequireAuthorization(DdtPolicies.Administrator);

        return group;
    }

    private static Ok<UpdateView> ReadUpdate(UpdateViews views) => TypedResults.Ok(views.Describe());

    private static async Task<Results<Ok<UpdateView>, ProblemHttpResult>> CheckAsync(
        UpdateViews views,
        UpdateChecker checker,
        CancellationToken cancellationToken) =>
        views.Refusal is { } refusal
            ? ServerProblems.Problem(refusal, StatusCodes.Status409Conflict)
            : TypedResults.Ok(await checker.CheckNowAsync(cancellationToken).ConfigureAwait(false));
}
