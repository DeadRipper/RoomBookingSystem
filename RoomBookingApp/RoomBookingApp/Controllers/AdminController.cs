using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RBA.DBase.Managers.Admin;
using RBA.Models.Request.Admin.Cancel;
using RBA.Models.Request.Admin.Login;
using RBA.Models.Request.Admin.Logout;
using RBA.Models.Request.Admin.NewRoom;

namespace RoomBookingApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AdminController(IAdminManagment _adminManagment) : ControllerBase
    {
        [Authorize]
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request, CancellationToken cancellationToken)
        {
            if (!await _adminManagment.LoginAsync(request, cancellationToken))
                return Unauthorized();
            return Ok();
        }

        [Authorize]
        [HttpPost("logout")]
        public async Task<IActionResult> Logout([FromBody] LogoutRequest request, CancellationToken cancellationToken)
        {
            if (!await _adminManagment.LogoutAsync(request, cancellationToken))
                return BadRequest();
            return Ok();
        }

        [Authorize]
        [HttpGet("getAllRoomsCount")]
        public async Task<IActionResult> GetAllRoomsCount(CancellationToken cancellationToken)
        {
            return Ok(await _adminManagment.GetAllRoomsCount(cancellationToken));
        }

        [Authorize]
        [HttpGet("getTodayBookings")]
        public async Task<IActionResult> GetTodayBookings(CancellationToken cancellationToken)
        {
            return Ok(await _adminManagment.GetTodayBookings(cancellationToken));
        }

        [Authorize]
        [HttpGet("totalBookings")]
        public async Task<IActionResult> TotalBookings(CancellationToken cancellationToken)
        {
            return Ok(await _adminManagment.GetTotalBookings(cancellationToken));
        }

        [Authorize]
        [HttpGet("getAllReservations")]
        public async Task<IActionResult> GetAllReservations(CancellationToken cancellationToken)
        {
            return Ok(await _adminManagment.GetAllReservations(cancellationToken));
        }

        [Authorize]
        [HttpGet("getRoomConfigs")]
        public async Task<IActionResult> GetRoomConfigs(CancellationToken cancellationToken)
        {
            return Ok(await _adminManagment.GetRoomConfigs(cancellationToken));
        }

        [Authorize]
        [HttpPost("addRoom")]
        public async Task<IActionResult> AddRoom([FromBody] NewRoomRequest request, CancellationToken cancellationToken)
        {            
            var newRoom = await _adminManagment.InsertNewRoom(request, cancellationToken);
            if (newRoom == null)
                return BadRequest();
            return Ok(newRoom);
        }

        [Authorize]
        [HttpPost("cancelBooking")]
        public async Task<IActionResult> CancelBooking([FromBody] CancelBookingRequest request, CancellationToken cancellationToken)
        {
            return Ok(await _adminManagment.CancelBookingAsync(request, cancellationToken));
        }
    }
}