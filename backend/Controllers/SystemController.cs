using Microsoft.AspNetCore.Mvc;
using PaymentSystem.Models;
using PaymentSystem.Services;
namespace PaymentSystem.Controllers;

[ApiController]
public sealed class SystemController(IApplicationInfoService infoService) : ControllerBase
{
    [HttpGet("/health")]
    public ContentResult Health() => Content("ok", "text/plain");

    [HttpGet("/info")]
    public ActionResult<ApplicationInfo> Info() => Ok(infoService.GetInfo());
}
