using ZebMedic.Application.Cuentas;

namespace ZebMedic.Application.Ports;

/// <summary>
/// Puerto hacia el almacén de cuentas con contraseña. Lo implementa la infraestructura con
/// ASP.NET Core Identity (AD-8). La contraseña entra en claro solo a este puerto y nunca sale de él.
/// </summary>
public interface IGestorDeCuentas
{
    Task<ResultadoCreacionCuenta> CrearCuentaAsync(string email, string contrasena, CancellationToken cancelacion);

    Task<ResultadoVerificacionCredenciales> VerificarCredencialesAsync(
        string email,
        string contrasena,
        CancellationToken cancelacion);
}
