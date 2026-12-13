using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace ZebMedic.Tests.Cuentas;

/// <summary>Historia 1.6: inicio de sesión con credenciales correctas e incorrectas.</summary>
public class InicioDeSesionTests : IDisposable
{
    private const string Email = "luis@ejemplo.test";
    private const string Contrasena = "clave-de-prueba-2";

    private readonly ApiDePruebasDeCuentas _api = new();
    private readonly HttpClient _cliente;

    public InicioDeSesionTests()
    {
        _cliente = _api.CreateClient();
    }

    public void Dispose()
    {
        _cliente.Dispose();
        _api.Dispose();
    }

    [Fact]
    public async Task CredencialesCorrectas_DevuelveUnJwtFirmadoConElUsuarioComoSub()
    {
        await _api.RegistrarAsync(_cliente, Email, Contrasena);

        var respuesta = await _api.IniciarSesionAsync(_cliente, Email, Contrasena);

        Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
        var cuerpo = await respuesta.Content.ReadFromJsonAsync<JsonElement>();
        var token = cuerpo.GetProperty("accessToken").GetString()!;
        var userId = cuerpo.GetProperty("userId").GetString();

        var validacion = await new JsonWebTokenHandler().ValidateTokenAsync(token, new TokenValidationParameters
        {
            ValidIssuer = "zebmedic-api",
            ValidAudience = "zebmedic",
            IssuerSigningKey = new RsaSecurityKey(_api.ClavePublica),
            ValidateLifetime = true,
        });

        Assert.True(validacion.IsValid);
        Assert.Equal(userId, validacion.Claims["sub"]?.ToString());
    }

    [Fact]
    public async Task ContrasenaIncorrecta_DevuelveMensajeGenerico()
    {
        await _api.RegistrarAsync(_cliente, Email, Contrasena);

        var respuesta = await _api.IniciarSesionAsync(_cliente, Email, "clave-equivocada-3");

        Assert.Equal(HttpStatusCode.Unauthorized, respuesta.StatusCode);
        var detalle = await RegistroDeCuentaTests.DetalleAsync(respuesta);
        Assert.Equal("El email o la contraseña no son correctos.", detalle);
    }

    [Fact]
    public async Task EmailInexistente_DaLaMismaRespuestaQueUnaContrasenaIncorrecta()
    {
        await _api.RegistrarAsync(_cliente, Email, Contrasena);

        var conContrasenaMala = await _api.IniciarSesionAsync(_cliente, Email, "clave-equivocada-3");
        var conEmailInexistente = await _api.IniciarSesionAsync(_cliente, "nadie@ejemplo.test", Contrasena);

        Assert.Equal(conContrasenaMala.StatusCode, conEmailInexistente.StatusCode);
        Assert.Equal(
            await RegistroDeCuentaTests.DetalleAsync(conContrasenaMala),
            await RegistroDeCuentaTests.DetalleAsync(conEmailInexistente));
    }

    [Fact]
    public async Task EmailMalFormadoOContrasenaVacia_DaRespuestaGenerica()
    {
        var respuesta = await _api.IniciarSesionAsync(_cliente, "no-es-email", "");

        Assert.Equal(HttpStatusCode.Unauthorized, respuesta.StatusCode);
    }
}
