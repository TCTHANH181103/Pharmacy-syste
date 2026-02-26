using ApplicationLayer.DTO;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ApplicationLayer.Services.Interfaces
{
    public interface IOrderService
    {
        Task<IEnumerable<OrderHistorySummaryDTO>> GetHistoryAsync(int userId, string? q, string sort = "date_desc", string? status = null);
        Task<OrderHistoryDetailDTO?> GetDetailAsync(int userId, int orderId);

        // Admin/Staff
        Task<IEnumerable<OrderAdminSummaryDTO>> AdminListAsync(string? status = null, string? q = null, string sort = "date_desc");
        Task<OrderAdminDetailDTO?> AdminDetailAsync(int orderId);
        Task<bool> UpdateStatusAsync(int orderId, string newStatus);

        Task<SalesReportDTO> GetSalesReportAsync(DateTime fromDate, DateTime toDate);
    }
}


