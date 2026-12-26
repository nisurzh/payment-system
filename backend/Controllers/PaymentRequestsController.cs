using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using PaymentSystem.Models;
using PaymentSystem.Services;
namespace PaymentSystem.Controllers;

[ApiController]
[Authorize]
[Route("api/payment-requests")]
public sealed class PaymentRequestsController(PaymentService service, IWebHostEnvironment environment, ILogger<PaymentRequestsController> logger) : ControllerBase
{
    private int UserId => int.Parse(User.FindFirst("sub")!.Value);
    private IActionResult Run(string operation, int? id, Func<IActionResult> action)
    {
        try { return action(); }
        catch (PaymentException ex) { return Problem(statusCode: ex.Status, title: ex.Message); }
        catch (Exception ex)
        {
            logger.LogError("Operation={Operation}; paymentId={PaymentId}; errorType={ErrorType}", operation, id, ex.GetType().Name);
            return Problem(statusCode: 500, title: "Сервер не смог обработать запрос");
        }
    }
    [HttpGet]
    public IActionResult List() => Run("List", null, () => Ok(service.List(UserId)));
    [HttpGet("{id:int}")]
    public IActionResult Get(int id) => Run("Get", id, () => Ok(service.Get(id, UserId)));
    [HttpPost]
    [Authorize(Roles = "Manager")]
    public IActionResult Create(CreatePaymentDto body,
        [FromHeader(Name = "X-Debug-Failure")] bool debugFailure = false) => Run("Create", null, () =>
    {
        if (environment.IsDevelopment() && debugFailure) throw new InvalidOperationException("Development test");
        var item = service.Create(body, UserId);
        return CreatedAtAction(nameof(Get), new { id = item.Id }, item);
    });
    [HttpPatch("{id:int}/assignee")]
    [Authorize(Roles = "DepartmentHead")]
    public IActionResult Assign(int id, AssignPaymentDto body) =>
        Run("Assign", id, () => Ok(service.Assign(id, body.AssigneeUserId, UserId)));
    [HttpPatch("{id:int}/status")]
    [Authorize(Roles = "Director,DepartmentHead")]
    public IActionResult Status(int id, ChangeStatusDto body) =>
        Run("ChangeStatus", id, () => Ok(service.ChangeStatus(id, body.Status, UserId)));
    [HttpGet("/api/directors")]
    [Authorize(Roles = "DepartmentHead")]
    public IActionResult Directors() => Run("Directors", null, () => Ok(service.Directors()));
    [HttpGet("/api/counterparties")]
    public IActionResult Counterparties() => Run("Counterparties", null, () => Ok(service.Counterparties()));
}
