using ApplicationLayer.DTO;
using ApplicationLayer.Services.Interfaces;
using AutoMapper;
using DomainLayer.Entities;
using Infrastructure.Repositories.Interfaces;

namespace ApplicationLayer.Services.Implementations
{
    public class VoucherService : IVoucherService
    {
        private readonly IVoucherRepository _voucherRepo;
        private readonly IMapper _mapper;

        public VoucherService(IVoucherRepository voucherRepo, IMapper mapper)
        {
            _voucherRepo = voucherRepo;
            _mapper = mapper;
        }

        public async Task<List<VoucherDTO>> GetAllVouchersAsync()
        {
            var entities = await _voucherRepo.GetAllAsync();
            return _mapper.Map<List<VoucherDTO>>(entities);
        }

        public async Task<PagedResult<VoucherDTO>> GetVouchersPagedAsync(int page, int size)
        {
            var (items, total) = await _voucherRepo.GetVouchersPagedCoreAsync(page, size);
            return new PagedResult<VoucherDTO>
            {
                Items = _mapper.Map<List<VoucherDTO>>(items),
                TotalItems = total,
                PageNumber = Math.Max(1, page),
                PageSize = size <= 0 ? 10 : size
            };
        }

        public async Task<VoucherDTO?> GetVoucherByIdAsync(int id)
        {
            var entity = await _voucherRepo.GetByIdAsync(id);
            return _mapper.Map<VoucherDTO?>(entity);
        }

        public async Task<VoucherDTO> CreateVoucherAsync(VoucherDTO dto)
        {
            // Kiểm tra trùng mã voucher
            var existing = await _voucherRepo.GetByConditionAsync(v => v.VoucherCode == dto.VoucherCode);
            if (existing != null)
            {
                throw new InvalidOperationException("Voucher đã tồn tại");
            }

            // Kiểm tra ngày hợp lệ
            if (dto.StartDate.HasValue && dto.EndDate.HasValue && dto.StartDate > dto.EndDate)
            {
                throw new InvalidOperationException("StartDate phải bé hơn EndDate");
            }

            var entity = _mapper.Map<Voucher>(dto);

            // Convert DateTime? → DateOnly?
            entity.StartDate = dto.StartDate.HasValue
                ? DateOnly.FromDateTime(dto.StartDate.Value)
                : null;
            entity.EndDate = dto.EndDate.HasValue
                ? DateOnly.FromDateTime(dto.EndDate.Value)
                : null;

            var created = await _voucherRepo.AddAsync(entity);
            return _mapper.Map<VoucherDTO>(created);
        }


        public async Task<VoucherDTO> UpdateVoucherAsync(VoucherDTO dto)
        {
            // Kiểm tra trùng mã voucher (trừ chính nó)
            var existing = await _voucherRepo.GetByConditionAsync(v =>
                v.VoucherCode == dto.VoucherCode && v.VoucherId != dto.VoucherId);

            if (existing != null)
            {
                throw new InvalidOperationException("Voucher đã tồn tại");
            }

            // Kiểm tra ngày hợp lệ
            if (dto.StartDate.HasValue && dto.EndDate.HasValue && dto.StartDate > dto.EndDate)
            {
                throw new InvalidOperationException("StartDate phải bé hơn EndDate");
            }

            var entity = _mapper.Map<Voucher>(dto);

            // Convert DateTime? → DateOnly?
            entity.StartDate = dto.StartDate.HasValue
                ? DateOnly.FromDateTime(dto.StartDate.Value)
                : null;
            entity.EndDate = dto.EndDate.HasValue
                ? DateOnly.FromDateTime(dto.EndDate.Value)
                : null;

            var updated = await _voucherRepo.UpdateAsync(entity);
            return _mapper.Map<VoucherDTO>(updated);
        }



        public async Task<bool> DeleteVoucherAsync(int id)
        {
            var entity = await _voucherRepo.GetByIdAsync(id);
            if (entity == null) return false;
            await _voucherRepo.DeleteAsync(entity);
            return true;
        }

        public async Task<VoucherDTO?> ValidateByCodeAsync(string code, DateTime? now = null)
        {
            if (string.IsNullOrWhiteSpace(code)) return null;

            var entity = await _voucherRepo.GetByConditionAsync(v => v.VoucherCode == code);
            if (entity == null) return null;

            var today = (now ?? DateTime.UtcNow).Date;

            // Điều kiện hợp lệ: đang active + (nằm trong khoảng ngày nếu có)
            var startOk = !entity.StartDate.HasValue || entity.StartDate!.Value.ToDateTime(TimeOnly.MinValue).Date <= today;
            var endOk = !entity.EndDate.HasValue || entity.EndDate!.Value.ToDateTime(TimeOnly.MinValue).Date >= today;

            if ((entity.IsActive ?? false) && startOk && endOk)
                return _mapper.Map<VoucherDTO>(entity);

            return null;
        }


    }
}
