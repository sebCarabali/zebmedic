namespace ZebMedic.Application.Ports;

/// <summary>Usuario de la petición actual, tomado del claim <c>sub</c> del JWT verificado.</summary>
public interface ICurrentUser
{
    /// <summary>Identificador del usuario. Puede ser nulo o vacío si la sesión no lo aporta.</summary>
    string? UserId { get; }
}
