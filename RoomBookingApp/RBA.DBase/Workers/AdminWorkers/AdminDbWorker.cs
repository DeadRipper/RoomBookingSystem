using RBA.DBase.Security;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using RBA.DBase.DBRelations;
using RBA.DBase.Managers.Admin;
using RBA.DBase.Workers.RoomWorkers;
using RBA.Models.Models.RoomBookingModels;
using RBA.Models.Request.Admin.Cancel;
using RBA.Models.Request.Admin.Login;
using RBA.Models.Request.Admin.Logout;
using RBA.Models.Request.Admin.NewRoom;
using RBA.Models.Request.RoomBooking.UnbookRoom;
using RBA.Models.States;
using System;
using System.Collections.Generic;
using System.Text;

namespace RBA.DBase.Workers.AdminWorkers
{
    public class AdminDbWorker(AppDbContext appDbContext, ILogger<AdminDbWorker> logger) : IAdminDbManager
    {
        public async Task<bool> CancelBookingAsync(CancelBookingRequest request, CancellationToken cancellationToken)
        {
            var reservation = await appDbContext.Reservations.FirstOrDefaultAsync(r => r.Id == request.Id, cancellationToken);
            if (reservation == null)
            {
                logger.LogWarning($"Cancel booking attempt failed for Booking ID: {request.Id}");
                return false;
            }

            appDbContext.Reservations.Remove(reservation);
            await appDbContext.SaveChangesAsync(cancellationToken);
            return true;
        }

        public async Task<List<ReservationModel>> GetAllReservations(CancellationToken cancellationToken)
        {
            return await appDbContext.Reservations.ToListAsync(cancellationToken);
        }

        public async Task<int> GetAllRoomsCount(CancellationToken cancellationToken)
        {
            return await appDbContext.Rooms.CountAsync(cancellationToken);
        }

        public Task<List<AmenityModel>> GetRoomConfigs(CancellationToken cancellationToken)
        {
            return appDbContext.Amenities.ToListAsync(cancellationToken);
        }

        public async Task<int> GetTotalBookings(CancellationToken cancellationToken)
        {
            return await appDbContext.Reservations.CountAsync(cancellationToken);
        }

        public async Task<int> GetTodayBookings(CancellationToken cancellationToken)
        {
            return await appDbContext.Reservations.Where(r => r.Date.Date == DateTime.Today).CountAsync(cancellationToken);
        }

        public async Task<RoomModel> InsertNewRoom(NewRoomRequest request, CancellationToken cancellationToken)
        {
            var getAmenity = await appDbContext.Amenities.FirstOrDefaultAsync(a => a.Id == request.Amenities.Id, cancellationToken);

            if (getAmenity == null)
            {
                logger.LogWarning($"Insert new room attempt failed for Room Name: {request.Name}");
                return null;
            }

            var newRoom = new RoomModel
            {
                Name = request.Name,
                Floor = request.Floor,
                Capacity = request.Capacity,
                Amenities = getAmenity,
                Image = request.Image
            };
            appDbContext.Rooms.Add(newRoom);
            await appDbContext.SaveChangesAsync(cancellationToken);
            return newRoom;
        }

        public async Task<bool> LoginAsync(LoginRequest request, CancellationToken cancellationToken)
        {
            var isUserExists = await appDbContext.AdminInfo.AnyAsync(x => x.Username == request.UserName, cancellationToken);
            if (!isUserExists)
            {
                logger.LogWarning($"Login attempt failed for Admin Username: {request.UserName}");
                return false;
            }

            var info = await appDbContext.AdminInfo.FirstOrDefaultAsync(x => x.Username == request.UserName, cancellationToken);

            if (info == null || !PasswordHasher.Verify(request.Password, info.Password, out var needsRehash))
            {
                logger.LogWarning($"Login attempt failed for Admin Username: {request.UserName}");
                return false;
            }

            if (needsRehash)
            {
                // transparently upgrade a legacy plaintext password to a salted hash
                info.Password = PasswordHasher.Hash(request.Password);
            }

            info.CurrentlyIn = 1;
            info.LoginDate = DateTime.Now;

            appDbContext.Admins.Where(x => x.AdminInfo.Username == request.UserName)?.FirstOrDefault()?.AdminInfo = info;
            await appDbContext.SaveChangesAsync(cancellationToken);

            return true;
        }

        public async Task<bool> LogoutAsync(LogoutRequest request, CancellationToken cancellationToken)
        {
            var findCurrentAdmin = appDbContext.AdminInfo.FirstOrDefault(x => x.Username == request.UserName);

            if (findCurrentAdmin == null)
            {
                logger.LogWarning($"Logout attempt failed for Admin Username: {request.UserName}");
                return false;
            }

            var info = await appDbContext.AdminInfo.FirstAsync(x => x.Username == request.UserName, cancellationToken);
            info.CurrentlyIn = 0;
            info.LogoutDate = DateTime.Now;

            appDbContext.Admins.Where(x => x.AdminInfo.Username == request.UserName)?.FirstOrDefault()?.AdminInfo = info;
            await appDbContext.SaveChangesAsync(cancellationToken);

            return true;
        }
    }
}