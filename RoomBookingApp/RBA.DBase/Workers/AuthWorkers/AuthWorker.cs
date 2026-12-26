using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using RBA.DBase.DBRelations;
using RBA.DBase.Managers.Auth;
using RBA.Models.Models.AuthModels;
using RBA.Models.Request.GetToken;
using System;
using System.Collections.Generic;
using System.Text;

namespace RBA.DBase.Workers.AuthWorkers
{
    public class AuthWorker(AppDbContext appDbContext, ILogger<AuthWorker> logger, IDbAuthManager dbAuthManager) : IAuthManager
    {
        public async Task<AuthModel> GenerateToken(GetTokenRequest request, CancellationToken cancellationToken)
        {
            return await dbAuthManager.GenerateToken(request, cancellationToken);
        }

        public async Task<AuthModel> GetToken(GetTokenRequest request, CancellationToken cancellationToken)
        {
            var isecret = await appDbContext.AdminInfo.FirstOrDefaultAsync(a => a.Username == request.ClientId && a.Secret == request.ClientSecret, cancellationToken);
            if (isecret == null)
                return new AuthModel()
                {
                    ErrorCode = 1
                };

            var token = await appDbContext.Auths.FirstOrDefaultAsync();
            if (token == null || token.ExpirationDate < DateTime.UtcNow)
                return await GenerateToken(request, cancellationToken);
            else
                return token;
        }
    }
}