namespace SWI.SoftStock.ServerApps.WebApplicationContracts.LicenseService.Add
{
    public enum LicenseCreationStatus
    {
        Success = 0,
        UnknownError = 1,

        InvalidSoftware = 2,

        InvalidDocument = 3
    }
}