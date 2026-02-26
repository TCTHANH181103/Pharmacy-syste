using ApplicationLayer.DTO;
using ApplicationLayer.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace PharmacyProject.Controllers
{
    public class VoucherController : Controller
    {
        private readonly IVoucherService _voucherService;

        public VoucherController(IVoucherService voucherService)
        {
            _voucherService = voucherService;
        }

        // GET: Voucher
        [Authorize(Policy = "StaffOnly")]
        public async Task<IActionResult> Index(int page = 1, int pageSize = 10)
        {
            var model = await _voucherService.GetVouchersPagedAsync(page, pageSize);
            return View(model);
        }

        // GET: Voucher/Details/5
        [Authorize(Policy = "StaffOnly")]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var voucher = await _voucherService.GetVoucherByIdAsync(id.Value);
            if (voucher == null) return NotFound();

            return View(voucher);
        }

        // GET: Voucher/Create
        [Authorize(Policy = "StaffOnly")]
        public IActionResult Create()
        {
            return View(new VoucherDTO());
        }

        // POST: Voucher/Create
        [Authorize(Policy = "StaffOnly")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(VoucherDTO dto)
        {
            if (!ModelState.IsValid)
                return View(dto);

            try
            {
                await _voucherService.CreateVoucherAsync(dto);
                TempData["SuccessMessage"] = "Thêm voucher thành công!";
                return RedirectToAction(nameof(Index));
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(dto); // Giữ lại dữ liệu đã nhập
            }


        }

        // GET: Voucher/Edit/5
        [Authorize(Policy = "StaffOnly")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var dto = await _voucherService.GetVoucherByIdAsync(id.Value);
            if (dto == null) return NotFound();

            return View(dto);
        }

        // POST: Voucher/Edit/5
        [Authorize(Policy = "StaffOnly")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, VoucherDTO dto)
        {
            if (id != dto.VoucherId) return NotFound();

            if (!ModelState.IsValid)
                return View(dto);

            try
            {
                await _voucherService.UpdateVoucherAsync(dto);
                TempData["SuccessMessage"] = "Cập nhật voucher thành công!";
                return RedirectToAction(nameof(Index));
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(dto);
            }
        }

        // GET: Voucher/Delete/5
        [Authorize(Policy = "StaffOnly")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var dto = await _voucherService.GetVoucherByIdAsync(id.Value);
            if (dto == null) return NotFound();

            return View(dto);
        }

        // POST: Voucher/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Policy = "StaffOnly")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var ok = await _voucherService.DeleteVoucherAsync(id);
            TempData[ok ? "SuccessMessage" : "ErrorMessage"] =
                ok ? "Xóa voucher thành công!" : "Không thể xóa voucher!";
            return RedirectToAction(nameof(Index));
        }
    }
}
