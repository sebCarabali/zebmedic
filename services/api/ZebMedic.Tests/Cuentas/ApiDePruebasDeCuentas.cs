using System.Net.Http.Json;
using System.Security.Cryptography;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using ZebMedic.Infrastructure.Identidad;

namespace ZebMedic.Tests.Cuentas;

/// <summary>
/// API real con SQLite en memoria en lugar de PostgreSQL, y una clave RSA nueva por ejecución.
/// Cada prueba crea su propia instancia, así cada una arranca con la base vacía.
/// </summary>
public sealed class ApiDePruebasDeCuentas : WebApplicationFactory<Program>
{
    private readonly SqliteConnection _conexion = new("DataSource=:memory:");
    private readonly RSA _clave = RSA.Create(2048);

    public ApiDePruebasDeCuentas()
    {
        _conexion.Open();

        using var esquema = CrearContextoDeInspeccion();
        esquema.Database.EnsureCreated();
    }

    public ZebMedicIdentityDbContext CrearContextoDeInspeccion() =>
        new(new DbContextOptionsBuilder<ZebMedicIdentityDbContext>().UseSqlite(_conexion).Options);

    public RSA ClavePublica => _clave;

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseSetting("Jwt:ClavePrivadaPem", _clave.ExportRSAPrivateKeyPem());

        builder.ConfigureServices(services =>
        {
            services.RemoveAll<DbContextOptions<ZebMedicIdentityDbContext>>();
            services.RemoveAll<IDbContextOptionsConfiguration<ZebMedicIdentityDbContext>>();
            services.AddDbContext<ZebMedicIdentityDbContext>(opciones => opciones.UseSqlite(_conexion));
        });
    }

    public Task<HttpResponseMessage> RegistrarAsync(HttpClient cliente, string email, string contrasena) =>
        cliente.PostAsJsonAsync("/auth/register", new { email, contrasena });

    public Task<HttpResponseMessage> IniciarSesionAsync(HttpClient cliente, string email, string contrasena) =>
        cliente.PostAsJsonAsync("/auth/login", new { email, contrasena });

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _conexion.Dispose();
            _clave.Dispose();
        }

        base.Dispose(disposing);
    }
}
