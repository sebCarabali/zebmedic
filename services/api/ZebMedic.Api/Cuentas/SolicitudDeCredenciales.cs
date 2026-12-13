namespace ZebMedic.Api.Cuentas;

/// <summary>Cuerpo de <c>POST /auth/register</c> y <c>POST /auth/login</c>.</summary>
public sealed record SolicitudDeCredenciales(string? Email, string? Contrasena);
