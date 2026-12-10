using System;
using System.Collections.Generic;
using System.Text;
using TimeZone.Application.DTOs.Dashboard;

namespace TimeZone.Application.Interfaces.Services
{
    public interface IDashboardService
    {
        Task<DashboardStatsDto> GetSummaryAsync();
        Task<IReadOnlyList<LowStockDto>> GetLowStockAsync();
        Task<SalesReportDto> GetSalesReportAsync(DateTime from, DateTime to);
    }
}
