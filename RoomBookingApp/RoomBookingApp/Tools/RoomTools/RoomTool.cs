using ModelContextProtocol.Server;
using RBA.DBase.Managers.Room;
using System.ComponentModel;

namespace RoomBookingApp.Tools.RoomTools
{
    public class RoomTool(ILogger<RoomTool> logger, IRoomManager roomManager)
    {
        [McpServerTool]
        [Description("Returns a list of all rooms available in the system.")]
        public async Task<string> GetAllRooms(CancellationToken cancellationToken)
        {
            // Logic to retrieve all rooms
            logger.LogInformation("Retrieving all rooms.");
            // Additional logic here
            return await roomManager.GetAllRooms(cancellationToken);
        }
    }
}