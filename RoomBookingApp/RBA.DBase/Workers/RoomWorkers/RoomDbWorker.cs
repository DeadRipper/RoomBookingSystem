using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using RBA.DBase.DBRelations;
using RBA.DBase.Managers.Room;
using RBA.Models.Models.RoomBookingModels;
using RBA.Models.Request.RoomBooking.BookRoom;
using RBA.Models.Request.RoomBooking.CheckRoomAvailable;
using RBA.Models.Request.RoomBooking.FindAvailable;
using RBA.Models.Request.RoomBooking.UnbookRoom;
using RBA.Models.States;
using System;
using System.Collections.Generic;
using System.Text;

namespace RBA.DBase.Workers.RoomWorkers
{
    public class RoomDbWorker(AppDbContext appDbContext, ILogger<RoomDbWorker> logger) : IRoomDbManager
    {
        public async Task<BookState> BookingRoom(BookRoomRequest bookRoomRequest, CancellationToken cancellationToken)
        {
            if (bookRoomRequest.RoomId == 0 || bookRoomRequest.UserId == 0)
                return BookState.Failed;

            if (appDbContext.Users.FirstOrDefault(x => x.Id == bookRoomRequest.UserId) == null)
            {
                logger.LogError($"User with ID: {bookRoomRequest.UserId} not found while booking room for Room ID: {bookRoomRequest.RoomId}");
                return BookState.Failed;
            }

            RoomModel room;

            try
            {
                room = appDbContext?.Rooms?.Where(x => x.Id == bookRoomRequest.RoomId)?.FirstOrDefault();
                var reserv = await appDbContext?.Reservations.Where(r => r.Date == bookRoomRequest.BookingDate && r.RoomId == bookRoomRequest.RoomId)?.FirstOrDefaultAsync(cancellationToken);
                if (room == null || reserv != null)
                    return BookState.Failed;
            }
            catch
            {
                logger.LogError($"Error while booking room for Room ID: {bookRoomRequest.RoomId}");
                throw;
            }

            var reservation = new ReservationModel
            {
                RoomId = bookRoomRequest.RoomId,
                Date = bookRoomRequest.BookingDate.ToUniversalTime(),
                UserId = bookRoomRequest.UserId,
                MeetingTitle = bookRoomRequest.MeetingTitle
            };
            appDbContext.Reservations.Add(reservation);

            await appDbContext.SaveChangesAsync(cancellationToken);
            return BookState.Confirmed;
        }

        public async Task<IEnumerable<FindAvailableRoomResponse>> FindAvailableRooms(FindAvailableRoomRequest findAvailableRoomRequest, CancellationToken cancellationToken)
        {
            if (findAvailableRoomRequest.Date == null || findAvailableRoomRequest.Capacity == null)
                return Enumerable.Empty<FindAvailableRoomResponse>();

            var dateUtc = findAvailableRoomRequest.Date.Value.ToUniversalTime();

            var result = await appDbContext.Rooms.AsNoTracking()
                .Include(r => r.Amenities)
                .Where(r => 
                !appDbContext.Reservations.Any(res => res.RoomId == r.Id 
                && res.Date == dateUtc) 
                && r.Capacity >= findAvailableRoomRequest.Capacity)
                .Select(r => new FindAvailableRoomResponse { RoomId = r.Id, Name = r.Name })
                .ToListAsync(cancellationToken);

            return result;
        }

        public async Task<IEnumerable<RoomModel>> GetAllRooms(CancellationToken cancellationToken) => await appDbContext.Rooms.AsNoTracking().Include(r => r.Amenities).Where(x => x.Id != 0).ToListAsync(cancellationToken);

        public async Task<RoomState> GetRoomAvailabilityState(CheckRoomAvailableRequest checkRoomAvailableRequest, CancellationToken cancellationToken)
        {
            try
            {
                var reservation = await appDbContext.Reservations?.Where(r => r.Date == checkRoomAvailableRequest.Date && r.RoomId == checkRoomAvailableRequest.RoomId)?.FirstOrDefaultAsync(cancellationToken);
                if (reservation != null)
                    return RoomState.Occupied;
                else
                    return RoomState.Available;
            }
            catch
            {
                logger.LogError($"Error while getting room state for Room ID: {checkRoomAvailableRequest.RoomId}");
                throw;
            }
        }

        public async Task<BookState> UnbookingRoom(UnbookRoomRequest unbookRoomRequest, CancellationToken cancellationToken)
        {
            if (unbookRoomRequest.ReservationId <= 0)
            {
                logger.LogError("Invalid reservation ID while attempting to unbook room.");
                return BookState.Failed;
            }

            var reservation = await appDbContext.Reservations
                .FirstOrDefaultAsync(r => r.Id == unbookRoomRequest.ReservationId && r.RoomId == unbookRoomRequest.RoomId, cancellationToken);

            if (reservation == null)
            {
                logger.LogError($"Reservation with ID: {unbookRoomRequest.ReservationId} not found while unbooking room.");
                return BookState.Failed;
            }

            appDbContext.Reservations.Remove(reservation);
            await appDbContext.SaveChangesAsync(cancellationToken);
            return BookState.Cancelled;
        }
    }
}