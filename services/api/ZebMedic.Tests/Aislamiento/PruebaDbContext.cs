using Microsoft.EntityFrameworkCore;
using ZebMedic.Application.Ports;
using ZebMedic.Infrastructure.Persistence;

namespace ZebMedic.Tests.Aislamiento;

internal sealed class PruebaDbContext : ZebMedicDbContext
{
    public PruebaDbContext(DbContextOptions<ZebMedicDbContext> options, ICurrentUser currentUser)
        : base(options, currentUser)
    {
    }

    public DbSet<RegistroDePrueba> Registros => Set<RegistroDePrueba>();
}
