using ZebMedic.Application.Cuentas;

namespace ZebMedic.Application.Ports;

/// <summary>Puerto que emite el JWT de acceso de vida corta para un usuario ya autenticado.</summary>
public interface IEmisorDeTokens
{
    TokenDeAcceso Emitir(string userId);
}
