namespace ZebMedic.Application.Cuentas;

public sealed record ResultadoVerificacionCredenciales(EstadoVerificacionCredenciales Estado, string? UserId);
