using ApplicationLayer.Services.Interfaces;
using ClosedXML.Excel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PharmacyProject.Models.ViewModels;

namespace PharmacyProject.Controllers
{
    public class ReportAdminController : Controller
    {
        private readonly IOrderService _orderService;
        public ReportAdminController(IOrderService orderService)
        {
            _orderService = orderService;
        }
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> Index(DateTime? fromDate, DateTime? toDate)
        {
            // mặc định: 7 ngày gần nhất
            var to = (toDate ?? DateTime.Today);
            var from = (fromDate ?? to.AddDays(-7));

            var report = await _orderService.GetSalesReportAsync(from, to);

            var vm = new ReportAdminViewModel
            {
                FromDate = from,
                ToDate = to,
                Report = report
            };

            return View(vm);
        }

        [HttpGet]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> Export(DateTime fromDate, DateTime toDate)
        {
            var report = await _orderService.GetSalesReportAsync(fromDate, toDate);

            using var wb = new ClosedXML.Excel.XLWorkbook();
            var ws = wb.AddWorksheet("Báo cáo");

            // ==== HEADER CHUNG ====
            ws.Cell(1, 1).Value = "BÁO CÁO DOANH THU";
            ws.Range(1, 1, 1, 10).Merge();
            ws.Range(1, 1, 1, 10).Style
                .Font.SetBold().Font.SetFontSize(18)
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);

            ws.Cell(2, 1).Value = $"Từ ngày: {report.FromDate:dd/MM/yyyy}";
            ws.Cell(3, 1).Value = $"Đến ngày: {report.ToDate:dd/MM/yyyy}";
            //ws.Range(2, 1, 3, 10).Merge();
            ws.Range(2, 1, 3, 10).Style
                .Font.SetItalic()
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left);

            // ==== HEADER BẢNG ====
            int headerRow = 5;
            ws.Cell(headerRow, 1).Value = "Mã đơn";
            ws.Cell(headerRow, 2).Value = "Ngày";
            ws.Cell(headerRow, 3).Value = "Khách hàng";
            ws.Cell(headerRow, 4).Value = "Voucher";
            ws.Cell(headerRow, 5).Value = "% KM";
            ws.Cell(headerRow, 6).Value = "Doanh thu gộp";
            ws.Cell(headerRow, 7).Value = "Giảm giá";
            ws.Cell(headerRow, 8).Value = "Doanh thu sau giảm";
            ws.Cell(headerRow, 9).Value = "Giá vốn";
            ws.Cell(headerRow, 10).Value = "Lợi nhuận";

            var headerRange = ws.Range(headerRow, 1, headerRow, 10);
            headerRange.Style
                .Font.SetBold().Font.SetFontColor(XLColor.White)
                .Fill.SetBackgroundColor(XLColor.FromHtml("#2563EB")) // xanh dương
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center);

            int row = headerRow + 1;

            // ==== DỮ LIỆU ĐƠN HÀNG ====
            foreach (var o in report.Orders)
            {
                ws.Cell(row, 1).Value = o.OrderId;

                ws.Cell(row, 2).Value = o.OrderDate;
                ws.Cell(row, 2).Style.DateFormat.Format = "dd/MM/yyyy";

                ws.Cell(row, 3).Value = o.CustomerName;
                ws.Cell(row, 4).Value = o.VoucherCode;
                ws.Cell(row, 5).Value = o.VoucherPercent;

                ws.Cell(row, 6).Value = o.GrossRevenue;
                ws.Cell(row, 7).Value = o.DiscountAmount;
                ws.Cell(row, 8).Value = o.Revenue;
                ws.Cell(row, 9).Value = o.Cost;
                ws.Cell(row, 10).Value = o.Profit;

                row++;
            }

            int dataEndRow = row - 1;

            // ==== DÒNG TỔNG ====
            row++; // cách 1 dòng
            int totalRow = row;

            ws.Cell(totalRow, 5).Value = "TỔNG";
            ws.Cell(totalRow, 5).Style.Alignment
                .SetHorizontal(XLAlignmentHorizontalValues.Right)
                .Font.SetBold();

            ws.Cell(totalRow, 6).Value = report.TotalGross;
            ws.Cell(totalRow, 7).Value = report.TotalDiscount;
            ws.Cell(totalRow, 8).Value = report.TotalRevenue;
            ws.Cell(totalRow, 9).Value = report.TotalCost;
            ws.Cell(totalRow, 10).Value = report.TotalProfit;

            var totalRange = ws.Range(totalRow, 1, totalRow, 10);
            totalRange.Style
                .Font.SetBold()
                .Fill.SetBackgroundColor(XLColor.FromHtml("#FEF3C7")); // vàng nhạt

            // ==== KẺ VIỀN TOÀN BỘ BẢNG (HEADER + DATA + TOTAL) ====
            var tableRange = ws.Range(headerRow, 1, totalRow, 10);
            tableRange.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
            tableRange.Style.Border.InsideBorder = XLBorderStyleValues.Thin;

            // ==== FORMAT SỐ CHO CỘT TIỀN ====
            // cột 6 -> 10 cho tất cả các dòng từ headerRow+1 đến totalRow
            var moneyRange = ws.Range(headerRow + 1, 6, totalRow, 10);
            moneyRange.Style.NumberFormat.Format = "#,##0";

            // Cột %KM
            ws.Range(headerRow + 1, 5, totalRow, 5)
              .Style.NumberFormat.Format = "0.##";

            // Freeze hàng header
            ws.SheetView.FreezeRows(headerRow);

            // Auto width
            ws.Columns().AdjustToContents();

            using var stream = new MemoryStream();
            wb.SaveAs(stream);
            var content = stream.ToArray();

            var fileName = $"BaoCao_{report.FromDate:yyyyMMdd}_{report.ToDate:yyyyMMdd}.xlsx";
            return File(content,
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                fileName);
        }

    }
}
