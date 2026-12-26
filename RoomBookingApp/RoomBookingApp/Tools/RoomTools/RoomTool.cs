using ModelContextProtocol.Server;
using RBA.DBase.Managers.Room;
using System.ComponentModel;

namespace RoomBookingApp.Tools.RoomTools
{
    public class RoomTool(ILogger<RoomTool> logger, IRoomManager roomManager)
    {
        [McpServerTool(ReadOnly = true, Destructive = false, Idempotent = true, OpenWorld = false)]
        [Description("Returns a list of all rooms available in the system.")]
        public async Task<string> GetAllRooms(CancellationToken cancellationToken)
        {
            logger.LogInformation("Retrieving all rooms.");
            return await roomManager.GetAllRooms(cancellationToken);
        }
    }
}