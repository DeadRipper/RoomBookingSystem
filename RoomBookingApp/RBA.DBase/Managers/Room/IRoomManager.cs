using RBA.Models.Request.RoomBooking.BookRoom;
using RBA.Models.Request.RoomBooking.ChangeBookingSettings;
using RBA.Models.Request.RoomBooking.CheckRoomAvailable;
using RBA.Models.Request.RoomBooking.GetAllRooms;
using RBA.Models.Request.RoomBooking.UnbookRoom;
using RBA.Models.States;
using System;
using System.Collections.Generic;
using System.Text;

namespace RBA.DBase.Managers.Room
{
    public interface IRoomManager
    {
        Task<RoomState> CheckIfRoomIsAvailable(CheckRoomAvailableRequest checkRoomAvailableRequest);
        Task<BookState> BookRoom(BookRoomRequest bookRoomRequest);
        Task<BookState> UnbookRoom(UnbookRoomRequest unbookRoomRequest);
        Task<ChangesState> ChangeBookingSettings(ChangeBookingSettingsRequest changeBookingSettingsRequest);
        Task<string> GetRoomInfo();
        Task<IEnumerable<GetAllRoomsResponse>> GetAllRooms(CancellationToken cancellationToken);
    }
}