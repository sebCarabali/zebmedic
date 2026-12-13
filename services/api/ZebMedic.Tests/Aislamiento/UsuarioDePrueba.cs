using ZebMedic.Application.Ports;

namespace ZebMedic.Tests.Aislamiento;

internal sealed class UsuarioDePrueba : ICurrentUser
{
    public UsuarioDePrueba(string? userId)
    {
        UserId = userId;
    }

    public string? UserId { get; }
}
