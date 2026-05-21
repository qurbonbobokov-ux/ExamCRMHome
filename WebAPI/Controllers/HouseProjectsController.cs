using Application.Interfaces;
using Application.Models;
using Application.DTOs;
using Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class HouseProjectsController(IHouseProjectService houseProjectService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] PaginationParams pagination, [FromQuery] HouseProjectFilter filter, CancellationToken cancellationToken)
    {
        var response = await houseProjectService.GetPagedAsync(pagination, filter, cancellationToken);
        return StatusCode(response.StatusCode, response);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
    {
        var response = await houseProjectService.GetByIdAsync(id, cancellationToken);
        return StatusCode(response.StatusCode, response);
    }

    [Authorize(Roles = $"{RoleConstants.Admin},{RoleConstants.Manager}")]
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateHouseProjectDto request, CancellationToken cancellationToken)
    {
        var response = await houseProjectService.CreateAsync(request, cancellationToken);
        return StatusCode(response.StatusCode, response);
    }

    [Authorize(Roles = $"{RoleConstants.Admin},{RoleConstants.Manager}")]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateHouseProjectDto request, CancellationToken cancellationToken)
    {
        var response = await houseProjectService.UpdateAsync(id, request, cancellationToken);
        return StatusCode(response.StatusCode, response);
    }

    [Authorize(Roles = $"{RoleConstants.Admin},{RoleConstants.Manager}")]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var response = await houseProjectService.DeleteAsync(id, cancellationToken);
        return StatusCode(response.StatusCode, response);
    }
}
