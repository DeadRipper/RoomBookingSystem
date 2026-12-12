using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RBA.DBase.Managers.Auth;
using RBA.Models.Request.GetToken;
using RoomBookingApp.Helpers;

namespace RoomBookingApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TokenController(IAuthManager authManager) : ControllerBase
    {
        //[Consumes("application/json")]
        [HttpPost("getToken")]
        public async Task<IActionResult> GetToken([FromBody] GetTokenRequest request)
        {
            var tokenRes = await authManager.GetToken(request);

            if (tokenRes.ErrorCode != 0)
            {
                return BadRequest(new
                {
                    errorCode = tokenRes.ErrorCode
                });
            }

            return Ok(new
            {
                token = tokenRes.Token,
                expirationDate = tokenRes.ExpirationDate
            });
        }
    }
}