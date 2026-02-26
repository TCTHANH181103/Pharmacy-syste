using ApplicationLayer.DTO;
using ApplicationLayer.Services.Interfaces;
using AutoMapper;
using DomainLayer.Entities;
using Infrastructure.Repositories.Interfaces;

namespace ApplicationLayer.Services.Implementations;

public class BannerService : IBannerService
{
    private readonly IBannerRepository _repository;
    private readonly IMapper _mapper;

    public BannerService(IBannerRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<IEnumerable<BannerDTO>> GetAllAsync()
    {
        var entities = await _repository.GetAllAsync();
        return _mapper.Map<IEnumerable<BannerDTO>>(entities);
    }

    public async Task<BannerDTO?> GetByIdAsync(int id)
    {
        var entity = await _repository.GetByIdAsync(id);
        return _mapper.Map<BannerDTO?>(entity);
    }

    public async Task<BannerDTO> CreateAsync(BannerDTO dto)
    {
        if (dto.EndDate.HasValue && dto.StartDate.HasValue && dto.EndDate < dto.StartDate)
        {
            throw new ArgumentException("Ngày kết thúc không được trước ngày bắt đầu.");
        }

        var entity = _mapper.Map<Banner>(dto);
        entity.StartDate ??= dto.StartDate ?? DateTime.Today;
        entity.IsActive = dto.IsActive;
        entity.CreatedAt ??= DateTime.Now;
        var created = await _repository.AddAsync(entity);
        return _mapper.Map<BannerDTO>(created);
    }

    public async Task<BannerDTO> UpdateAsync(BannerDTO dto)
    {
        if (dto.EndDate.HasValue && dto.StartDate.HasValue && dto.EndDate < dto.StartDate)
        {
            throw new ArgumentException("Ngày kết thúc không được trước ngày bắt đầu.");
        }

        var existing = await _repository.GetByIdAsync(dto.BannerId);
        if (existing is null)
        {
            throw new InvalidOperationException("Banner không tồn tại.");
        }

        existing.Title = dto.Title;
        existing.Position = dto.Position;
        existing.IsActive = dto.IsActive;
        existing.StartDate = dto.StartDate;
        existing.EndDate = dto.EndDate;
        if (!string.IsNullOrWhiteSpace(dto.ImageUrl))
        {
            existing.ImageUrl = dto.ImageUrl;
        }

        if (!string.IsNullOrWhiteSpace(dto.RedirectUrl))
        {
            existing.RedirectUrl = dto.RedirectUrl;
        }

        var updated = await _repository.UpdateAsync(existing);
        return _mapper.Map<BannerDTO>(updated);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var entity = await _repository.GetByIdAsync(id);
        if (entity is null)
        {
            return false;
        }

        await _repository.DeleteAsync(entity);
        return true;
    }

    public async Task<IEnumerable<BannerDTO>> GetActiveBannersByPositionAsync(string positionPrefix)
    {
        var entities = await _repository.GetActiveBannersByPositionAsync(positionPrefix);
        return _mapper.Map<IEnumerable<BannerDTO>>(entities);
    }
}
