using System;
using System.Collections.Generic;
using System.Text;

namespace RBA.DBase.Managers.Vehicle
{
    public interface IVehicleDBWorker
    {
        Task<bool> BookVehicle(CancellationToken cancellationToken);
        Task<bool> UnbookVehicle(CancellationToken cancellationToken);
    }
}