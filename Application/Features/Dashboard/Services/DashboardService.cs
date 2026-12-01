using Application.Abstractions.Data.Repositories;
using Application.Features.Orders;
using Application.Features.Payments;
using Domain.DI;
using Domain.Entities.Orders;
using Domain.Entities.Payments;
using MapsterMapper;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Dashboard;

public interface IDashboardService
{
    Task<DashboardSummary> GetSummaryAsync(CancellationToken ct = default);
}

[AutoRegister]
public sealed class DashboardService(
    IBaseRepository<Order> orderRepository,
    IBaseRepository<Payment> paymentRepository,
    IMapper mapper) : IDashboardService
{
    public const int RecentOrderCount = 10;
    public const int WeekLengthInDays = 7;
    public const int ChartLengthInDays = 14;

    public async Task<DashboardSummary> GetSummaryAsync(CancellationToken ct = default)
    {
        var todayStart = DateTime.UtcNow.Date;
        var weekStart = todayStart.AddDays(1 - WeekLengthInDays);
        var chartStart = todayStart.AddDays(1 - ChartLengthInDays);

        var allOrders = orderRepository.All();
        var statusCounts = await allOrders.CountByStatusAsync(ct);
        var toPackCount = statusCounts.GetValueOrDefault(OrderStatus.InProgress);
        var toDeliverCount = statusCounts.GetValueOrDefault(OrderStatus.ReadyForDelivery);
        var toCompleteCount = statusCounts.GetValueOrDefault(OrderStatus.Delivered);
        var toRefundCount = statusCounts.GetValueOrDefault(OrderStatus.RefundPending);

        var todayOrders = orderRepository.All(q => q.WherePlacedSince(todayStart));
        var todayOrderCount = await todayOrders.CountAsync(ct);
        var todayReceivedPesewas = await SumReceivedAsync(todayStart, ct);

        var weekOrders = orderRepository.All(q => q.WherePlacedSince(weekStart));
        var weekOrderCount = await weekOrders.CountAsync(ct);
        var weekReceivedPesewas = await SumReceivedAsync(weekStart, ct);

        var recentOrders = await orderRepository
            .All(q => q.IncludeCustomer().OrderByNewest().Take(RecentOrderCount))
            .ToListAsync(ct);
        var recentOrderDtos = mapper.Map<List<OrderDto>>(recentOrders);

        var chartPayments = paymentRepository.All(q => q.WhereSucceeded().WherePaidSince(chartStart));
        var totalsByDay = await chartPayments.SumByDayAsync(ct);
        var receivedPerDay = BuildDailySeries(chartStart, totalsByDay);

        return new DashboardSummary(
            toPackCount,
            toDeliverCount,
            toCompleteCount,
            toRefundCount,
            todayOrderCount,
            todayReceivedPesewas,
            weekOrderCount,
            weekReceivedPesewas,
            recentOrderDtos,
            receivedPerDay);
    }

    private async Task<long> SumReceivedAsync(DateTime since, CancellationToken ct)
    {
        var payments = paymentRepository.All(q => q.WhereSucceeded().WherePaidSince(since));
        return await payments.SumAsync(x => x.AmountPesewas, ct);
    }

    private static List<DailyAmount> BuildDailySeries(DateTime start, IReadOnlyDictionary<DateOnly, long> totalsByDay)
    {
        var firstDay = DateOnly.FromDateTime(start);
        var series = new List<DailyAmount>(ChartLengthInDays);

        for (var offset = 0; offset < ChartLengthInDays; offset++)
        {
            var day = firstDay.AddDays(offset);
            var pesewas = totalsByDay.GetValueOrDefault(day);
            series.Add(new DailyAmount(day, pesewas));
        }

        return series;
    }
}
