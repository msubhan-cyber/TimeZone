using System;
using System.Collections.Generic;
using System.Text;

namespace TimeZone.Application.DTOs.Dashboard
{
    public record LowStockDto(int ProductId, string Name, string SKU, int StockQuantity, int Threshold);

}
