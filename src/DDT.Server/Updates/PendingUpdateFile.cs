// Copyright (C) 2026 Davicloud
// SPDX-License-Identifier: GPL-3.0-or-later
// Part of DDT, the Davicloud Deployment Toolkit. Additional terms under GPL section 7 apply, see NOTICE.

using System.Text.Json;
using Microsoft.Extensions.Logging;

namespace DDT.Server.Updates;

// <store>/updates/pending.json, written before an update starts and deleted once it is seen through.
public static partial class PendingUpdateFile
{
    public static string PathIn(string storePath) => Path.Combine(storePath, "updates", "pending.json");

    // A file that can't be read is no marker: the server starts as if there were none.
    public static async Task<PendingUpdate?> ReadAsync(string storePath, ILogger logger, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(logger);
        string file = PathIn(storePath);

        if (!File.Exists(file))
        {
            return null;
        }

        try
        {
            FileStream stream = File.OpenRead(file);

            await using (stream.ConfigureAwait(false))
            {
                PendingUpdate? update = await JsonSerializer.DeserializeAsync(stream, UpdatesJsonContext.Default.PendingUpdate, cancellationToken).ConfigureAwait(false);

                if (update is { From: not null, To: not null, By: not null })
                {
                    return update;
                }

                LogUnreadable(logger, file, "it misses a member");

                return null;
            }
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or JsonException)
        {
            LogUnreadable(logger, file, exception.Message);

            return null;
        }
    }

    public static async Task WriteAsync(string storePath, PendingUpdate update, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(update);
        string file = PathIn(storePath);
        Directory.CreateDirectory(Path.GetDirectoryName(file) ?? storePath);

        FileStream stream = File.Create(file);

        await using (stream.ConfigureAwait(false))
        {
            await JsonSerializer.SerializeAsync(stream, update, UpdatesJsonContext.Default.PendingUpdate, cancellationToken).ConfigureAwait(false);
        }
    }

    public static void Delete(string storePath) => File.Delete(PathIn(storePath));

    [LoggerMessage(EventId = 106, Level = LogLevel.Warning, Message = "{File} can't be read, so no update is taken as pending: {Reason}")]
    private static partial void LogUnreadable(ILogger logger, string file, string reason);
}
