using Microsoft.AspNetCore.Identity;
using ModelContextProtocol.Server;
using RBA.DBase.Managers.User;
using RBA.Models.Request.User.Registration;
using System.ComponentModel;

namespace RoomBookingApp.Tools
{
    public class RegisterUserTool(ILogger<RegisterUserTool> logger, IUserManager userManagment)
    {
        [McpServerTool]
        [Description("Registers a new user")]
        public string RegisterUser(string username, string password, string email)
        {
            // Logic to register a new user
            logger.LogInformation($"Registering user: {username}, Email: {email}");
            // Additional registration logic here
            var result = userManagment.RegistrateUserAsync(new RegistrationRequest
            {
                UserName = username,
                Password = password,
                Email = email
            }).Result;

            if (result.ErrorCode.HasValue && result.ErrorCode.Value != 0)
            {
                logger.LogError("Failed to register user: {ErrorMessage}", result.ErrorMessage);
                return $"Failed to register user: {result.ErrorMessage}";
            }

            return $"User {username} registered successfully.";
        }
    }
}