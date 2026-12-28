using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using RBA.DBase.DBRelations;
using RBA.DBase.Managers.DbWorker;
using RBA.DBase.Workers.RoomWorkers;
using RBA.Models.Models.RoomBookingModels;
using RBA.Models.Request.RoomBooking.BookRoom;
using RBA.Models.Request.RoomBooking.CheckRoomAvailable;
using RBA.Models.Request.RoomBooking.FindAvailable;
using RBA.Models.Request.RoomBooking.UnbookRoom;
using RBA.Models.States;

namespace RBA.DBase.Tests
{
    public class RoomDbWorkerTests
    {
        private DbContextOptions<AppDbContext> _contextOptions;
        private Mock<ILogger<RoomDbWorker>> loggerMock;

        [SetUp]
        public async Task Setup()
        {
            _contextOptions = new DbContextOptionsBuilder<AppDbContext>().
                UseInMemoryDatabase(Guid.NewGuid().ToString()).Options;
            using var context = new AppDbContext(_contextOptions);
            var requestedRoom = new RoomModel
            {
                Id = 1,
                Name = "Test Room",
                Capacity = 10,
                Image = string.Empty,
                Amenities = new AmenityModel()
                {
                    Id = 1,
                    Name = string.Empty
                },
                Floor = 1
            };
            var userModel = new UserModel
            {
                Id = 1,
                UserName = "Test User",
                Email = "testuser@example.com",
                Password = "password"
            };
            var resevationModel = new ReservationModel
            {
                Id = 1,
                RoomId = 1,
                Date = DateTime.Parse("2024-01-01T09:00:00"),
                MeetingTitle = "Test Meeting",
                UserId = 1
            };
            context.Users.Add(userModel);
            context.Rooms.Add(requestedRoom);
            context.Reservations.Add(resevationModel);
            await context.SaveChangesAsync();

            loggerMock = new Mock<ILogger<RoomDbWorker>>();
        }

        [Test, TestCaseSource(nameof(ValidBookingRequests))]
        public async Task Check_success_booking_room(BookRoomRequest request, CancellationToken cancellationToken)
        {
            using var context = new AppDbContext(_contextOptions);
            // Clear reservations to simulate room availability
            context.Reservations.RemoveRange(context.Reservations);
            context.SaveChanges();
            var result = await new RoomDbWorker(context, loggerMock.Object).BookingRoom(request, cancellationToken);
            Assert.That(result, Is.EqualTo(BookState.Confirmed));
        }

        [Test, TestCaseSource(nameof(ValidBookingRequests))]
        public async Task Check_double_booking_returns_failed(BookRoomRequest request, CancellationToken cancellationToken)
        {
            using var context = new AppDbContext(_contextOptions);
            await new RoomDbWorker(context, loggerMock.Object).BookingRoom(request, cancellationToken);
            using var context2 = new AppDbContext(_contextOptions);
            var result = await new RoomDbWorker(context2, loggerMock.Object).BookingRoom(request, cancellationToken);
            Assert.That(result, Is.EqualTo(BookState.Failed));
        }

        [Test, TestCaseSource(nameof(InvalidBookingRequests))]
        public async Task Check_invalid_booking_returns_failed(BookRoomRequest request, CancellationToken cancellationToken)
        {
            using var context = new AppDbContext(_contextOptions);
            var result = await new RoomDbWorker(context, loggerMock.Object).BookingRoom(request, cancellationToken);
            Assert.That(result, Is.EqualTo(BookState.Failed));
        }

        [Test, TestCaseSource(nameof(ValidCheckRoomAvailableRequests))]
        public async Task Check_room_available_success(CheckRoomAvailableRequest request, CancellationToken cancellationToken)
        {
            using var context = new AppDbContext(_contextOptions);
            // Clear reservations to simulate room availability
            context.Reservations.RemoveRange(context.Reservations);
            context.SaveChanges();
            var result = await new RoomDbWorker(context, loggerMock.Object).GetRoomAvailabilityState(request, cancellationToken);
            Assert.That(result, Is.EqualTo(RoomState.Available));
        }

        [Test, TestCaseSource(nameof(ValidCheckRoomAvailableRequests))]
        public async Task Check_room_available_failed(CheckRoomAvailableRequest request, CancellationToken cancellationToken)
        {
            // Context 1 — seed
            using var context = new AppDbContext(_contextOptions);
            // Context 2 — act (fresh, like a real HTTP request would get)
            using var context2 = new AppDbContext(_contextOptions);
            var result = await new RoomDbWorker(context2, loggerMock.Object).GetRoomAvailabilityState(request, cancellationToken);
            Assert.That(result, Is.EqualTo(RoomState.Occupied));
        }

        [Test, TestCaseSource(nameof(ValidUnbookRoomRequests))]
        public async Task Check_unbook_success_with_room_and_reservation(UnbookRoomRequest request, CancellationToken cancellationToken)
        {
            using var context = new AppDbContext(_contextOptions);
            var result = await new RoomDbWorker(context, loggerMock.Object).UnbookingRoom(request, cancellationToken);
            Assert.That(result, Is.EqualTo(BookState.Cancelled));
        }

