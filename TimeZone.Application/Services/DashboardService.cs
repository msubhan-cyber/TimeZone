
using TimeZone.Application.DTOs.Catalog;
using TimeZone.Application.DTOs.Dashboard;
using TimeZone.Application.Interfaces.Services;
using TimeZone.Domain.Enums;

namespace TimeZone.Application.Services;

public class DashboardService : IDashboardService
{
    private readonly IProductService _productService;
    private readonly ICustomerService _customerService;
    private readonly IOrderService _orderService;
    private readonly IInventoryService _inventoryService;

    public DashboardService(
        IProductService productService,
        ICustomerService customerService,
        IOrderService orderService,
        IInventoryService inventoryService)
    {
        _productService = productService;
        _customerService = customerService;
        _orderService = orderService;
        _inventoryService = inventoryService;
    }

    public async Task<DashboardStatsDto> GetSummaryAsync()
    {
        var products = await _productService.SearchAsync(
            new ProductFilterDto
            {
                Page = 1,
                PageSize = 1,
                IncludeInactive = true
            });

        var customers = await _customerService.GetCustomersAsync(
            null, 1, 1);

        var orders = await _orderService.GetOrdersAsync(
            null, null, 1, 1);

        var pendingOrders = await _orderService.GetOrdersAsync(
            OrderStatus.Pending, null, 1, 1);

        var lowStock = await _inventoryService.GetLowStockAsync();

        var sales = await _orderService.GetSalesSummaryAsync(
            DateTime.MinValue,
            DateTime.Today.AddDays(1).AddTicks(-1));

        return new DashboardStatsDto(
            products.TotalCount,
            customers.TotalCount,
            orders.TotalCount,
            sales.TotalSales,
            pendingOrders.TotalCount,
            lowStock.Count);
    }

    public async Task<IReadOnlyList<LowStockDto>> GetLowStockAsync()
    {
        return await _inventoryService.GetLowStockAsync();
    }

    public async Task<SalesReportDto> GetSalesReportAsync(
        DateTime from,
        DateTime to)
    {
        return await _orderService.GetSalesSummaryAsync(from, to);
    }
}
