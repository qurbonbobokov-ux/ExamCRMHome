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
public class DocumentsController(IDocumentService documentService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] PaginationParams pagination, CancellationToken cancellationToken)
    {
        var response = await documentService.GetPagedAsync(pagination, cancellationToken);
        return StatusCode(response.StatusCode, response);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
    {
        var response = await documentService.GetByIdAsync(id, cancellationToken);
        return StatusCode(response.StatusCode, response);
    }

    [Authorize(Roles = $"{RoleConstants.Admin},{RoleConstants.Manager}")]
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateDocumentDto request, CancellationToken cancellationToken)
    {
        var response = await documentService.CreateAsync(request, cancellationToken);
        return StatusCode(response.StatusCode, response);
    }

    [Authorize(Roles = $"{RoleConstants.Admin},{RoleConstants.Manager}")]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateDocumentDto request, CancellationToken cancellationToken)
    {
        var response = await documentService.UpdateAsync(id, request, cancellationToken);
        return StatusCode(response.StatusCode, response);
    }

    [Authorize(Roles = $"{RoleConstants.Admin},{RoleConstants.Manager}")]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var response = await documentService.DeleteAsync(id, cancellationToken);
        return StatusCode(response.StatusCode, response);
    }
}
