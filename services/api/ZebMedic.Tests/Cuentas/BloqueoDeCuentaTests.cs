using System.Net;
using Microsoft.EntityFrameworkCore;

namespace ZebMedic.Tests.Cuentas;

/// <summary>Historia 1.6: cinco intentos fallidos seguidos bloquean la cuenta durante 15 minutos.</summary>
public class BloqueoDeCuentaTests : IDisposable
{
    private const string Email = "marta@ejemplo.test";
    private const string Contrasena = "clave-de-prueba-4";

    private readonly ApiDePruebasDeCuentas _api = new();
    private readonly HttpClient _cliente;

    public BloqueoDeCuentaTests()
    {
        _cliente = _api.CreateClient();
    }

    public void Dispose()
    {
        _cliente.Dispose();
        _api.Dispose();
    }

    [Fact]
    public async Task CuatroFallosSeguidos_NoBloquean()
    {
        await _api.RegistrarAsync(_cliente, Email, Contrasena);

        for (var i = 0; i < 4; i++)
        {
            await _api.IniciarSesionAsync(_cliente, Email, "mal-intento-x");
        }

        var respuesta = await _api.IniciarSesionAsync(_cliente, Email, Contrasena);

        Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
    }

    [Fact]
    public async Task CincoFallosSeguidos_BloqueanIncluso_ConLaContrasenaCorrecta()
    {
        await _api.RegistrarAsync(_cliente, Email, Contrasena);

        for (var i = 0; i < 5; i++)
        {
            await _api.IniciarSesionAsync(_cliente, Email, "mal-intento-x");
        }

        var respuesta = await _api.IniciarSesionAsync(_cliente, Email, Contrasena);

        Assert.Equal((HttpStatusCode)429, respuesta.StatusCode);
        Assert.Equal("900", respuesta.Headers.GetValues("Retry-After").Single());
        Assert.Contains("15 minutos", await RegistroDeCuentaTests.DetalleAsync(respuesta));
    }

    [Fact]
    public async Task Bloqueo_DuraQuinceMinutos()
    {
        await _api.RegistrarAsync(_cliente, Email, Contrasena);
        for (var i = 0; i < 5; i++)
        {
            await _api.IniciarSesionAsync(_cliente, Email, "mal-intento-x");
        }

        using var contexto = _api.CrearContextoDeInspeccion();
        var usuario = await contexto.Users.SingleAsync(u => u.Email == Email);
        var finDelBloqueo = usuario.LockoutEnd!.Value;
        var esperado = DateTimeOffset.UtcNow.AddMinutes(15);

        Assert.True(Math.Abs((finDelBloqueo - esperado).TotalSeconds) < 60,
            $"El bloqueo termina en {finDelBloqueo}, se esperaba unos 15 minutos desde ahora.");
    }

    [Fact]
    public async Task CuentaBloqueada_NoRevelaSiLaContrasenaEraCorrecta()
    {
        await _api.RegistrarAsync(_cliente, Email, Contrasena);
        for (var i = 0; i < 5; i++)
        {
            await _api.IniciarSesionAsync(_cliente, Email, "mal-intento-x");
        }

        var conContrasenaCorrecta = await _api.IniciarSesionAsync(_cliente, Email, Contrasena);
        var conContrasenaMala = await _api.IniciarSesionAsync(_cliente, Email, "mal-intento-x");

        Assert.Equal(HttpStatusCode.TooManyRequests, conContrasenaMala.StatusCode);
        Assert.Equal(conContrasenaCorrecta.StatusCode, conContrasenaMala.StatusCode);
    }
}
