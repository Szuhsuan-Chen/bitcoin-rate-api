using CathayBitcoinApi.DTOs;

namespace CathayBitcoinApi.Services;

public interface ICoindeskService
{
    Task<CoindeskRawDto> GetRawAsync();
    Task<CoindeskTransformedDto> GetTransformedAsync();
}
