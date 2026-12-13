namespace ZebMedic.Domain.Cuentas;

/// <summary>
/// Regla de negocio de la contraseña de respaldo (historia 1.6). Es la única definición del
/// mínimo: la capa de infraestructura la copia en la configuración de Identity, no la redefine.
/// </summary>
public static class ReglasDeContrasena
{
    /// <summary>Mínimo de caracteres. Valor [ASSUMPTION] pendiente de confirmar.</summary>
    public const int LongitudMinima = 10;

    public static bool CumpleLongitudMinima(string? contrasena) =>
        !string.IsNullOrEmpty(contrasena) && contrasena.Length >= LongitudMinima;
}
