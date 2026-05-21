using Application.Kew;
using Application.Interfaces;
using Application.Models;
using Application.DTOs;
using Domain.Entities;

using Application.Responce;
namespace Application.Services;

public class PaymentService(
    IPaymentRepository paymentRepository,
    IHouseProjectRepository houseProjectRepository,
    IManagerRepository managerRepository,
    IUserContext userContext,
    ICacheService cacheService) : ServiceBase(userContext, cacheService), IPaymentService
{
    public async Task<ApiResponse<PagedResponse<PaymentDto>>> GetPagedAsync(
        PaginationParams pagination,
        PaymentFilter filter,
        CancellationToken cancellationToken = default)
    {
        var managerRestriction = IsManager ? await GetCurrentManagerIdAsync(managerRepository, cancellationToken) : null;
        var userRestriction = IsUser ? UserContext.Email : null;
        var payments = await paymentRepository.GetPagedAsync(pagination, filter, managerRestriction, userRestriction, cancellationToken);
        return ApiResponse<PagedResponse<PaymentDto>>.Ok(ToPaged(payments, x => x.ToDto()), "Payments retrieved successfully.");
    }

    public async Task<ApiResponse<PaymentDto>> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var payment = await paymentRepository.GetByIdAsync(id, cancellationToken);
        if (payment is null)
        {
            return ApiResponse<PaymentDto>.Fail("Payment not found.", 404);
        }

        if (!await CanAccessProjectAsync(payment.HouseProjectId, houseProjectRepository, managerRepository, false, cancellationToken))
        {
            return ApiResponse<PaymentDto>.Fail("Access denied.", 403);
        }

        return ApiResponse<PaymentDto>.Ok(payment.ToDto(), "Payment retrieved successfully.");
    }

    public async Task<ApiResponse<PaymentDto>> CreateAsync(CreatePaymentDto request, CancellationToken cancellationToken = default)
    {
        if (!await CanAccessProjectAsync(request.HouseProjectId, houseProjectRepository, managerRepository, true, cancellationToken))
        {
            return ApiResponse<PaymentDto>.Fail("Access denied.", 403);
        }

        var entity = new Payment
        {
            HouseProjectId = request.HouseProjectId,
            Amount = request.Amount,
            PaymentDate = request.PaymentDate,
            PaymentMethod = request.PaymentMethod,
            Status = request.Status,
            Comment = request.Comment
        };

        await paymentRepository.AddAsync(entity, cancellationToken);
        await paymentRepository.SaveChangesAsync(cancellationToken);
        await InvalidateProjectRelatedCachesAsync();

        return ApiResponse<PaymentDto>.Ok(entity.ToDto(), "Payment created successfully.", 201);
    }

    public async Task<ApiResponse<PaymentDto>> UpdateAsync(int id, UpdatePaymentDto request, CancellationToken cancellationToken = default)
    {
        var entity = await paymentRepository.GetByIdAsync(id, cancellationToken);
        if (entity is null)
        {
            return ApiResponse<PaymentDto>.Fail("Payment not found.", 404);
        }

        if (!await CanAccessProjectAsync(entity.HouseProjectId, houseProjectRepository, managerRepository, true, cancellationToken))
        {
            return ApiResponse<PaymentDto>.Fail("Access denied.", 403);
        }

        entity.HouseProjectId = request.HouseProjectId;
        entity.Amount = request.Amount;
        entity.PaymentDate = request.PaymentDate;
        entity.PaymentMethod = request.PaymentMethod;
        entity.Status = request.Status;
        entity.Comment = request.Comment;

        paymentRepository.Update(entity);
        await paymentRepository.SaveChangesAsync(cancellationToken);
        await InvalidateProjectRelatedCachesAsync();

        return ApiResponse<PaymentDto>.Ok(entity.ToDto(), "Payment updated successfully.");
    }

    public async Task<ApiResponse<bool>> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var entity = await paymentRepository.GetByIdAsync(id, cancellationToken);
        if (entity is null)
        {
            return ApiResponse<bool>.Fail("Payment not found.", 404);
        }

        if (!await CanAccessProjectAsync(entity.HouseProjectId, houseProjectRepository, managerRepository, true, cancellationToken))
        {
            return ApiResponse<bool>.Fail("Access denied.", 403);
        }

        paymentRepository.Delete(entity);
        await paymentRepository.SaveChangesAsync(cancellationToken);
        await InvalidateProjectRelatedCachesAsync();

        return ApiResponse<bool>.Ok(true, "Payment deleted successfully.");
    }
}
