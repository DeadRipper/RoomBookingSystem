using Microsoft.AspNetCore.Identity;
using ModelContextProtocol.Server;
using RBA.DBase.Managers.User;
using System.ComponentModel;

namespace RoomBookingApp.Tools
{
    public class RegisterUserTool(ILogger<RegisterUserTool> logger, IUserManager userManagment)
    {
        [McpServerTool]
        [Description("Registers a new user")]
        public void RegisterUser(string username, string password, string email)
        {
            // Logic to register a new user
            logger.LogInformation($"Registering user: {username}, Email: {email}");
            // Additional registration logic here
        }
    }
}