using Microsoft.AspNetCore.Identity;
using ZebMedic.Application.Cuentas;
using ZebMedic.Application.Ports;

namespace ZebMedic.Infrastructure.Identidad;

/// <summary>
/// Adaptador del puerto <see cref="IGestorDeCuentas"/> con ASP.NET Core Identity (AD-8).
/// El bloqueo tras los intentos fallidos lo aplica Identity con la configuración de
/// <see cref="ConfiguracionDeIdentidad"/>. La contraseña se guarda solo como hash.
/// </summary>
public sealed class GestorDeCuentasIdentity : IGestorDeCuentas
{
    private readonly UserManager<UsuarioZebMedic> _usuarios;

    public GestorDeCuentasIdentity(UserManager<UsuarioZebMedic> usuarios)
    {
        _usuarios = usuarios;
    }

    public async Task<ResultadoCreacionCuenta> CrearCuentaAsync(
        string email,
        string contrasena,
        CancellationToken cancelacion)
    {
        var usuario = new UsuarioZebMedic { UserName = email, Email = email };
        var resultado = await _usuarios.CreateAsync(usuario, contrasena);

        if (resultado.Succeeded)
        {
            return new ResultadoCreacionCuenta(EstadoCreacionCuenta.Creada, usuario.Id);
        }

        if (resultado.Errors.Any(e => e.Code is "DuplicateEmail" or "DuplicateUserName"))
        {
            return new ResultadoCreacionCuenta(EstadoCreacionCuenta.EmailYaRegistrado, null);
        }

        if (resultado.Errors.Any(e => e.Code.StartsWith("Password", StringComparison.Ordinal)))
        {
            return new ResultadoCreacionCuenta(EstadoCreacionCuenta.ContrasenaNoCumple, null);
        }

        throw new InvalidOperationException(
            "Identity rechazó la cuenta por un motivo no previsto: "
            + string.Join(", ", resultado.Errors.Select(e => e.Code)));
    }

    public async Task<ResultadoVerificacionCredenciales> VerificarCredencialesAsync(
        string email,
        string contrasena,
        CancellationToken cancelacion)
    {
        var usuario = await _usuarios.FindByEmailAsync(email);

        if (usuario is null)
        {
            // Hash inútil solo para que una cuenta inexistente tarde lo mismo que una real.
            _usuarios.PasswordHasher.HashPassword(new UsuarioZebMedic(), contrasena);
            return new ResultadoVerificacionCredenciales(EstadoVerificacionCredenciales.Incorrectas, null);
        }

        if (await _usuarios.IsLockedOutAsync(usuario))
        {
            return new ResultadoVerificacionCredenciales(EstadoVerificacionCredenciales.Bloqueada, null);
        }

        if (!await _usuarios.CheckPasswordAsync(usuario, contrasena))
        {
            await _usuarios.AccessFailedAsync(usuario);

            var estado = await _usuarios.IsLockedOutAsync(usuario)
                ? EstadoVerificacionCredenciales.Bloqueada
                : EstadoVerificacionCredenciales.Incorrectas;

            return new ResultadoVerificacionCredenciales(estado, null);
        }

        await _usuarios.ResetAccessFailedCountAsync(usuario);

        return new ResultadoVerificacionCredenciales(EstadoVerificacionCredenciales.Correcta, usuario.Id);
    }
}
