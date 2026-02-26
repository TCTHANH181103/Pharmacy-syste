using ApplicationLayer.DTO;

namespace PharmacyProject.Models.ViewModels
{
    public class ReportAdminViewModel
    {
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }

        public SalesReportDTO? Report { get; set; }
    }
}
