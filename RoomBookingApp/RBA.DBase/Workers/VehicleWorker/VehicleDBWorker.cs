using RBA.DBase.Managers.Vehicle;
using System;
using System.Collections.Generic;
using System.Text;

namespace RBA.DBase.Workers.VehicleWorker
{
    public class VehicleDBWorker : IVehicleDBWorker
    {
        public async Task<bool> BookVehicle(CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> UnbookVehicle(CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }
    }
}