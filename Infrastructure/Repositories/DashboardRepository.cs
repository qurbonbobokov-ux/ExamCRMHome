using Application.DTOs;
using Application.Interfaces;
using Domain.Entities;
using Domain.Enums;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class DashboardRepository(ApplicationDbContext context) : IDashboardRepository
{
    public async Task<DashboardStatsDto> GetStatsAsync(CancellationToken cancellationToken = default)
    {
        var clients = context.Set<Client>().Where(client => !client.IsDeleted);
        var projects = context.Set<HouseProject>().Where(project => !project.IsDeleted);
        var payments = context.Set<Payment>().Where(payment => !payment.IsDeleted);
        var stages = context.Set<ConstructionStage>().Where(stage => !stage.IsDeleted);
        var tasks = context.Set<TaskItem>().Where(task => !task.IsDeleted);
        var now = DateTime.UtcNow;
        var dueSoon = now.AddDays(7);

        return new DashboardStatsDto
        {
            TotalClients = await clients.CountAsync(cancellationToken),
            ActiveClients = await clients.CountAsync(
                client => client.Status == ClientStatus.Active || client.Status == ClientStatus.InProgress,
                cancellationToken),
            TotalProjects = await projects.CountAsync(cancellationToken),
            ActiveProjects = await projects.CountAsync(
                project =>
                    project.Status == HouseProjectStatus.Planning ||
                    project.Status == HouseProjectStatus.Designing ||
                    project.Status == HouseProjectStatus.Building ||
                    project.Status == HouseProjectStatus.Paused,
                cancellationToken),
            CompletedProjects = await projects.CountAsync(
                project => project.Status == HouseProjectStatus.Completed,
                cancellationToken),
            TotalEstimatedBudget = await projects.SumAsync(project => (decimal?)project.EstimatedBudget, cancellationToken) ?? 0m,
            TotalActualCost = await projects.SumAsync(project => (decimal?)project.ActualCost, cancellationToken) ?? 0m,
            TotalPaidPayments = await payments
                .Where(payment => payment.Status == PaymentStatus.Paid)
                .SumAsync(payment => (decimal?)payment.Amount, cancellationToken) ?? 0m,
            PendingPayments = await payments
                .Where(payment => payment.Status == PaymentStatus.Pending)
                .SumAsync(payment => (decimal?)payment.Amount, cancellationToken) ?? 0m,
            DelayedStagesCount = await stages.CountAsync(
                stage =>
                    stage.Status != ConstructionStageStatus.Completed &&
                    stage.EndDate.HasValue &&
                    stage.EndDate.Value < now,
                cancellationToken),
            TasksDueSoon = await tasks.CountAsync(
                task =>
                    task.Status != TaskItemStatus.Done &&
                    task.Status != TaskItemStatus.Cancelled &&
                    task.DueDate.HasValue &&
                    task.DueDate.Value >= now &&
                    task.DueDate.Value <= dueSoon,
                cancellationToken)
        };
    }
}
