using CathayBitcoinApi.Models;

namespace CathayBitcoinApi.Repositories;

public interface ICurrencyRepository
{
    Task<IEnumerable<Currency>> GetAllAsync();
    Task<Currency?> GetByIdAsync(int id);
    Task<Currency?> GetByCodeAsync(string code);
    Task<Currency> CreateAsync(Currency currency);
    Task<Currency> UpdateAsync(Currency currency);
    Task DeleteAsync(Currency currency);
    Task<bool> ExistsAsync(string code);
}
