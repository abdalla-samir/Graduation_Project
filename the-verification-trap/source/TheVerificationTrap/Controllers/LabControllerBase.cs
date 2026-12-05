using Microsoft.AspNetCore.Mvc;
using TheVerificationTrap.Data;
using TheVerificationTrap.Models;
using TheVerificationTrap.Services;

namespace TheVerificationTrap.Controllers;

public abstract class LabControllerBase : ControllerBase
{
    protected LabDataStore Store => HttpContext.RequestServices.GetRequiredService<LabDataStore>();
    protected User? Me => HttpContext.Items["lab.user"] as User;
    protected LabSession? Session => HttpContext.Items["lab.session"] as LabSession;
    protected string SessionId => Session?.SessionId ?? "";
    protected bool IsAdmin => Me?.Role == "Admin";
    protected static string AccountStatus(User u) => u.IsEmailVerified ? "Active" : "PendingVerification";
}
