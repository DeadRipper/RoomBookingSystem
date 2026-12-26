using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;
using RBA.DBase.DBRelations;
using RBA.DBase.Managers.Auth;
using RBA.Models.Models.AuthModels;
using RBA.Models.Request.GetToken;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace RBA.DBase.Workers.AuthWorkers
{
    public class DbAuthWorker(AppDbContext appDbContext, ILogger<DbAuthWorker> logger, IConfiguration configuration) : IDbAuthManager
    {
        public async Task<AuthModel> GenerateToken(GetTokenRequest request, CancellationToken cancellationToken)
        {
            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["Jwt:Key"]));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, request.ClientId),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new Claim("scope", "rooms.read rooms.book")
            };

            var token = new JwtSecurityToken(configuration["Jwt:Issuer"],
              configuration["Jwt:Audience"],
              claims,
              expires: DateTime.UtcNow.AddMinutes(int.Parse(configuration["Jwt:ExpireMinutes"])),
              signingCredentials: credentials);

            var authResp = new AuthModel
            {
                Token = new JwtSecurityTokenHandler().WriteToken(token),
                ExpirationDate = token.ValidTo,
                CreationDate = DateTime.UtcNow
            };

            appDbContext.Auths.Add(authResp);
            await appDbContext.SaveChangesAsync(cancellationToken);
            return authResp;
        }
    }
}