using System.Data.Common;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace backend.Data;

public class Utf8ConnectionInterceptor : DbConnectionInterceptor
{
    public override void ConnectionOpened(DbConnection connection, ConnectionEndEventData eventData)
    {
        using var command = connection.CreateCommand();
        command.CommandText = "SET client_encoding TO 'UTF8'";
        command.ExecuteNonQuery();
    }

    public override async Task ConnectionOpenedAsync(
        DbConnection connection,
        ConnectionEndEventData eventData,
        CancellationToken cancellationToken = default)
    {
        await using var command = connection.CreateCommand();
        command.CommandText = "SET client_encoding TO 'UTF8'";
        await command.ExecuteNonQueryAsync(cancellationToken);
    }
}
