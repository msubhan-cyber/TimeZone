using TimeZone.Application.DTOs.Dashboard;
using TimeZone.Application.Interfaces.Services;

namespace TimeZone.Application.Services;

public class DashboardService : IDashboardService
{
    public Task<DashboardStatsDto> GetSummaryAsync()
        => throw new NotImplementedException();

    public Task<IReadOnlyList<LowStockDto>> GetLowStockAsync()
        => throw new NotImplementedException();

    public Task<SalesReportDto> GetSalesReportAsync(DateTime from, DateTime to)
        => throw new NotImplementedException();
}