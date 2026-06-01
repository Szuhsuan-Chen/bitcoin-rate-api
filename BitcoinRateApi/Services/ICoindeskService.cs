using BitcoinRateApi.DTOs;

namespace BitcoinRateApi.Services;

public interface ICoindeskService
{
    Task<CoindeskRawDto> GetRawAsync();
    Task<CoindeskTransformedDto> GetTransformedAsync();
}
