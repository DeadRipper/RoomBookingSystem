using ModelContextProtocol;
using ModelContextProtocol.Server;
using RBA.DBase.Managers.Room;
using RBA.Models.Models.RoomBookingModels;
using RBA.Models.Request.RoomBooking.ChangeBookingSettings;
using RBA.Models.Request.RoomBooking.CheckRoomAvailable;
using RBA.Models.Request.RoomBooking.FindAvailable;
using RBA.Models.Request.RoomBooking.UnbookRoom;
using RBA.Models.States;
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

        [McpServerTool(ReadOnly = true, Destructive = false, Idempotent = true, OpenWorld = false)]
        [Description("Checks if a room is available for booking.")]
        public async Task<CheckRoomAvailableResponse> CheckRoomAvailable(CheckRoomAvailableRequest request, CancellationToken cancellationToken)
        {
            logger.LogInformation("Checking room availability.");
            return new CheckRoomAvailableResponse
            {
                roomState = await roomManager.CheckIfRoomIsAvailable(request, cancellationToken)
            };
        }

        [McpServerTool(Destructive = false, Idempotent = false, OpenWorld = false)]
        [Description("Changes the settings for a room booking.")]
        public async Task<ChangesState> ChangeBookingSettings(ChangeBookingSettingsRequest request, CancellationToken cancellationToken)
        {
            logger.LogInformation("Changing room booking settings.");
            return await roomManager.ChangeBookingSettings(request, cancellationToken);
        }

        [McpServerTool(Destructive = true, Idempotent = true, OpenWorld = false)]
        [Description("Unbooks a room in the system.")]
        public async Task<BookState> UnbookRoom(UnbookRoomRequest request, CancellationToken cancellationToken)
        {
            logger.LogInformation("Unbooking room.");
            return await roomManager.UnbookRoom(request, cancellationToken);
        }

        [McpServerTool(ReadOnly = true, Destructive = false, Idempotent = true, OpenWorld = false)]
        [Description("Finds available rooms in the system.")]
        public async Task<IEnumerable<FindAvailableRoomResponse>> FindAvailableRooms([Description("The request containing the criteria for finding available rooms. DateTime in UTC.")] FindAvailableRoomRequest request, CancellationToken cancellationToken)
        {
            if (request.Date == null || request.Capacity == null)
            {
                logger.LogInformation("Invalid request for finding available rooms.");
                throw new McpException("Invalid request: Date and Capacity must be provided.");
            }

            logger.LogInformation("Finding available rooms.");
            return await roomManager.FindAvailableRooms(request, cancellationToken);
        }
    }
}