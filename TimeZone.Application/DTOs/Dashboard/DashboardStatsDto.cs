using System;
using System.Collections.Generic;
using System.Text;

namespace TimeZone.Application.DTOs.Dashboard
{
    public record DashboardStatsDto(int TotalProducts, int TotalCustomers, int TotalOrders,
    decimal TotalSales, int PendingOrders, int LowStockCount);
}
