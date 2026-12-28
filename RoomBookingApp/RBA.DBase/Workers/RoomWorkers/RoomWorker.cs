using Microsoft.Extensions.Logging;
using RBA.CacheBookings;
using RBA.DBase.Managers.DbWorker;
using RBA.DBase.Managers.Room;
using RBA.Models.Models;
using RBA.Models.Models.RoomBookingModels;
using RBA.Models.Request.RoomBooking.BookRoom;
using RBA.Models.Request.RoomBooking.ChangeBookingSettings;
using RBA.Models.Request.RoomBooking.CheckRoomAvailable;
using RBA.Models.Request.RoomBooking.FindAvailable;
using RBA.Models.Request.RoomBooking.UnbookRoom;
using RBA.Models.States;
using System.Text.Json;

namespace RBA.DBase.Workers.RoomWorkers
{
    public class RoomWorker(ICacheWorker cacheWorker, IRoomDbManager dbWorker, ILogger<RoomWorker> logger) : IRoomManager
    {
        public async Task<string> GetAllRooms(CancellationToken cancellationToken)
        {
            logger.LogInformation("Getting information for all rooms");
            return JsonSerializer.Serialize(await dbWorker.GetAllRooms(cancellationToken));
        }

        public async Task<string> GetRoomInfo(CancellationToken cancellationToken)
        {
            return null;
        }

        public async Task<RoomState> CheckIfRoomIsAvailable(CheckRoomAvailableRequest checkRoomAvailableRequest, CancellationToken cancellationToken)
        {
            logger.LogInformation($"Checking availability for room ID: {checkRoomAvailableRequest.RoomId}");
            RoomState roomState = await dbWorker.GetRoomAvailabilityState(checkRoomAvailableRequest, cancellationToken);
            logger.LogInformation($"End checking availability for room ID: {checkRoomAvailableRequest.RoomId}; Status: {roomState.ToString()}");
            return roomState;
        }

        public async Task<BookState> BookRoom(BookRoomRequest bookRoomRequest, CancellationToken cancellationToken)
        {
            logger.LogInformation("Attempting to book room ID: {RoomId}", bookRoomRequest.RoomId);
            BookState roomState = await dbWorker.BookingRoom(bookRoomRequest, cancellationToken);
            logger.LogInformation("End booking for room ID: {RoomId}; Status: {roomState}", bookRoomRequest.RoomId, roomState);
            return roomState;
        }

        public async Task<BookState> UnbookRoom(UnbookRoomRequest unbookRoomRequest, CancellationToken cancellationToken)
        {
            logger.LogInformation("Attempting to unbook reservation ID: {ReservationId}", unbookRoomRequest.ReservationId);
            BookState roomState = await dbWorker.UnbookingRoom(unbookRoomRequest, cancellationToken);
            logger.LogInformation("End unbooking for reservation ID: {ReservationId}; Status: {roomState}", unbookRoomRequest.ReservationId, roomState);
            return roomState;
        }

        public async Task<ChangesState> ChangeBookingSettings(ChangeBookingSettingsRequest changeBookingSettingsRequest, CancellationToken cancellationToken)
        {
            logger.LogInformation("Attempting to change booking settings for room ID: {RoomId}", changeBookingSettingsRequest.RoomId);
            cacheWorker.InsertNewChanges(changeBookingSettingsRequest);
            logger.LogInformation("End changing booking settings for room ID: {RoomId}; Status: {changesState}", changeBookingSettingsRequest.RoomId, ChangesState.Accepted);
            return ChangesState.Accepted;
        }

        public async Task<IEnumerable<FindAvailableRoomResponse>> FindAvailableRooms(FindAvailableRoomRequest findAvailableRoomRequest, CancellationToken cancellationToken)
        {
            logger.LogInformation("Finding available rooms.");
            return await dbWorker.FindAvailableRooms(findAvailableRoomRequest, cancellationToken);
        }
    }
}