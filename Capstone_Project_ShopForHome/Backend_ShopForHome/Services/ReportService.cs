using Microsoft.EntityFrameworkCore;
using ShopForHome.Api.Data;

namespace ShopForHome.Api.Services;

public class ReportService : IReportService
{
    private readonly AppDbContext _db;
    public ReportService(AppDbContext db) => _db = db;

    public async Task<(decimal totalSales, int orders, int items)> SalesAsync(DateTime from, DateTime to)
    {
        var orders = await _db.Orders
            .Where(o => o.PlacedAt >= from && o.PlacedAt <= to)
            .ToListAsync();

        var total = orders.Sum(o => o.Total);
        var count = orders.Count;
        var items = await _db.OrderItems
            .Where(oi => orders.Select(o => o.Id).Contains(oi.OrderId)).SumAsync(oi => (int?)oi.Quantity) ?? 0;

        return (total, count, items);
    }
}
