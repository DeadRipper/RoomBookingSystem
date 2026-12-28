using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RBA.DBase.Managers.Vehicle;

namespace RoomBookingApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VehicleController(ILogger<VehicleController> logger, IVehicleManager vehicleManager) : ControllerBase
    {
        [Authorize]
        [HttpPost("bookVehicle")]
        public async Task<IActionResult> BookVehicle(CancellationToken cancellationToken)
        {
            var result = await vehicleManager.BookVehicle(cancellationToken);
            if (!result)
            {
                return BadRequest(new
                {
                    errorCode = 1
                });
            }
            return Ok(new
            {
                success = true
            });
        }

        [Authorize]
        [HttpPost("unbookVehicle")]
        public async Task<IActionResult> UnbookVehicle(CancellationToken cancellationToken)
        {
            var result = await vehicleManager.UnbookVehicle(cancellationToken);
            if (!result)
            {
                return BadRequest(new
                {
                    errorCode = 1
                });
            }
            return Ok(new
            {
                success = true
            });
        }
    }
}