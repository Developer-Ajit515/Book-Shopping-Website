using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecomm_Project_1.Models.ViewModels
{
    public class MonthlySummaryViewModel
    {
        public string Month { get; set; }
        public List<OrderHeader> Orders { get; set; }
        public decimal Total { get; set; }

        // NEW
        public int WeeklyOrders { get; set; }
        public int MonthlyOrders { get; set; }
        public int YearlyOrders { get; set; }
    }

}
