namespace MiningObservatory.Web.Infrastructure;

public static class AuthRoles
{
    public const string Admin = "Admin";
    public const string DataEntry = "DataEntry";
    public const string AccountManager = "AccountManager";
    public const string Company = "Company";
    /// <summary>University external contributor (UNI).</summary>
    public const string University = "University";
    /// <summary>CRU external contributor.</summary>
    public const string CRU = "CRU";

    public const string PortalRoles = $"{Admin},{DataEntry},{University},{CRU}";
    public const string AccountManagementRoles = $"{Admin},{AccountManager}";
    public const string CompanyProfileRoles = $"{Company},{Admin},{AccountManager}";
    public const string ExternalContributorRoles = $"{University},{CRU}";
}

public static class AuthPolicies
{
    public const string PortalAccess = "PortalAccess";
    public const string AccountManagement = "AccountManagement";
    public const string CompanyProfile = "CompanyProfile";
}
