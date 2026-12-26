using Microsoft.Extensions.Logging;
using RBA.DBase.Managers.Admin;
using RBA.DBase.Managers.DbWorker;
using RBA.Models.Models.RoomBookingModels;
using RBA.Models.Request.Admin.Cancel;
using RBA.Models.Request.Admin.Login;
using RBA.Models.Request.Admin.Logout;
using RBA.Models.Request.Admin.NewRoom;
using RBA.Models.Request.Admin.Reservations;
using System;
using System.Collections.Generic;
using System.Text;

namespace RBA.DBase.Workers.AdminWorkers
{
    public class AdminWorker(IAdminDbManager dbWorker, ILogger<AdminWorker> logger) : IAdminManagment
    {
        public async Task<bool> LoginAsync(LoginRequest request, CancellationToken cancellationToken)
        {
            logger.LogInformation("AdminWorker: LoginAsync called with UserName: {UserName}", request.UserName);
            var result = await dbWorker.LoginAsync(request, cancellationToken);
            logger.LogInformation("AdminWorker: LoginAsync completed with result: {Result}", result);
            return result;
        }

        public async Task<bool> LogoutAsync(LogoutRequest request, CancellationToken cancellationToken)
        {
            logger.LogInformation("AdminWorker: LogoutAsync called");
            var result = await dbWorker.LogoutAsync(request, cancellationToken);
            logger.LogInformation("AdminWorker: LogoutAsync completed with result: {Result}", result);
            return result;
        }

        public async Task<RoomModel> InsertNewRoom(NewRoomRequest roomRequest, CancellationToken cancellationToken)
        {
            logger.LogInformation("AdminWorker: InsertNewRoom called with RoomName: {RoomName}", roomRequest.Name);
            var result = await dbWorker.InsertNewRoom(roomRequest, cancellationToken);
            logger.LogInformation("AdminWorker: InsertNewRoom completed with result: {Result}", result);
            return result;
        }

        public async Task<List<AmenityModel>> GetRoomConfigs(CancellationToken cancellationToken)
        {
            logger.LogInformation("AdminWorker: GetRoomConfigs called");
            var result = await dbWorker.GetRoomConfigs(cancellationToken);
            logger.LogInformation("AdminWorker: GetRoomConfigs completed with result: {Result}", result);
            return result;
        }

        public async Task<int> GetTotalBookings(CancellationToken cancellationToken)
        {
            logger.LogInformation("AdminWorker: GetTotalBookings called");
            var result = await dbWorker.GetTotalBookings(cancellationToken);
            logger.LogInformation("AdminWorker: GetTotalBookings completed with result: {Result}", result);
            return result;
        }

        public async Task<int> GetTodayBookings(CancellationToken cancellationToken)
        {
            logger.LogInformation("AdminWorker: GetTodayBookings called");
            var result = await dbWorker.GetTodayBookings(cancellationToken);
            logger.LogInformation("AdminWorker: GetTodayBookings completed with result: {Result}", result);
            return result;
        }

        public async Task<int> GetAllRoomsCount(CancellationToken cancellationToken)
        {
            logger.LogInformation("AdminWorker: GetAllRoomsCount called");
            var result = await dbWorker.GetAllRoomsCount(cancellationToken);
            logger.LogInformation("AdminWorker: GetAllRoomsCount completed with result: {Result}", result);
            return result;
        }

        public async Task<List<ReservationModel>> GetAllReservations(CancellationToken cancellationToken)
        {
            logger.LogInformation("AdminWorker: GetAllReservations called");
            var result = await dbWorker.GetAllReservations(cancellationToken);
            logger.LogInformation("AdminWorker: GetAllReservations completed with result: {Result}", result);
            return result;
        }

        public async Task<bool> CancelBookingAsync(CancelBookingRequest request, CancellationToken cancellationToken)
        {
            logger.LogInformation("AdminWorker: CancelBookingAsync called");
            var result = await dbWorker.CancelBookingAsync(request, cancellationToken);
            logger.LogInformation("AdminWorker: CancelBookingAsync completed with result: {Result}", result);
            return result;
        }
    }
}