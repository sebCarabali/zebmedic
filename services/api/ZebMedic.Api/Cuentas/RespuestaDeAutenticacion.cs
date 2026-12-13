namespace ZebMedic.Api.Cuentas;

/// <summary>Respuesta de registro e inicio de sesión. La consume solo el BFF; el navegador nunca la ve.</summary>
public sealed record RespuestaDeAutenticacion(string AccessToken, string TokenType, int ExpiresIn, string UserId);
