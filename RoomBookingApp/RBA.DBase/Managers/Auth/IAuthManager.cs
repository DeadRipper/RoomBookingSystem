using RBA.Models.Models.AuthModels;
using RBA.Models.Request.GetToken;
using System;
using System.Collections.Generic;
using System.Text;

namespace RBA.DBase.Managers.Auth
{
    public interface IAuthManager
    {
        Task<AuthModel> GenerateToken(GetTokenRequest request, CancellationToken cancellationToken);
        Task<AuthModel> GetToken(GetTokenRequest request, CancellationToken cancellationToken);
    }
}