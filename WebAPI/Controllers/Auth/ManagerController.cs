using Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = $"{UserRoles.Admin},{UserRoles.Manager}")]
public class ManagerController : ControllerBase
{
    [HttpGet]
    public IActionResult Get()
    {
        return Ok("Manager or Admin");
    }
}