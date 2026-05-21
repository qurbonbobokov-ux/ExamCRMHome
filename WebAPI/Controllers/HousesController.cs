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
public class HousesController(IHouseService houseService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] PaginationParams pagination, CancellationToken cancellationToken)
    {
        var response = await houseService.GetPagedAsync(pagination, cancellationToken);
        return StatusCode(response.StatusCode, response);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
    {
        var response = await houseService.GetByIdAsync(id, cancellationToken);
        return StatusCode(response.StatusCode, response);
    }

    [Authorize(Roles = $"{RoleConstants.Admin},{RoleConstants.Manager}")]
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateHouseDto request, CancellationToken cancellationToken)
    {
        var response = await houseService.CreateAsync(request, cancellationToken);
        return StatusCode(response.StatusCode, response);
    }

    [Authorize(Roles = $"{RoleConstants.Admin},{RoleConstants.Manager}")]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateHouseDto request, CancellationToken cancellationToken)
    {
        var response = await houseService.UpdateAsync(id, request, cancellationToken);
        return StatusCode(response.StatusCode, response);
    }

    [Authorize(Roles = $"{RoleConstants.Admin},{RoleConstants.Manager}")]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var response = await houseService.DeleteAsync(id, cancellationToken);
        return StatusCode(response.StatusCode, response);
    }
}
