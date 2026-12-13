namespace ZebMedic.Infrastructure.Identidad;

/// <summary>Sección <c>Jwt</c> de la configuración. La clave privada llega por variable de entorno o secreto.</summary>
public sealed class OpcionesJwt
{
    public const string Seccion = "Jwt";

    public string Emisor { get; set; } = "zebmedic-api";

    public string Audiencia { get; set; } = "zebmedic";

    /// <summary>Clave RSA privada en formato PEM. Nunca se versiona.</summary>
    public string ClavePrivadaPem { get; set; } = string.Empty;

    /// <summary>Vida del token de acceso, de vida corta (AD-8).</summary>
    public int MinutosDeVida { get; set; } = 15;
}
