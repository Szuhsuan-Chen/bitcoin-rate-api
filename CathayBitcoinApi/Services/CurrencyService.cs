using CathayBitcoinApi.DTOs;
using CathayBitcoinApi.Models;
using CathayBitcoinApi.Repositories;

namespace CathayBitcoinApi.Services;

public class CurrencyService : ICurrencyService
{
    private readonly ICurrencyRepository _repository;

    public CurrencyService(ICurrencyRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<CurrencyResponseDto>> GetAllAsync()
    {
        var currencies = await _repository.GetAllAsync();
        return currencies.Select(ToDto);
    }

    public async Task<CurrencyResponseDto?> GetByIdAsync(int id)
    {
        var currency = await _repository.GetByIdAsync(id);
        return currency is null ? null : ToDto(currency);
    }

    public async Task<CurrencyResponseDto> CreateAsync(CurrencyCreateDto dto)
    {
        var currency = new Currency
        {
            Code = dto.Code.ToUpper(),
            ChineseName = dto.ChineseName,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };
        var created = await _repository.CreateAsync(currency);
        return ToDto(created);
    }

    public async Task<CurrencyResponseDto?> UpdateAsync(int id, CurrencyUpdateDto dto)
    {
        var currency = await _repository.GetByIdAsync(id);
        if (currency is null) return null;

        currency.ChineseName = dto.ChineseName;
        currency.UpdatedAt = DateTime.UtcNow;
        var updated = await _repository.UpdateAsync(currency);
        return ToDto(updated);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var currency = await _repository.GetByIdAsync(id);
        if (currency is null) return false;

        await _repository.DeleteAsync(currency);
        return true;
    }

    private static CurrencyResponseDto ToDto(Currency c) =>
        new(c.Id, c.Code, c.ChineseName, c.CreatedAt, c.UpdatedAt);
}
