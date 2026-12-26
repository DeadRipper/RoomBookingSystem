using RBA.Models.Models.RoomBookingModels;
using RBA.Models.Request.Admin.Cancel;
using RBA.Models.Request.Admin.Login;
using RBA.Models.Request.Admin.Logout;
using RBA.Models.Request.Admin.NewRoom;
using RBA.Models.Request.Admin.Reservations;
using System;
using System.Collections.Generic;
using System.Text;

namespace RBA.DBase.Managers.Admin
{
    public interface IAdminManagment
    {
        Task<bool> LoginAsync(LoginRequest request, CancellationToken cancellationToken);
        Task<bool> LogoutAsync(LogoutRequest request, CancellationToken cancellationToken);
        Task<RoomModel> InsertNewRoom(NewRoomRequest request, CancellationToken cancellationToken);
        Task<List<AmenityModel>> GetRoomConfigs(CancellationToken cancellationToken);
        Task<int> GetTotalBookings(CancellationToken cancellationToken);
        Task<int> GetAllRoomsCount(CancellationToken cancellationToken);
        Task<int> GetTodayBookings(CancellationToken cancellationToken);
        Task<List<ReservationModel>> GetAllReservations(CancellationToken cancellationToken);
        Task<bool> CancelBookingAsync(CancelBookingRequest request, CancellationToken cancellationToken);
    }
}