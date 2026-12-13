using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;

namespace ZebMedic.Tests.Cuentas;

/// <summary>Historia 1.6: registro con email y contraseña.</summary>
public class RegistroDeCuentaTests : IDisposable
{
    private const string Email = "ana@ejemplo.test";
    private const string Contrasena = "clave-de-prueba-1";

    private readonly ApiDePruebasDeCuentas _api = new();
    private readonly HttpClient _cliente;

    public RegistroDeCuentaTests()
    {
        _cliente = _api.CreateClient();
    }

    public void Dispose()
    {
        _cliente.Dispose();
        _api.Dispose();
    }

    [Fact]
    public async Task RegistroConEmailYContrasenaValidos_CreaLaCuentaYDevuelveSesionIniciada()
    {
        var respuesta = await _api.RegistrarAsync(_cliente, Email, Contrasena);

        Assert.Equal(HttpStatusCode.Created, respuesta.StatusCode);

        var cuerpo = await respuesta.Content.ReadFromJsonAsync<JsonElement>();
        Assert.False(string.IsNullOrWhiteSpace(cuerpo.GetProperty("accessToken").GetString()));
        Assert.Equal("Bearer", cuerpo.GetProperty("tokenType").GetString());
        Assert.True(cuerpo.GetProperty("expiresIn").GetInt32() > 0);

        using var contexto = _api.CrearContextoDeInspeccion();
        var usuario = await contexto.Users.SingleAsync(u => u.Email == Email);
        Assert.Equal(usuario.Id, cuerpo.GetProperty("userId").GetString());
    }

    [Fact]
    public async Task ContrasenaDeMenosDeDiezCaracteres_RechazaYNoCreaLaCuenta()
    {
        var respuesta = await _api.RegistrarAsync(_cliente, Email, "nueve-car");

        Assert.Equal(HttpStatusCode.BadRequest, respuesta.StatusCode);
        var detalle = await DetalleAsync(respuesta);
        Assert.Contains("al menos 10 caracteres", detalle);

        using var contexto = _api.CrearContextoDeInspeccion();
        Assert.False(await contexto.Users.AnyAsync());
    }

    [Fact]
    public async Task ContrasenaDeExactamenteDiezCaracteres_SeAcepta()
    {
        var respuesta = await _api.RegistrarAsync(_cliente, Email, "diez-carac");

        Assert.Equal(HttpStatusCode.Created, respuesta.StatusCode);
    }

    [Fact]
    public async Task EmailYaRegistrado_InvitaAIniciarSesionSinRevelarDatos()
    {
        await _api.RegistrarAsync(_cliente, Email, Contrasena);

        var respuesta = await _api.RegistrarAsync(_cliente, Email, "otra-clave-distinta");

        Assert.Equal(HttpStatusCode.Conflict, respuesta.StatusCode);
        var detalle = await DetalleAsync(respuesta);
        Assert.Contains("Inicia sesión", detalle);

        using var contexto = _api.CrearContextoDeInspeccion();
        var usuario = await contexto.Users.SingleAsync();
        Assert.DoesNotContain(usuario.Id, detalle);
        Assert.DoesNotContain(Email, detalle);
    }

    [Fact]
    public async Task EmailMalFormado_SeRechaza()
    {
        var respuesta = await _api.RegistrarAsync(_cliente, "no-es-un-email", Contrasena);

        Assert.Equal(HttpStatusCode.BadRequest, respuesta.StatusCode);
    }

    internal static async Task<string> DetalleAsync(HttpResponseMessage respuesta)
    {
        var cuerpo = await respuesta.Content.ReadFromJsonAsync<JsonElement>();
        return cuerpo.GetProperty("detail").GetString() ?? string.Empty;
    }
}
