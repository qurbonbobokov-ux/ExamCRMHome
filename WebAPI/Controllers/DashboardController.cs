using Application.Interfaces;
using Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[ApiController]
[Route("api/dashboard")]
[Authorize(Roles = $"{RoleConstants.Admin},{RoleConstants.Manager}")]
public class DashboardController(IDashboardService dashboardService) : ControllerBase
{
    [HttpGet("stats")]
    public async Task<IActionResult> GetStats(CancellationToken cancellationToken)
    {
        var response = await dashboardService.GetStatsAsync(cancellationToken);
        return StatusCode(response.StatusCode, response);
    }
}