namespace WebAPI.Controllers;

using Application.Interfaces;
using Application.Models;
using Application.DTOs;
using Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;



[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ClientsController(IClientService clientService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] PaginationParams pagination, [FromQuery] ClientFilter filter, CancellationToken cancellationToken)
    {
        var response = await clientService.GetPagedAsync(pagination, filter, cancellationToken);
        return StatusCode(response.StatusCode, response);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
    {
        var response = await clientService.GetByIdAsync(id, cancellationToken);
        return StatusCode(response.StatusCode, response);
    }

    [Authorize(Roles = $"{RoleConstants.Admin},{RoleConstants.Manager}")]
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateClientDto request, CancellationToken cancellationToken)
    {
        var response = await clientService.CreateAsync(request, cancellationToken);
        return StatusCode(response.StatusCode, response);
    }

    [Authorize(Roles = $"{RoleConstants.Admin},{RoleConstants.Manager}")]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateClientDto request, CancellationToken cancellationToken)
    {
        var response = await clientService.UpdateAsync(id, request, cancellationToken);
        return StatusCode(response.StatusCode, response);
    }

    [Authorize(Roles = $"{RoleConstants.Admin},{RoleConstants.Manager}")]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var response = await clientService.DeleteAsync(id, cancellationToken);
        return StatusCode(response.StatusCode, response);
    }
}
