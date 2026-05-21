namespace Application.Services;

using Application.Kew;
using Application.Interfaces;
using Application.Models;
using Application.DTOs;
using Domain.Entities;
using Application.Responce;


public class DocumentService(
    IGenericRepository<Document> documentRepository,
    IHouseProjectRepository houseProjectRepository,
    IManagerRepository managerRepository,
    IUserContext userContext,
    ICacheService cacheService) : ServiceBase(userContext, cacheService), IDocumentService
{
    public async Task<ApiResponse<PagedResponse<DocumentDto>>> GetPagedAsync(PaginationParams pagination, CancellationToken cancellationToken = default)
    {
        var documents = await documentRepository.GetAllAsync(cancellationToken);
        var accessible = IsAdmin
            ? documents
            : await FilterAccessibleAsync(documents, x => x.HouseProjectId, houseProjectRepository, managerRepository, false, cancellationToken);

        IEnumerable<Document> query = accessible;
        if (!string.IsNullOrWhiteSpace(pagination.Search))
        {
            query = query.Where(x =>
                x.FileName.Contains(pagination.Search, StringComparison.OrdinalIgnoreCase) ||
                x.FilePath.Contains(pagination.Search, StringComparison.OrdinalIgnoreCase));
        }

        query = pagination.SortBy?.ToLowerInvariant() switch
        {
            "uploadedat" => pagination.IsDescending ? query.OrderByDescending(x => x.UploadedAt) : query.OrderBy(x => x.UploadedAt),
            _ => pagination.IsDescending ? query.OrderByDescending(x => x.CreatedAt) : query.OrderBy(x => x.CreatedAt)
        };

        var paged = ToPaged(query.Select(x => x.ToDto()), pagination);
        return ApiResponse<PagedResponse<DocumentDto>>.Ok(paged, "Documents retrieved successfully.");
    }

    public async Task<ApiResponse<DocumentDto>> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var entity = await documentRepository.GetByIdAsync(id, cancellationToken);
        if (entity is null)
        {
            return ApiResponse<DocumentDto>.Fail("Document not found.", 404);
        }

        if (!await CanAccessProjectAsync(entity.HouseProjectId, houseProjectRepository, managerRepository, false, cancellationToken))
        {
            return ApiResponse<DocumentDto>.Fail("Access denied.", 403);
        }

        return ApiResponse<DocumentDto>.Ok(entity.ToDto(), "Document retrieved successfully.");
    }

    public async Task<ApiResponse<DocumentDto>> CreateAsync(CreateDocumentDto request, CancellationToken cancellationToken = default)
    {
        if (!await CanAccessProjectAsync(request.HouseProjectId, houseProjectRepository, managerRepository, true, cancellationToken))
        {
            return ApiResponse<DocumentDto>.Fail("Access denied.", 403);
        }

        var entity = new Document
        {
            HouseProjectId = request.HouseProjectId,
            FileName = request.FileName,
            FilePath = request.FilePath,
            DocumentType = request.DocumentType,
            UploadedAt = request.UploadedAt
        };

        await documentRepository.AddAsync(entity, cancellationToken);
        await documentRepository.SaveChangesAsync(cancellationToken);
        await InvalidateProjectRelatedCachesAsync();

        return ApiResponse<DocumentDto>.Ok(entity.ToDto(), "Document created successfully.", 201);
    }

    public async Task<ApiResponse<DocumentDto>> UpdateAsync(int id, UpdateDocumentDto request, CancellationToken cancellationToken = default)
    {
        var entity = await documentRepository.GetByIdAsync(id, cancellationToken);
        if (entity is null)
        {
            return ApiResponse<DocumentDto>.Fail("Document not found.", 404);
        }

        if (!await CanAccessProjectAsync(entity.HouseProjectId, houseProjectRepository, managerRepository, true, cancellationToken))
        {
            return ApiResponse<DocumentDto>.Fail("Access denied.", 403);
        }

        entity.HouseProjectId = request.HouseProjectId;
        entity.FileName = request.FileName;
        entity.FilePath = request.FilePath;
        entity.DocumentType = request.DocumentType;
        entity.UploadedAt = request.UploadedAt;

        documentRepository.Update(entity);
        await documentRepository.SaveChangesAsync(cancellationToken);
        await InvalidateProjectRelatedCachesAsync();

        return ApiResponse<DocumentDto>.Ok(entity.ToDto(), "Document updated successfully.");
    }

    public async Task<ApiResponse<bool>> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var entity = await documentRepository.GetByIdAsync(id, cancellationToken);
        if (entity is null)
        {
            return ApiResponse<bool>.Fail("Document not found.", 404);
        }

        if (!await CanAccessProjectAsync(entity.HouseProjectId, houseProjectRepository, managerRepository, true, cancellationToken))
        {
            return ApiResponse<bool>.Fail("Access denied.", 403);
        }

        documentRepository.Delete(entity);
        await documentRepository.SaveChangesAsync(cancellationToken);
        await InvalidateProjectRelatedCachesAsync();

        return ApiResponse<bool>.Ok(true, "Document deleted successfully.");
    }
}
