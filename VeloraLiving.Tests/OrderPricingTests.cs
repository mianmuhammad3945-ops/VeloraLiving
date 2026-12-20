using VeloraLiving.Models;
using VeloraLiving.Services;
using VeloraLiving.Controllers;
using Xunit;

namespace VeloraLiving.Tests;

public class OrderPricingTests
{
    private readonly OrderPricingService _s = new();
    [Fact] public void Delivery_is_2500_below_free_threshold() => Assert.Equal(2500m, _s.DeliveryFee(50000m));
    [Fact] public void Delivery_is_free_at_100000() => Assert.Equal(0m, _s.DeliveryFee(100000m));
    [Fact] public void Total_adds_delivery() => Assert.Equal(52500m, _s.Total(50000m));
    [Fact] public void Cart_line_total() => Assert.Equal(57000m, _s.LineTotal(28500m, 2));
    [Theory][InlineData(5,5,true)][InlineData(5,6,false)][InlineData(5,0,false)]
    public void Stock_validation(int stock,int qty,bool expected) => Assert.Equal(expected,_s.HasEnoughStock(stock,qty));
    [Fact] public void Order_number_format() =>
        Assert.Equal("VL-20261219-ABCD1234", _s.GenerateOrderNumber(new DateTime(2026,12,19), "abcd1234ef"));
    [Fact] public void Negative_price_is_rejected() => Assert.Throws<ArgumentOutOfRangeException>(() => _s.LineTotal(-1,1));
    [Fact] public void Cancelling_twice_restores_stock_once()
    {
        var p = new Product { Name="Chair", Stock=3 };
        var o = new Order { Payment=new Payment(), Items=[new OrderItem{Product=p,Quantity=2}] };
        OrderStatusHelper.Cancel(o); OrderStatusHelper.Cancel(o);
        Assert.Equal(5,p.Stock); Assert.Equal(OrderStatus.Cancelled,o.Status);
        Assert.Equal(PaymentStatus.Cancelled,o.Payment!.Status);
    }
}
