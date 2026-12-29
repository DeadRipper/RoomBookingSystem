using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using RBA.DBase.DBRelations;
using RBA.DBase.Workers.RoomWorkers;
using RBA.DBase.Workers.UserWorkers;
using RBA.Models.Models.RoomBookingModels;
using RBA.Models.Request.RoomBooking.BookRoom;
using RBA.Models.Request.RoomBooking.UnbookRoom;
using RBA.Models.Request.User.Registration;
using RBA.Models.States;
using System;
using System.Collections.Generic;
using System.Text;

namespace RBA.DBase.Tests
{
    public class UserDbWorkerTests
    {
        private DbContextOptions<AppDbContext> _contextOptions;
        private Mock<ILogger<UserDbWorker>> loggerMock;

        [SetUp]
        public async Task Setup()
        {
            _contextOptions = new DbContextOptionsBuilder<AppDbContext>().
                UseInMemoryDatabase(Guid.NewGuid().ToString()).Options;
            using var context = new AppDbContext(_contextOptions);
            var userModel = new UserModel
            {
                Id = 1,
                UserName = "Test User",
                Email = "testuser@example.com",
                Password = "password"
            };
            context.Users.Add(userModel);
            await context.SaveChangesAsync();

            loggerMock = new Mock<ILogger<UserDbWorker>>();
        }

        [Test, TestCaseSource(nameof(ValidRegistrationRequests))]
        public async Task Check_registration_approved(RegistrationRequest request, CancellationToken cancellationToken)
        {
            using var context = new AppDbContext(_contextOptions);
            var result = await new UserDbWorker(context, loggerMock.Object).AddUserAsync(request, cancellationToken);
            Assert.That(result, Is.EqualTo(RegistrationState.Approved));
        }

        [Test, TestCaseSource(nameof(ValidRegistrationRequestsDuplicate))]
        public async Task Check_registration_duplicate(RegistrationRequest request, CancellationToken cancellationToken)
        {
            using var context = new AppDbContext(_contextOptions);
            var result = await new UserDbWorker(context, loggerMock.Object).AddUserAsync(request, cancellationToken);
            Assert.That(result, Is.EqualTo(RegistrationState.Duplicate));
        }

        [Test, TestCaseSource(nameof(ValidRegistrationRequests))]
        public async Task Check_registration_operation_canceled_exception(RegistrationRequest request, CancellationToken cancellationToken)
        {
            using var context = new AppDbContext(_contextOptions);
            cancellationToken = new CancellationToken(true); // Simulate a cancellation
            Assert.Throws<OperationCanceledException>(() => new UserDbWorker(context, loggerMock.Object).AddUserAsync(request, cancellationToken).GetAwaiter().GetResult());
        }



        #region [Test request fixtures]
        public static IEnumerable<TestCaseData> ValidRegistrationRequestsDuplicate()
        {
            yield return new TestCaseData(new RegistrationRequest { UserName = "Test User", Email = "testuser@example.com", Password = "password" }, CancellationToken.None);
        }

        public static IEnumerable<TestCaseData> ValidRegistrationRequests()
        {
            yield return new TestCaseData(new RegistrationRequest { UserName = "Real Test User", Email = "realtestuser@example.com", Password = "realpassword" }, CancellationToken.None);
        }
        #endregion
    }
}