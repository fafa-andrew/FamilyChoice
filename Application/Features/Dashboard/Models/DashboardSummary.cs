using Application.Features.Orders;

namespace Application.Features.Dashboard;

public sealed record DashboardSummary(
    int ToPackCount,
    int ToDeliverCount,
    int ToCompleteCount,
    int ToRefundCount,
    int TodayOrderCount,
    long TodayReceivedPesewas,
    int WeekOrderCount,
    long WeekReceivedPesewas,
    IReadOnlyList<OrderDto> RecentOrders,
    IReadOnlyList<DailyAmount> ReceivedPerDay);
