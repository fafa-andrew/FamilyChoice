using Application.Features.Dashboard;
using Application.Tests.Helpers;
using AwesomeAssertions;
using Domain.Entities.Orders;
using Domain.Entities.Payments;

namespace Application.Tests.Features.Dashboard;

public class DashboardServiceTests
{
    private static readonly DateTime Now = DateTime.UtcNow;

    private static DashboardService CreateSut(Order[] orders, params Payment[] payments)
    {
        var orderRepository = RepositoryMocks.For(orders);
        var paymentRepository = RepositoryMocks.For(payments);

        return new DashboardService(orderRepository.Object, paymentRepository.Object, TestMapper.Create());
    }

    private static Order OrderPlaced(int id, DateTime placedOn, params OrderStatusTrigger[] triggers)
    {
        var order = TestEntities.CreateOrder(id: id);
        order.SetCreatedOn(placedOn);

        var customer = TestEntities.CreateCustomer();
        var customerProperty = typeof(Order).GetProperty(nameof(Order.Customer));
        customerProperty!.SetValue(order, customer);

        var stateMachine = new OrderStateMachine(order);
        foreach (var trigger in triggers)
            stateMachine.Fire(trigger);

        return order;
    }

    private static Payment PaymentFor(Order order, int id, DateTime paidOn, bool refunded = false)
    {
        var payment = Payment.Create(order, PaymentMethod.MobileMoney, $"MOMO-REF-{id}", MomoNetwork.MTN, "0244123456").WithId(id);
        payment.SetCreatedOn(paidOn);

        if (refunded) payment.MarkRefunded();

        return payment;
    }

    [Fact]
    public async Task GetSummaryAsync_OrdersInEachStatus_CountsWhatNeedsAction()
    {
        Order[] orders =
        [
            OrderPlaced(1, Now),
            OrderPlaced(2, Now),
            OrderPlaced(3, Now, OrderStatusTrigger.MarkReady),
            OrderPlaced(4, Now, OrderStatusTrigger.MarkReady, OrderStatusTrigger.Deliver),
            OrderPlaced(5, Now, OrderStatusTrigger.Cancel),
            OrderPlaced(6, Now, OrderStatusTrigger.MarkReady, OrderStatusTrigger.Deliver, OrderStatusTrigger.Complete)
        ];

        var summary = await CreateSut(orders).GetSummaryAsync();

        summary.ToPackCount.Should().Be(2);
        summary.ToDeliverCount.Should().Be(1);
        summary.ToCompleteCount.Should().Be(1);
        summary.ToRefundCount.Should().Be(1);
    }

    [Fact]
    public async Task GetSummaryAsync_OrdersAndPaymentsAcrossDays_SplitsTodayAndWeek()
    {
        var today = OrderPlaced(1, Now);
        var threeDaysAgo = OrderPlaced(2, Now.AddDays(-3));
        var tenDaysAgo = OrderPlaced(3, Now.AddDays(-10));
        var refundedToday = OrderPlaced(4, Now);

        var summary = await CreateSut(
            [today, threeDaysAgo, tenDaysAgo, refundedToday],
            PaymentFor(today, 90, Now),
            PaymentFor(threeDaysAgo, 91, Now.AddDays(-3)),
            PaymentFor(tenDaysAgo, 92, Now.AddDays(-10)),
            PaymentFor(refundedToday, 93, Now, refunded: true)).GetSummaryAsync();

        summary.TodayOrderCount.Should().Be(2);
        summary.WeekOrderCount.Should().Be(3);
        summary.TodayReceivedPesewas.Should().Be(today.TotalPesewas);
        summary.WeekReceivedPesewas.Should().Be(today.TotalPesewas + threeDaysAgo.TotalPesewas);
    }

    [Fact]
    public async Task GetSummaryAsync_MoreThanTenOrders_ReturnsTheTenNewestFirst()
    {
        var orders = Enumerable.Range(1, 12)
            .Select(x => OrderPlaced(x, Now.AddMinutes(-x)))
            .ToArray();

        var summary = await CreateSut(orders).GetSummaryAsync();

        var recentIds = summary.RecentOrders.Select(x => x.Id).ToList();
        recentIds.Should().Equal(Enumerable.Range(1, DashboardService.RecentOrderCount));
    }

    [Fact]
    public async Task GetSummaryAsync_PaymentsOverTheLastFortnight_FillsEveryDayWithItsTotal()
    {
        var today = OrderPlaced(1, Now);
        var threeDaysAgo = OrderPlaced(2, Now.AddDays(-3));
        var twentyDaysAgo = OrderPlaced(3, Now.AddDays(-20));
        var refundedToday = OrderPlaced(4, Now);

        var summary = await CreateSut(
            [today, threeDaysAgo, twentyDaysAgo, refundedToday],
            PaymentFor(today, 90, Now),
            PaymentFor(threeDaysAgo, 91, Now.AddDays(-3)),
            PaymentFor(twentyDaysAgo, 92, Now.AddDays(-20)),
            PaymentFor(refundedToday, 93, Now, refunded: true)).GetSummaryAsync();

        var todayDate = DateOnly.FromDateTime(Now);
        var threeDaysAgoDate = todayDate.AddDays(-3);
        var series = summary.ReceivedPerDay;

        series.Should().HaveCount(DashboardService.ChartLengthInDays);
        series[0].Day.Should().Be(todayDate.AddDays(1 - DashboardService.ChartLengthInDays));
        series[^1].Day.Should().Be(todayDate);
        series[^1].Pesewas.Should().Be(today.TotalPesewas);
        series.Single(x => x.Day == threeDaysAgoDate).Pesewas.Should().Be(threeDaysAgo.TotalPesewas);
        series.Where(x => x.Day != todayDate && x.Day != threeDaysAgoDate).Should().OnlyContain(x => x.Pesewas == 0);
    }
}
