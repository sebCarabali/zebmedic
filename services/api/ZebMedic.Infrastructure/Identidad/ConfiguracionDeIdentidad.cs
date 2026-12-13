using Microsoft.AspNetCore.Identity;
using ZebMedic.Domain.Cuentas;

namespace ZebMedic.Infrastructure.Identidad;

/// <summary>
/// Opciones de Identity para la historia 1.6: contraseña de al menos
/// <see cref="ReglasDeContrasena.LongitudMinima"/> caracteres y bloqueo de 15 minutos tras cinco
/// intentos fallidos seguidos [ASSUMPTION].
/// </summary>
public static class ConfiguracionDeIdentidad
{
    public const int IntentosFallidosParaBloquear = 5;
    public static readonly TimeSpan DuracionDelBloqueo = TimeSpan.FromMinutes(15);

    public static void Aplicar(IdentityOptions opciones)
    {
        opciones.User.RequireUniqueEmail = true;

        opciones.Password.RequiredLength = ReglasDeContrasena.LongitudMinima;
        opciones.Password.RequireDigit = false;
        opciones.Password.RequireLowercase = false;
        opciones.Password.RequireUppercase = false;
        opciones.Password.RequireNonAlphanumeric = false;
        opciones.Password.RequiredUniqueChars = 1;

        opciones.Lockout.AllowedForNewUsers = true;
        opciones.Lockout.MaxFailedAccessAttempts = IntentosFallidosParaBloquear;
        opciones.Lockout.DefaultLockoutTimeSpan = DuracionDelBloqueo;
    }
}
