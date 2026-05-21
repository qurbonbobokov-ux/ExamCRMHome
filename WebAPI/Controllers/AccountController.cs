namespace WebAPI.Controllers;

using System.Security.Claims;
using Application.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Application.Responce;


[ApiController]
[Route("api/[controller]")]
[Authorize]
public class AccountController : ControllerBase
{
    [HttpGet("me")]
    public IActionResult Me()
    {
        var response = ApiResponse<object>.Ok(new
        {
            UserId = User.FindFirstValue(ClaimTypes.NameIdentifier),
            FullName = User.FindFirstValue(ClaimTypes.Name),
            Email = User.FindFirstValue(ClaimTypes.Email),
            Role = User.FindFirstValue(ClaimTypes.Role)
        }, "Current user retrieved successfully.");

        return StatusCode(response.StatusCode, response);
    }
}
