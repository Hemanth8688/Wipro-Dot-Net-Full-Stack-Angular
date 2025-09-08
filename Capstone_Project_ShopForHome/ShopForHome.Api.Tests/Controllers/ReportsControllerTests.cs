using Xunit;
using Moq;
using Microsoft.AspNetCore.Mvc;
using ShopForHome.Api.Controllers;
using ShopForHome.Api.Services;
using ShopForHome.Api.DTOs;
using System;
using System.Threading.Tasks;

public class ReportsControllerTests
{
    private readonly Mock<IReportService> _mockService;
    private readonly ReportsController _controller;

    public ReportsControllerTests()
    {
        _mockService = new Mock<IReportService>();
        _controller = new ReportsController(_mockService.Object);
    }

    [Fact]
    public async Task Sales_ShouldReturnReport()
    {
        // Arrange
        _mockService.Setup(s => s.SalesAsync(It.IsAny<DateTime>(), It.IsAny<DateTime>()))
            .ReturnsAsync((100m, 2, 5));

        var req = new SalesReportRequest(DateTime.UtcNow.AddDays(-1), DateTime.UtcNow);

        // Act
        var result = await _controller.Sales(req);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var data = Assert.IsType<ReportResponseDtos>(okResult.Value);
        Assert.Equal(100m, data.Total);
        Assert.Equal(2, data.Orders);
        Assert.Equal(5, data.Items);
    }

    [Fact]
    public async Task Sales_EmptyData_ShouldReturnZeros()
    {
        // Arrange
        _mockService.Setup(s => s.SalesAsync(It.IsAny<DateTime>(), It.IsAny<DateTime>()))
            .ReturnsAsync((0m, 0, 0));

        var req = new SalesReportRequest(DateTime.UtcNow.AddDays(-1), DateTime.UtcNow);

        // Act
        var result = await _controller.Sales(req);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var data = Assert.IsType<ReportResponseDtos>(okResult.Value);
        Assert.Equal(0m, data.Total);
        Assert.Equal(0, data.Orders);
        Assert.Equal(0, data.Items);
    }
}
