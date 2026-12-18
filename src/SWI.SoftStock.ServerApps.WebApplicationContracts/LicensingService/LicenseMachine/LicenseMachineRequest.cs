using System;
using System.Collections.Generic;

namespace SWI.SoftStock.ServerApps.WebApplicationContracts.LicensingService.LicenseMachine
{
	public class LicenseMachineRequest
    {
        public Guid MachineId { get; set; }
        public Guid LicenseId { get; set; }
        public IEnumerable<Guid> SuIds { get; set; }
    }
}