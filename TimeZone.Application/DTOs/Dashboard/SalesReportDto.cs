using System;
using System.Collections.Generic;
using System.Text;

namespace TimeZone.Application.DTOs.Dashboard
{
    public record SalesReportDto(DateTime From, DateTime To, int OrderCount,
     decimal TotalSales, decimal AverageOrderValue);
}
