using Ecomm_Project_1.Models;
using Ecomm_Project_1.Models.DTOs;

public class DashboardViewModel
{
    // summary counts
    public int TotalOrders { get; set; }
    public int PendingOrders { get; set; }
    public int ShippedOrders { get; set; }
    public int DeliveredOrders { get; set; }

    // small lists for server-rendered display
    public IEnumerable<OrderHeader> RecentOrders { get; set; }
    public IEnumerable<TopProductDto> TopProducts { get; set; }
    public IEnumerable<CustomerDto> NewCustomers { get; set; }
    public decimal? TotalRevenue { get; set; }
}





