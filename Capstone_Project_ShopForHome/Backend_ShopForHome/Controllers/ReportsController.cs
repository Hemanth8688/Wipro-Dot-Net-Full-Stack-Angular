using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ShopForHome.Api.DTOs;
using ShopForHome.Api.Services;

namespace ShopForHome.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin")]
public class ReportsController : ControllerBase
{
    private readonly IReportService _svc;
    public ReportsController(IReportService svc) => _svc = svc;

    //Get the sales report
    [HttpPost("sales")]
    public async Task<IActionResult> Sales(SalesReportRequest req)
    {
        var (total, orders, items) = await _svc.SalesAsync(req.From, req.To);

        var response = new ReportResponseDtos
        {
            Total = total,
            Orders = orders,
            Items = items,
            From = req.From,
            To = req.To
        };

        return Ok(response);
    }
}
