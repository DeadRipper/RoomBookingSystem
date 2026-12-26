using Microsoft.AspNetCore.Identity;
using ModelContextProtocol.Server;
using RBA.DBase.Managers.User;
using RBA.Models.Request.User.Registration;
using System.ComponentModel;

namespace RoomBookingApp.Tools.UserTools
{
    public class UserTool(ILogger<UserTool> logger, IUserManager userManagment)
    {        
        [McpServerTool]
        [Description("Registers a new user. Input username, password, and email. On success, returns a confirmation message, on failure, returns an error message and the error code.")]
        public string RegisterUser(string username, string password, string email, CancellationToken ct)
        {
            // Logic to register a new user
            logger.LogInformation("Registering user: {username}, Email: {email}", username, email);
            // Additional registration logic here
            var result = userManagment.RegistrateUserAsync(new RegistrationRequest
            {
                UserName = username,
                Password = password,
                Email = email
            }, ct).Result;

            if (result.ErrorCode.HasValue && result.ErrorCode.Value != 0)
            {
                logger.LogError("Failed to register user: {ErrorMessage}", result.ErrorMessage);
                return $"Failed to register user: {result.ErrorMessage}";
            }

            return $"User {username} registered successfully.";
        }
    }
}