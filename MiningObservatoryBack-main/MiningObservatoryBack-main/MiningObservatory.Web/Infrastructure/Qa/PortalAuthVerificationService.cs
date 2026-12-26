using MiningObservatory.Web.Infrastructure;

namespace MiningObservatory.Web.Infrastructure.Qa;

public sealed class PortalAuthCheckItem
{
    public string Policy { get; init; } = "";
    public string[] Roles { get; init; } = [];
    public string SampleRoute { get; init; } = "";
}

public sealed class PortalAuthVerificationReport
{
    public IReadOnlyList<PortalAuthCheckItem> Policies { get; init; } = [];
    public string HubPath { get; init; } = "/hubs/portal-notifications";
    public string HubAuthorization { get; init; } = AuthPolicies.PortalAccess;
}

public interface IPortalAuthVerificationService
{
    PortalAuthVerificationReport BuildReport();
}

public sealed class PortalAuthVerificationService : IPortalAuthVerificationService
{
    public PortalAuthVerificationReport BuildReport() => new()
    {
        HubPath = "/hubs/portal-notifications",
        HubAuthorization = AuthPolicies.PortalAccess,
        Policies =
        [
            new() { Policy = AuthPolicies.PortalAccess, Roles = [AuthRoles.Admin, AuthRoles.DataEntry, AuthRoles.University, AuthRoles.CRU], SampleRoute = "/portal/dashboard" },
            new() { Policy = AuthPolicies.AccountManagement, Roles = [AuthRoles.Admin, AuthRoles.AccountManager], SampleRoute = "/Account/Management" },
            new() { Policy = AuthPolicies.CompanyProfile, Roles = [AuthRoles.Company, AuthRoles.Admin, AuthRoles.AccountManager], SampleRoute = "/Company/Profile/Edit" }
        ]
    };
}
