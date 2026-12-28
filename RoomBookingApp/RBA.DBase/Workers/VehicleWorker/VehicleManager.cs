using RBA.DBase.Managers.Vehicle;
using System;
using System.Collections.Generic;
using System.Text;

namespace RBA.DBase.Workers.VehicleWorker
{
    public class VehicleManager(IVehicleDBWorker vehicleDBWorker) : IVehicleManager
    {
        public async Task<bool> BookVehicle(CancellationToken cancellationToken)
        {
            return await vehicleDBWorker.BookVehicle(cancellationToken);
        }

        public async Task<bool> UnbookVehicle(CancellationToken cancellationToken)
        {
            return await vehicleDBWorker.UnbookVehicle(cancellationToken);
        }
    }
}