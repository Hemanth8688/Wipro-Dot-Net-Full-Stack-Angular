using ShopForHome.Api.Models;

namespace ShopForHome.Api.Services;

public interface IReportService
{
    Task<(decimal totalSales, int orders, int items)> SalesAsync(DateTime from, DateTime to);
}
