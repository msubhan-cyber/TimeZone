
using TimeZone.Application.DTOs.Dashboard;

namespace TimeZone.Web.ViewModels.Admin;

public class DashboardViewModel
{
    public DashboardStatsDto Stats { get; set; } = null!;

    public IReadOnlyList<LowStockDto> LowStockProducts { get; set; }
        = Array.Empty<LowStockDto>();
}
