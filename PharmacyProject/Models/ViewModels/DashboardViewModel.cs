using System;
using System.Collections.Generic;

namespace PharmacyProject.Models.ViewModels
{
    public class DashboardViewModel
    {
        public int ProductsCount { get; set; }
        public int UsersCount { get; set; }
        public int OrdersCount { get; set; }
        public decimal Revenue { get; set; }

        public List<RecentOrderVM> RecentOrders { get; set; } = new();

        public class RecentOrderVM
        {
            public int OrderId { get; set; }
            public string Customer { get; set; } = string.Empty;
            public DateTime OrderDate { get; set; }
            public decimal Total { get; set; }
            public string Status { get; set; } = string.Empty;
        }
    }
}