using System.Security.Claims;
using System.Security.Cryptography;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using ZebMedic.Application.Cuentas;
using ZebMedic.Application.Ports;

namespace ZebMedic.Infrastructure.Identidad;

/// <summary>Adaptador de <see cref="IEmisorDeTokens"/>: JWT firmado con RS256 y claim <c>sub</c>.</summary>
public sealed class EmisorDeTokensJwt : IEmisorDeTokens
{
    private readonly IOptions<OpcionesJwt> _opciones;
    private readonly Lazy<SigningCredentials> _credenciales;

    public EmisorDeTokensJwt(IOptions<OpcionesJwt> opciones)
    {
        _opciones = opciones;
        _credenciales = new Lazy<SigningCredentials>(CrearCredenciales);
    }

    public TokenDeAcceso Emitir(string userId)
    {
        var opciones = _opciones.Value;
        var ahora = DateTime.UtcNow;

        var descriptor = new SecurityTokenDescriptor
        {
            Issuer = opciones.Emisor,
            Audience = opciones.Audiencia,
            Subject = new ClaimsIdentity([new Claim(JwtRegisteredClaimNames.Sub, userId)]),
            IssuedAt = ahora,
            NotBefore = ahora,
            Expires = ahora.AddMinutes(opciones.MinutosDeVida),
            SigningCredentials = _credenciales.Value,
        };

        var token = new JsonWebTokenHandler().CreateToken(descriptor);

        return new TokenDeAcceso(token, userId, opciones.MinutosDeVida * 60);
    }

    private SigningCredentials CrearCredenciales()
    {
        var pem = _opciones.Value.ClavePrivadaPem;

        if (string.IsNullOrWhiteSpace(pem))
        {
            throw new InvalidOperationException("Falta la clave de firma JWT: configura Jwt:ClavePrivadaPem.");
        }

        var rsa = RSA.Create();
        rsa.ImportFromPem(pem);

        return new SigningCredentials(new RsaSecurityKey(rsa), SecurityAlgorithms.RsaSha256);
    }
}
