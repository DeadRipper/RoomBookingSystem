using Microsoft.AspNetCore.Identity;
using ModelContextProtocol.Server;
using RBA.DBase.Managers.User;
using RBA.Models.Request.User.Registration;
using System.ComponentModel;

namespace RoomBookingApp.Tools.UserTools
{
    public class UserTool(ILogger<UserTool> logger, IUserManager userManagment)
    {
        [McpServerTool(ReadOnly = false, Destructive = false, Idempotent = false, OpenWorld = false)]
        [Description("Registers a new user. Input username, password, and email. On success, returns a confirmation message, on failure, returns an error message and the error code.")]
        public async Task<string> RegisterUser(string username, string password, string email, CancellationToken ct)
        {
            logger.LogInformation("Registering user: {username}, Email: {email}", username, email);

            var result = await userManagment.RegistrateUserAsync(new RegistrationRequest
            {
                UserName = username,
                Password = password,
                Email = email
            }, ct);

            if (result.ErrorCode.HasValue && result.ErrorCode.Value != 0)
            {
                logger.LogError("Failed to register user: {ErrorMessage}", result.ErrorMessage);
                return $"Failed to register user: {result.ErrorMessage}";
            }

            return $"User {username} registered successfully.";
        }
    }
}