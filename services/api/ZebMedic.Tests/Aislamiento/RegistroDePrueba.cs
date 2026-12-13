using ZebMedic.Domain.Common;

namespace ZebMedic.Tests.Aislamiento;

/// <summary>Entidad de prueba para verificar el aislamiento por UserId. No es un agregado de salud.</summary>
public sealed class RegistroDePrueba : UserOwnedEntity
{
    private RegistroDePrueba()
    {
    }

    public RegistroDePrueba(Guid id, string userId, string texto)
        : base(id, userId)
    {
        Texto = texto;
    }

    public string Texto { get; set; } = string.Empty;
}
