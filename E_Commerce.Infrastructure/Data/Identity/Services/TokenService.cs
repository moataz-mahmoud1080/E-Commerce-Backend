using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using E_Commerce.Application.Contracts;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace E_Commerce.Infrastructure.Data.Identity.Services
{
    internal class TokenService(IOptions<TokenSettings> options) : ITokenService
    {
        private readonly TokenSettings _settings= options.Value;
        public string CreateToken(string userId, string email, string userName, IEnumerable<string> roles)
        {
            // Create claims for the token
            var claims = new List<Claim>
            {
                new Claim(JwtRegisteredClaimNames.Sub, userId),
                new Claim(JwtRegisteredClaimNames.Email, email),
                new Claim(JwtRegisteredClaimNames.UniqueName, userName)
            };
            claims.AddRange(roles.Select(role => new Claim(ClaimTypes.Role, role)));
            
            //SigningCredentials[secret Key, Secret Algorithm]
            if(string.IsNullOrEmpty(_settings.SecretKey))
                throw new InvalidOperationException( "Secret key cannot be null or empty.");
            if(_settings.SecretKey.Length < 20)
                throw new InvalidOperationException("Secret key must be at least 16 characters long.");

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_settings.SecretKey));

           var credentials = new SigningCredentials(key ,SecurityAlgorithms.HmacSha256);
            // public JwtSecurityToken(string issuer = null, string audience = null, IEnumerable<Claim> claims = null, DateTime? notBefore = null, DateTime? expires = null, SigningCredentials signingCredentials = null)
            var token = new JwtSecurityToken(
                issuer: _settings.Issuer,
                audience: _settings.Audience,
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(_settings.ExpirationInMinutes),
                signingCredentials: credentials
                );
            return new JwtSecurityTokenHandler().WriteToken(token);
        }

     
    }
    public class TokenSettings
    {
        public string SecretKey { get; set; } = default!;
        public string Issuer { get; set; } = default!;
        public string Audience { get; set; } = default!;
        public int ExpirationInMinutes { get; set; } = 60;
    }
}
