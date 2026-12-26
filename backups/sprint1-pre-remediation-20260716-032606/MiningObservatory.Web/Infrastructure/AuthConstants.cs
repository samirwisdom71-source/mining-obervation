namespace MiningObservatory.Web.Infrastructure;

public static class AuthRoles
{
    public const string Admin = "Admin";
    public const string DataEntry = "DataEntry";
    public const string AccountManager = "AccountManager";
    public const string Company = "Company";

    public const string PortalRoles = $"{Admin},{DataEntry}";
    public const string AccountManagementRoles = $"{Admin},{AccountManager}";
    public const string CompanyProfileRoles = $"{Company},{Admin},{AccountManager}";
}

public static class AuthPolicies
{
    public const string PortalAccess = "PortalAccess";
    public const string AccountManagement = "AccountManagement";
    public const string CompanyProfile = "CompanyProfile";
}
