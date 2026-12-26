using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using PaymentSystem.Auth;
using PaymentSystem.Data;
using PaymentSystem.Models;
namespace PaymentSystem.Controllers;
[ApiController]
[Route("api/auth")]
public sealed class AuthController(AppDbContext db, IPasswordHasher<AppUser> hasher, TokenService tokens) : ControllerBase
{
    [HttpPost("login")]
    public IActionResult Login(LoginDto body)
    {
        var user = db.Users.SingleOrDefault(u => u.Login == body.Login);
        if (user?.PasswordHash == null) return Problem(statusCode: 401, title: "Неверный логин или пароль");
        var result = hasher.VerifyHashedPassword(user, user.PasswordHash, body.Password);
        if (result == PasswordVerificationResult.Failed) return Problem(statusCode: 401, title: "Неверный логин или пароль");
        if (result == PasswordVerificationResult.SuccessRehashNeeded) { user.PasswordHash = hasher.HashPassword(user, body.Password); db.SaveChanges(); }
        return Ok(new { token = tokens.Issue(user), id = user.Id, name = user.Name, role = user.Role });
    }
}
public sealed class LoginDto
{
    [Required, StringLength(100)] public string Login { get; set; } = "";
    [Required, StringLength(200)] public string Password { get; set; } = "";
}
