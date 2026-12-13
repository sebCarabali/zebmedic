using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using ZebMedic.Application.Ports;
using ZebMedic.Infrastructure.Identidad;

namespace ZebMedic.Infrastructure;

public static class ZebMedicInfrastructureExtensions
{
    /// <summary>
    /// Registra la identidad con contraseña (ASP.NET Core Identity) y el emisor de JWT. El proveedor
    /// de base de datos lo elige quien compone la aplicación (PostgreSQL en la API, SQLite en pruebas).
    /// </summary>
    public static IServiceCollection AddZebMedicIdentidad(
        this IServiceCollection services,
        Action<DbContextOptionsBuilder> configurarBaseDeDatos)
    {
        services.AddDbContext<Identidad.ZebMedicIdentityDbContext>(configurarBaseDeDatos);

        services.AddIdentityCore<Identidad.UsuarioZebMedic>(ConfiguracionDeIdentidad.Aplicar)
            .AddEntityFrameworkStores<Identidad.ZebMedicIdentityDbContext>();

        services.AddScoped<IGestorDeCuentas, GestorDeCuentasIdentity>();
        services.AddSingleton<IEmisorDeTokens, EmisorDeTokensJwt>();

        return services;
    }
}
