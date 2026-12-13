using System.Data.Common;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace ZebMedic.Tests.Aislamiento;

/// <summary>Cuenta las consultas que llegan a la base, para demostrar que una consulta inválida no la toca.</summary>
internal sealed class ContadorDeConsultas : DbCommandInterceptor
{
    public int Total { get; private set; }

    public override InterceptionResult<DbDataReader> ReaderExecuting(
        DbCommand command,
        CommandEventData eventData,
        InterceptionResult<DbDataReader> result)
    {
        Total++;
        return base.ReaderExecuting(command, eventData, result);
    }

    public override ValueTask<InterceptionResult<DbDataReader>> ReaderExecutingAsync(
        DbCommand command,
        CommandEventData eventData,
        InterceptionResult<DbDataReader> result,
        CancellationToken cancellationToken = default)
    {
        Total++;
        return base.ReaderExecutingAsync(command, eventData, result, cancellationToken);
    }
}
