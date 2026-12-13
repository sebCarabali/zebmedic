using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ZebMedic.Infrastructure.Identidad;

namespace ZebMedic.Tests.Cuentas;

/// <summary>Historia 1.6: la contraseña aparece en la base solo como hash de ASP.NET Core Identity (AD-8).</summary>
public class ContrasenaGuardadaTests : IDisposable
{
    private const string Email = "sofia@ejemplo.test";
    private const string Contrasena = "clave-secreta-5";

    private readonly ApiDePruebasDeCuentas _api = new();

    public void Dispose()
    {
        _api.Dispose();
    }

    [Fact]
    public async Task LaBaseNoContieneLaContrasenaEnClaro()
    {
        using var cliente = _api.CreateClient();
        await _api.RegistrarAsync(cliente, Email, Contrasena);

        using var contexto = _api.CrearContextoDeInspeccion();
        var usuario = await contexto.Users.SingleAsync(u => u.Email == Email);

        Assert.NotNull(usuario.PasswordHash);
        Assert.DoesNotContain(Contrasena, usuario.PasswordHash);
        Assert.StartsWith("AQAAAA", usuario.PasswordHash);
    }

    [Fact]
    public async Task ElHashEsVerificableConElHasherDeIdentity()
    {
        using var cliente = _api.CreateClient();
        await _api.RegistrarAsync(cliente, Email, Contrasena);

        using var contexto = _api.CrearContextoDeInspeccion();
        var usuario = await contexto.Users.SingleAsync(u => u.Email == Email);
        var hasher = new PasswordHasher<UsuarioZebMedic>();

        Assert.Equal(PasswordVerificationResult.Success,
            hasher.VerifyHashedPassword(usuario, usuario.PasswordHash!, Contrasena));
    }

    [Fact]
    public async Task NingunaOtraTablaGuardaLaContrasena()
    {
        using var cliente = _api.CreateClient();
        await _api.RegistrarAsync(cliente, Email, Contrasena);

        using var contexto = _api.CrearContextoDeInspeccion();
        var usuario = await contexto.Users.SingleAsync(u => u.Email == Email);

        Assert.DoesNotContain(Contrasena, usuario.SecurityStamp ?? string.Empty);
        Assert.DoesNotContain(Contrasena, usuario.ConcurrencyStamp ?? string.Empty);
        Assert.DoesNotContain(Contrasena, usuario.UserName ?? string.Empty);
    }
}
