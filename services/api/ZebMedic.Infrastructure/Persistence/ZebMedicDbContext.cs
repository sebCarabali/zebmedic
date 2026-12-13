using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using ZebMedic.Application.Excepciones;
using ZebMedic.Application.Ports;
using ZebMedic.Domain.Common;

namespace ZebMedic.Infrastructure.Persistence;

/// <summary>
/// Contexto de EF Core. Aplica a todo <see cref="UserOwnedEntity"/> un filtro global por el
/// UserId de la sesión (AD-9). Si la sesión no tiene UserId válido, la consulta falla antes de
/// enviarse a la base de datos.
/// </summary>
public class ZebMedicDbContext : DbContext
{
    private readonly ICurrentUser _currentUser;

    public ZebMedicDbContext(DbContextOptions<ZebMedicDbContext> options, ICurrentUser currentUser)
        : base(options)
    {
        _currentUser = currentUser;
    }

    /// <summary>
    /// Devuelve el UserId de la sesión o lanza <see cref="UsuarioNoValidoException"/>.
    /// EF lo evalúa en cada consulta, durante la ejecución y antes de enviar el comando.
    /// </summary>
    public string UserIdValidado()
    {
        var userId = _currentUser.UserId;

        if (string.IsNullOrWhiteSpace(userId))
        {
            throw new UsuarioNoValidoException();
        }

        return userId;
    }

    public override int SaveChanges()
    {
        ValidarEscritura();
        return base.SaveChanges();
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        ValidarEscritura();
        return base.SaveChangesAsync(cancellationToken);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        AplicarFiltroDeUsuario(modelBuilder);
    }

    private void AplicarFiltroDeUsuario(ModelBuilder modelBuilder)
    {
        var metodoUserId = typeof(ZebMedicDbContext).GetMethod(nameof(UserIdValidado))!;

        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            if (!typeof(UserOwnedEntity).IsAssignableFrom(entityType.ClrType))
            {
                continue;
            }

            var entidad = Expression.Parameter(entityType.ClrType, "e");
            var userIdDeLaEntidad = Expression.Property(entidad, nameof(UserOwnedEntity.UserId));
            var userIdDeLaSesion = Expression.Call(Expression.Constant(this), metodoUserId);
            var filtro = Expression.Lambda(Expression.Equal(userIdDeLaEntidad, userIdDeLaSesion), entidad);

            entityType.SetQueryFilter(filtro);
        }
    }

    private void ValidarEscritura()
    {
        var userId = UserIdValidado();

        foreach (var entry in ChangeTracker.Entries<UserOwnedEntity>())
        {
            if (entry.State is EntityState.Added or EntityState.Modified && entry.Entity.UserId != userId)
            {
                throw new UsuarioNoValidoException();
            }
        }
    }
}
