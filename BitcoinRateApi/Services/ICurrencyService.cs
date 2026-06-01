using BitcoinRateApi.DTOs;

namespace BitcoinRateApi.Services;

public interface ICurrencyService
{
    Task<IEnumerable<CurrencyResponseDto>> GetAllAsync();
    Task<CurrencyResponseDto?> GetByIdAsync(int id);
    Task<CurrencyResponseDto> CreateAsync(CurrencyCreateDto dto);
    Task<CurrencyResponseDto?> UpdateAsync(int id, CurrencyUpdateDto dto);
    Task<bool> DeleteAsync(int id);
}
