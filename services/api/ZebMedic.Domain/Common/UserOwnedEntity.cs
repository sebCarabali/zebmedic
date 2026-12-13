namespace ZebMedic.Domain.Common;

/// <summary>Base de todo agregado que pertenece a un usuario (AD-9).</summary>
public abstract class UserOwnedEntity
{
    protected UserOwnedEntity()
    {
    }

    protected UserOwnedEntity(Guid id, string userId)
    {
        Id = id;
        UserId = userId;
    }

    public Guid Id { get; protected set; }

    public string UserId { get; protected set; } = string.Empty;
}
