using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Sortie.Application.Dtos;
using System;
using System.Security.Claims;
using System.Text;
using System.IdentityModel.Tokens.Jwt;

namespace Sortie.Application.Services
{
    public class TokenService
    {
        private readonly IConfiguration _config;

        public TokenService(IConfiguration config)
        {
            _config = config;
        }

        public string GenerateJwtToken(CreationUtilisateurGoogleDto utilisateur)
{
    var claims = new[]
    {
        // Claims standards
        new Claim(JwtRegisteredClaimNames.Sub, utilisateur.Id.ToString()), // Subject = ID utilisateur
        new Claim(JwtRegisteredClaimNames.Email, utilisateur.Email),
        new Claim(JwtRegisteredClaimNames.GivenName, utilisateur.Prenom), // given_name = prénom
        new Claim(JwtRegisteredClaimNames.FamilyName, utilisateur.Nom), // family_name = nom
        
        // Claims personnalisés
        new Claim("image_url", utilisateur.ImageUrl ?? string.Empty),
        new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()) // ID unique du token
    };

    var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:SecretKey"]));
    var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

    var token = new JwtSecurityToken(
        issuer: _config["Jwt:Issuer"],
        audience: _config["Jwt:Audience"],
        claims: claims,
        expires: DateTime.UtcNow.AddHours(1),
        signingCredentials: creds
    );

    return new JwtSecurityTokenHandler().WriteToken(token);
}
    }
}
