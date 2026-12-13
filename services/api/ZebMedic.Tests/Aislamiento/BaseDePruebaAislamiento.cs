using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using ZebMedic.Infrastructure.Persistence;

namespace ZebMedic.Tests.Aislamiento;

/// <summary>SQLite en memoria compartida por los contextos de las distintas cuentas de una prueba.</summary>
internal sealed class BaseDePruebaAislamiento : IAsyncDisposable
{
    private readonly SqliteConnection _conexion;
    private readonly DbContextOptions<ZebMedicDbContext> _opciones;

    public BaseDePruebaAislamiento()
    {
        _conexion = new SqliteConnection("DataSource=:memory:");
        _conexion.Open();

        Contador = new ContadorDeConsultas();
        _opciones = new DbContextOptionsBuilder<ZebMedicDbContext>()
            .UseSqlite(_conexion)
            .AddInterceptors(Contador)
            .Options;

        using var esquema = Crear(new UsuarioDePrueba("esquema"));
        esquema.Database.EnsureCreated();
    }

    public ContadorDeConsultas Contador { get; }

    public PruebaDbContext Crear(UsuarioDePrueba usuario) => new(_opciones, usuario);

    public async ValueTask DisposeAsync()
    {
        await _conexion.DisposeAsync();
    }
}
