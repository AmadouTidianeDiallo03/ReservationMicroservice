using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using UserService.Models;

namespace UserService.Services;

public class JwtService : IJwtService
{
    private readonly IConfiguration _config;

    public JwtService(IConfiguration config)
    {
        _config = config;
    }

    public string GenerateToken(User utilisateur)
    {
        var revendications = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, utilisateur.Id),
            new Claim(ClaimTypes.Email, utilisateur.Email!),
            new Claim(ClaimTypes.Name, utilisateur.FullName ?? utilisateur.Email!),
            new Claim(ClaimTypes.Role, utilisateur.Role.ToString()),
            new Claim("app:role", utilisateur.Role.ToString())
        };

        var cleSecrete = _config["Jwt:Key"] 
            ?? throw new InvalidOperationException("Configuration Jwt:Key manquante");

        var cleSymetrique = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(cleSecrete));
        var credentials = new SigningCredentials(cleSymetrique, SecurityAlgorithms.HmacSha256);

        var dureeValidite = double.Parse(_config["Jwt:ExpirationHours"] ?? "24");
        var expiration = DateTime.UtcNow.AddHours(dureeValidite);

        var token = new JwtSecurityToken(
            issuer: _config["Jwt:Issuer"],
            audience: _config["Jwt:Audience"],
            claims: revendications,
            expires: expiration,
            signingCredentials: credentials
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
