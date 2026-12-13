using ZebMedic.Application.Ports;
using ZebMedic.Domain.Cuentas;

namespace ZebMedic.Application.Cuentas;

/// <summary>
/// Historia 1.6: inicia sesión con email y contraseña. Un email mal formado recibe la misma
/// respuesta que unas credenciales incorrectas, para no revelar qué formato o cuenta existe.
/// </summary>
public sealed class IniciarSesionCasoDeUso
{
    private readonly IGestorDeCuentas _cuentas;
    private readonly IEmisorDeTokens _tokens;

    public IniciarSesionCasoDeUso(IGestorDeCuentas cuentas, IEmisorDeTokens tokens)
    {
        _cuentas = cuentas;
        _tokens = tokens;
    }

    public async Task<ResultadoAutenticacion> EjecutarAsync(
        string email,
        string contrasena,
        CancellationToken cancelacion = default)
    {
        var emailLimpio = email?.Trim() ?? string.Empty;

        if (!ReglasDeEmail.EsValido(emailLimpio) || string.IsNullOrEmpty(contrasena))
        {
            return new ResultadoAutenticacion(EstadoAutenticacion.CredencialesIncorrectas, null);
        }

        var verificacion = await _cuentas.VerificarCredencialesAsync(emailLimpio, contrasena, cancelacion);

        return verificacion.Estado switch
        {
            EstadoVerificacionCredenciales.Correcta => new ResultadoAutenticacion(
                EstadoAutenticacion.Autenticada,
                _tokens.Emitir(verificacion.UserId!)),
            EstadoVerificacionCredenciales.Bloqueada => new ResultadoAutenticacion(
                EstadoAutenticacion.CuentaBloqueada,
                null),
            _ => new ResultadoAutenticacion(EstadoAutenticacion.CredencialesIncorrectas, null),
        };
    }
}
