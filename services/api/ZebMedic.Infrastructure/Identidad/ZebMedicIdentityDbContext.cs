using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace ZebMedic.Infrastructure.Identidad;

/// <summary>
/// Contexto de las tablas de Identity (usuarios, hashes de contraseña, bloqueos). Es aparte de
/// <see cref="Persistence.ZebMedicDbContext"/> a propósito: registrar una cuenta ocurre sin sesión,
/// y el filtro por UserId de ese contexto haría fallar la escritura.
/// </summary>
public sealed class ZebMedicIdentityDbContext : IdentityDbContext<UsuarioZebMedic>
{
    public ZebMedicIdentityDbContext(DbContextOptions<ZebMedicIdentityDbContext> options)
        : base(options)
    {
    }
}
