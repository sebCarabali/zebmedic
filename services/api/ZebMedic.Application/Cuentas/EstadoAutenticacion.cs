namespace ZebMedic.Application.Cuentas;

/// <summary>Resultado de un registro o un inicio de sesión con email y contraseña.</summary>
public enum EstadoAutenticacion
{
    Autenticada,
    EmailNoValido,
    ContrasenaNoValida,
    EmailYaRegistrado,
    CredencialesIncorrectas,
    CuentaBloqueada,
}
