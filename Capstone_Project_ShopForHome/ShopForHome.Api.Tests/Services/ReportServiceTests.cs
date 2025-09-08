using Xunit;
using ShopForHome.Api.Services;
using ShopForHome.Api.Data;
using ShopForHome.Api.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading.Tasks;
using System.Collections.Generic;

public class ReportServiceTests
{
    private AppDbContext GetInMemoryDb()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new AppDbContext(options);
    }

    [Fact]
    public async Task SalesAsync_ShouldReturnCorrectTotals()
    {
        var db = GetInMemoryDb();
        var service = new ReportService(db);

        db.Orders.Add(new Order { Id = 1, PlacedAt = DateTime.UtcNow, Total = 100 });
        db.OrderItems.Add(new OrderItem { Id = 1, OrderId = 1, Quantity = 2 });
        db.SaveChanges();

        var (total, orders, items) = await service.SalesAsync(DateTime.UtcNow.AddDays(-1), DateTime.UtcNow.AddDays(1));

        Assert.Equal(100, total);
        Assert.Equal(1, orders);
        Assert.Equal(2, items);
    }

    [Fact]
    public async Task SalesAsync_EmptyDatabase_ShouldReturnZero()
    {
        var db = GetInMemoryDb();
        var service = new ReportService(db);

        var (total, orders, items) = await service.SalesAsync(DateTime.UtcNow.AddDays(-1), DateTime.UtcNow);

        Assert.Equal(0m, total);
        Assert.Equal(0, orders);
        Assert.Equal(0, items);
    }
}
