using ZebMedic.Application.Ports;
using ZebMedic.Domain.Cuentas;

namespace ZebMedic.Application.Cuentas;

/// <summary>Historia 1.6: crea una cuenta con email y contraseña y deja la sesión iniciada.</summary>
public sealed class RegistrarCuentaCasoDeUso
{
    private readonly IGestorDeCuentas _cuentas;
    private readonly IEmisorDeTokens _tokens;

    public RegistrarCuentaCasoDeUso(IGestorDeCuentas cuentas, IEmisorDeTokens tokens)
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

        if (!ReglasDeEmail.EsValido(emailLimpio))
        {
            return new ResultadoAutenticacion(EstadoAutenticacion.EmailNoValido, null);
        }

        if (!ReglasDeContrasena.CumpleLongitudMinima(contrasena))
        {
            return new ResultadoAutenticacion(EstadoAutenticacion.ContrasenaNoValida, null);
        }

        var creacion = await _cuentas.CrearCuentaAsync(emailLimpio, contrasena, cancelacion);

        return creacion.Estado switch
        {
            EstadoCreacionCuenta.Creada => new ResultadoAutenticacion(
                EstadoAutenticacion.Autenticada,
                _tokens.Emitir(creacion.UserId!)),
            EstadoCreacionCuenta.EmailYaRegistrado => new ResultadoAutenticacion(
                EstadoAutenticacion.EmailYaRegistrado,
                null),
            _ => new ResultadoAutenticacion(EstadoAutenticacion.ContrasenaNoValida, null),
        };
    }
}
