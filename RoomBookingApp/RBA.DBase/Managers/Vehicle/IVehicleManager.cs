using System;
using System.Collections.Generic;
using System.Text;

namespace RBA.DBase.Managers.Vehicle
{
    public interface IVehicleManager
    {
        public Task<bool> BookVehicle(CancellationToken cancellationToken);
        public Task<bool> UnbookVehicle(CancellationToken cancellationToken);
    }
}