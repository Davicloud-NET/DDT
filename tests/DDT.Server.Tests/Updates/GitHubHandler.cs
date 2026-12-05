// Copyright (C) 2026 Davicloud
// SPDX-License-Identifier: GPL-3.0-or-later
// Part of DDT, the Davicloud Deployment Toolkit. Additional terms under GPL section 7 apply, see NOTICE.

using System.Net;
using System.Text;

namespace DDT.Server.Tests.Updates;

// Answers in place of GitHub's API, so no request leaves the test. Each request takes the next scripted answer.
public sealed class GitHubHandler : HttpMessageHandler, IHttpClientFactory
{
    private readonly Queue<Func<HttpResponseMessage>> _answers = new();

    public List<HttpRequestMessage> Requests { get; } = [];

    public GitHubHandler Then(HttpStatusCode status, string body = "", string? etag = null) =>
        Then(() =>
        {
            HttpResponseMessage response = new(status) { Content = new StringContent(body, Encoding.UTF8, "application/json") };

            if (etag is not null)
            {
                response.Headers.TryAddWithoutValidation("ETag", etag);
            }

            return response;
        });

    public GitHubHandler Then(Func<HttpResponseMessage> answer)
    {
        _answers.Enqueue(answer);

        return this;
    }

    public HttpClient CreateClient(string name) => new(this, disposeHandler: false);

    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        Requests.Add(request);

        return _answers.TryDequeue(out Func<HttpResponseMessage>? answer)
            ? Task.FromResult(answer())
            : throw new InvalidOperationException($"No scripted answer for {request.Method} {request.RequestUri}.");
    }
}
