using ApplicationLayer.DTO;

namespace ApplicationLayer.Services.Interfaces
{
    public interface IVoucherService
    {
        Task<List<VoucherDTO>> GetAllVouchersAsync();
        Task<PagedResult<VoucherDTO>> GetVouchersPagedAsync(int page, int size);
        Task<VoucherDTO?> GetVoucherByIdAsync(int id);
        Task<VoucherDTO> CreateVoucherAsync(VoucherDTO dto);
        Task<VoucherDTO> UpdateVoucherAsync(VoucherDTO dto);
        Task<bool> DeleteVoucherAsync(int id);

        Task<VoucherDTO?> ValidateByCodeAsync(string code, DateTime? now = null);
    }
}
