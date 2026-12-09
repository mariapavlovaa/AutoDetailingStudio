using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;

namespace AutoDetailingStudio.Web.Controllers;

public abstract class BaseController : Controller
{
    protected string? GetUserId =>
        User.FindFirstValue(ClaimTypes.NameIdentifier);

    protected string? GetUserEmail =>
        User.FindFirstValue(ClaimTypes.Email);

    protected bool IsUserAuthenticated
        => User.Identity?.IsAuthenticated ?? false;

    protected bool IsAdmin =>
        User.IsInRole("Admin");

}