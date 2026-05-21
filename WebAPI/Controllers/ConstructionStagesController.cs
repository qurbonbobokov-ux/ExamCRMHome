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
public class ConstructionStagesController(IConstructionStageService constructionStageService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] PaginationParams pagination, CancellationToken cancellationToken)
    {
        var response = await constructionStageService.GetPagedAsync(pagination, cancellationToken);
        return StatusCode(response.StatusCode, response);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
    {
        var response = await constructionStageService.GetByIdAsync(id, cancellationToken);
        return StatusCode(response.StatusCode, response);
    }

    [Authorize(Roles = $"{RoleConstants.Admin},{RoleConstants.Manager}")]
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateConstructionStageDto request, CancellationToken cancellationToken)
    {
        var response = await constructionStageService.CreateAsync(request, cancellationToken);
        return StatusCode(response.StatusCode, response);
    }

    [Authorize(Roles = $"{RoleConstants.Admin},{RoleConstants.Manager}")]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateConstructionStageDto request, CancellationToken cancellationToken)
    {
        var response = await constructionStageService.UpdateAsync(id, request, cancellationToken);
        return StatusCode(response.StatusCode, response);
    }

    [Authorize(Roles = $"{RoleConstants.Admin},{RoleConstants.Manager}")]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var response = await constructionStageService.DeleteAsync(id, cancellationToken);
        return StatusCode(response.StatusCode, response);
    }
}