        [Test, TestCaseSource(nameof(InvalidUnbookRoomRequestsWithoutRoom))]
        public async Task Check_unbook_false_without_room(UnbookRoomRequest request, CancellationToken cancellationToken)
        {
            using var context = new AppDbContext(_contextOptions);
            var result = await new RoomDbWorker(context, loggerMock.Object).UnbookingRoom(request, cancellationToken);
            Assert.That(result, Is.EqualTo(BookState.Failed));
        }

        [Test, TestCaseSource(nameof(InvalidUnbookRoomRequestsWithoutReservationId))]
        public async Task Check_unbook_false_without_reservation_id(UnbookRoomRequest request, CancellationToken cancellationToken)
        {
            using var context = new AppDbContext(_contextOptions);
            var result = await new RoomDbWorker(context, loggerMock.Object).UnbookingRoom(request, cancellationToken);
            Assert.That(result, Is.EqualTo(BookState.Failed));
        }

        [Test, TestCaseSource(nameof(ValidFindAvailableRoomRequests))]
        public async Task Check_Find_Available_Rooms_finds_available_rooms(FindAvailableRoomRequest request, CancellationToken cancellationToken)
        {
            using var context = new AppDbContext(_contextOptions);
            var result = await new RoomDbWorker(context, loggerMock.Object).FindAvailableRooms(request, cancellationToken);
            Assert.That(result, Is.Not.Empty);
            
            var reservedRoomIds = await context.Reservations
                .Where(r => r.Date == request.Date)
                .Select(r => r.RoomId)
                .ToListAsync(cancellationToken);

            Assert.That(result.All(r => !reservedRoomIds.Contains(r.RoomId)), Is.True, "Some available rooms are actually reserved.");
            Assert.That(result.All(r => context.Rooms.Any(room => room.Id == r.RoomId && room.Capacity >= request.Capacity)), Is.True, "Some available rooms do not meet the capacity requirement.");
        }

        [Test, TestCaseSource(nameof(InvalidFindAvailableRoomRequests))]
        public async Task Check_Find_Available_Rooms_returns_empty_for_invalid_requests(FindAvailableRoomRequest request, CancellationToken cancellationToken)
        {
            using var context = new AppDbContext(_contextOptions);
            var result = await new RoomDbWorker(context, loggerMock.Object).FindAvailableRooms(request, cancellationToken);
            Assert.That(result, Is.Empty);
        }

        #region [Test request fixtures]
        public static IEnumerable<TestCaseData> ValidBookingRequests()
        {
            yield return new TestCaseData(new BookRoomRequest { RoomId = 1, UserId = 1, BookingDate = DateTime.Parse("2024-01-01T09:00:00"), MeetingTitle = "Meeting" }, CancellationToken.None);
        }

        public static IEnumerable<TestCaseData> InvalidBookingRequests()
        {
            yield return new TestCaseData(new BookRoomRequest { RoomId = 999, UserId = 1, BookingDate = DateTime.Parse("2024-01-01T09:00:00"), MeetingTitle = "Meeting" }, CancellationToken.None);
            yield return new TestCaseData(new BookRoomRequest { RoomId = 1, UserId = 999, BookingDate = DateTime.Parse("2024-01-01T09:00:00"), MeetingTitle = "Meeting" }, CancellationToken.None);
        }

        public static IEnumerable<TestCaseData> ValidCheckRoomAvailableRequests()
        {
            yield return new TestCaseData(new CheckRoomAvailableRequest { RoomId = 1, Date = DateTime.Parse("2024-01-01T09:00:00") }, CancellationToken.None);
        }

        public static IEnumerable<TestCaseData> ValidUnbookRoomRequests()
        {
            yield return new TestCaseData(new UnbookRoomRequest { ReservationId = 1, RoomId = 1 }, CancellationToken.None);
        }

        public static IEnumerable<TestCaseData> InvalidUnbookRoomRequestsWithoutRoom()
        {
            yield return new TestCaseData(new UnbookRoomRequest { ReservationId = 1 }, CancellationToken.None);
        }

        public static IEnumerable<TestCaseData> InvalidUnbookRoomRequestsWithoutReservationId()
        {
            yield return new TestCaseData(new UnbookRoomRequest { RoomId = 1 }, CancellationToken.None);
        }

        public static IEnumerable<TestCaseData> ValidFindAvailableRoomRequests()
        {
            yield return new TestCaseData(new FindAvailableRoomRequest { Date = DateTime.Parse("2024-01-01T10:00:00"), Capacity = 10 }, CancellationToken.None);
        }

        public static IEnumerable<TestCaseData> InvalidFindAvailableRoomRequests()
        {
            yield return new TestCaseData(new FindAvailableRoomRequest { Date = null, Capacity = 10 }, CancellationToken.None);
            yield return new TestCaseData(new FindAvailableRoomRequest { Date = DateTime.Parse("2024-01-01T10:00:00"), Capacity = null }, CancellationToken.None);
            yield return new TestCaseData(new FindAvailableRoomRequest { Date = null, Capacity = null }, CancellationToken.None);
        }
        #endregion
    }
}