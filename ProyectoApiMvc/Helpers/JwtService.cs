using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text.Json;
using Microsoft.IdentityModel.Tokens;

namespace ProyectoApiMvc.Helpers;

public sealed class JwtService
{
    private readonly SymmetricSecurityKey _key;
    private readonly string _issuer, _audience;
    private readonly JwtSecurityTokenHandler _handler = new() { MapInboundClaims = false };
    public JwtService(string keyBase64, string issuer, string audience)
    {
        byte[] key = Convert.FromBase64String(keyBase64);
        if (key.Length < 32) throw new ArgumentException("HS256 requiere al menos 32 bytes.");
        ArgumentException.ThrowIfNullOrWhiteSpace(issuer);
        ArgumentException.ThrowIfNullOrWhiteSpace(audience);
        _key = new SymmetricSecurityKey(key);
        _issuer = issuer;
        _audience = audience;
    }

    public string Create<T>(T data, TimeSpan lifetime) where T : class
    {
        ArgumentNullException.ThrowIfNull(data);
        if (lifetime <= TimeSpan.Zero || lifetime > TimeSpan.FromHours(1))
            throw new ArgumentOutOfRangeException(nameof(lifetime));
        DateTime now = DateTime.UtcNow;
        Claim[] claims = [
            new("data", JsonSerializer.Serialize(data)),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new(JwtRegisteredClaimNames.Iat, EpochTime.GetIntDate(now).ToString(), ClaimValueTypes.Integer64)
        ];
        var token = new JwtSecurityToken(_issuer, _audience, claims,
            notBefore: now, expires: now.Add(lifetime),
            signingCredentials: new SigningCredentials(_key, SecurityAlgorithms.HmacSha256));
        return _handler.WriteToken(token);
    }

    public T Decode<T>(string token) where T : class
    {
        try{
            ClaimsPrincipal principal = _handler.ValidateToken(token, new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true, IssuerSigningKey = _key,
                RequireSignedTokens = true, ValidAlgorithms = [SecurityAlgorithms.HmacSha256],
                ValidateIssuer = true, ValidIssuer = _issuer,
                ValidateAudience = true, ValidAudience = _audience, RequireAudience = true,
                ValidateLifetime = true, RequireExpirationTime = true,
                ClockSkew = TimeSpan.Zero
            }, out _);
            string json = principal.FindFirst("data")?.Value
                ?? throw new SecurityTokenException("Falta el claim data.");
            return JsonSerializer.Deserialize<T>(json)
                ?? throw new SecurityTokenException("Datos inválidos.");
        } catch (SecurityTokenException) {
            return null;
        } catch (Exception ex) {
            throw new SecurityTokenException("Token inválido.", ex);
        }
    }
}
