using RBA.Models.Models.RoomBookingModels;
using RBA.Models.Request.RoomBooking.BookRoom;
using RBA.Models.Request.RoomBooking.ChangeBookingSettings;
using RBA.Models.Request.RoomBooking.CheckRoomAvailable;
using RBA.Models.Request.RoomBooking.FindAvailable;
using RBA.Models.Request.RoomBooking.UnbookRoom;
using RBA.Models.States;
using System;
using System.Collections.Generic;
using System.Text;

namespace RBA.DBase.Managers.Room
{
    public interface IRoomManager
    {
        Task<RoomState> CheckIfRoomIsAvailable(CheckRoomAvailableRequest checkRoomAvailableRequest, CancellationToken cancellationToken);
        Task<BookState> BookRoom(BookRoomRequest bookRoomRequest, CancellationToken cancellationToken);
        Task<BookState> UnbookRoom(UnbookRoomRequest unbookRoomRequest, CancellationToken cancellationToken);
        Task<ChangesState> ChangeBookingSettings(ChangeBookingSettingsRequest changeBookingSettingsRequest, CancellationToken cancellationToken);
        Task<string> GetRoomInfo(CancellationToken cancellationToken);
        Task<string> GetAllRooms(CancellationToken cancellationToken);
        Task<IEnumerable<FindAvailableRoomResponse>> FindAvailableRooms(FindAvailableRoomRequest findAvailableRoomRequest, CancellationToken cancellationToken);
    }
}