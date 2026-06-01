using CathayBitcoinApi.Data;
using CathayBitcoinApi.Models;
using Microsoft.EntityFrameworkCore;

namespace CathayBitcoinApi.Repositories;

public class CurrencyRepository : ICurrencyRepository
{
    private readonly AppDbContext _context;

    public CurrencyRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Currency>> GetAllAsync() =>
        await _context.Currencies.OrderBy(c => c.Code).ToListAsync();

    public async Task<Currency?> GetByIdAsync(int id) =>
        await _context.Currencies.FindAsync(id);

    public async Task<Currency?> GetByCodeAsync(string code) =>
        await _context.Currencies.FirstOrDefaultAsync(c => c.Code == code.ToUpper());

    public async Task<Currency> CreateAsync(Currency currency)
    {
        _context.Currencies.Add(currency);
        await _context.SaveChangesAsync();
        return currency;
    }

    public async Task<Currency> UpdateAsync(Currency currency)
    {
        _context.Currencies.Update(currency);
        await _context.SaveChangesAsync();
        return currency;
    }

    public async Task DeleteAsync(Currency currency)
    {
        _context.Currencies.Remove(currency);
        await _context.SaveChangesAsync();
    }

    public async Task<bool> ExistsAsync(string code) =>
        await _context.Currencies.AnyAsync(c => c.Code == code.ToUpper());
}
