using RBA.Models.Models.RoomBookingModels;
using RBA.Models.Request.RoomBooking.BookRoom;
using RBA.Models.Request.RoomBooking.CheckRoomAvailable;
using RBA.Models.Request.RoomBooking.FindAvailable;
using RBA.Models.Request.RoomBooking.UnbookRoom;
using RBA.Models.States;
using System;
using System.Collections.Generic;
using System.Text;

namespace RBA.DBase.Managers.Room
{
    public interface IRoomDbManager
    {
        Task<RoomState> GetRoomAvailabilityState(CheckRoomAvailableRequest checkRoomAvailableRequest, CancellationToken cancellationToken);
        Task<BookState> BookingRoom(BookRoomRequest bookRoomRequest, CancellationToken cancellationToken);
        Task<BookState> UnbookingRoom(UnbookRoomRequest unbookRoomRequest, CancellationToken cancellationToken);
        Task<IEnumerable<RoomModel>> GetAllRooms(CancellationToken cancellationToken);
        Task<IEnumerable<FindAvailableRoomResponse>> FindAvailableRooms(FindAvailableRoomRequest findAvailableRoomRequest, CancellationToken cancellationToken);
    }
}