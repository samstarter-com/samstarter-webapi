using System;
using System.Collections.Generic;

namespace SWI.SoftStock.ServerApps.WebApplicationContracts.LicensingService.UnLicenseMachine
{
	public class UnLicenseMachineRequest
    {
        public Guid MachineId { get; set; }
        public Guid LicenseId { get; set; }
        public System.Collections.Generic.IEnumerable<Guid> SuIds { get; set; }
    }
}