using System.Globalization;
using System.Text.Json;
using CathayBitcoinApi.DTOs;
using CathayBitcoinApi.Repositories;

namespace CathayBitcoinApi.Services;

public class CoindeskService : ICoindeskService
{
    private readonly HttpClient _httpClient;
    private readonly ICurrencyRepository _currencyRepository;
    private readonly ILogger<CoindeskService> _logger;

    private static readonly CoindeskRawDto MockData = new()
    {
        Time = new CoindeskTimeDto
        {
            Updated = "Aug 3, 2022 20:25:00 UTC",
            UpdatedISO = "2022-08-03T20:25:00+00:00",
            UpdatedUk = "Aug 3, 2022 at 21:25 BST"
        },
        Disclaimer = "This data was produced from the CoinDesk Bitcoin Price Index (USD).",
        ChartName = "Bitcoin",
        Bpi = new Dictionary<string, BpiItemDto>
        {
            ["USD"] = new() { Code = "USD", Symbol = "$", Rate = "23,342.0112", Description = "US Dollar", RateFloat = 23342.0112m },
            ["GBP"] = new() { Code = "GBP", Symbol = "£", Rate = "19,504.3978", Description = "British Pound Sterling", RateFloat = 19504.3978m },
            ["EUR"] = new() { Code = "EUR", Symbol = "€", Rate = "22,738.5269", Description = "Euro", RateFloat = 22738.5269m }
        }
    };

    public CoindeskService(HttpClient httpClient, ICurrencyRepository currencyRepository, ILogger<CoindeskService> logger)
    {
        _httpClient = httpClient;
        _currencyRepository = currencyRepository;
        _logger = logger;
    }

    public async Task<CoindeskRawDto> GetRawAsync()
    {
        try
        {
            var response = await _httpClient.GetAsync("https://api.coindesk.com/v1/bpi/currentprice.json");
            response.EnsureSuccessStatusCode();
            var json = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<CoindeskRawDto>(json) ?? MockData;
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "CoinDesk API call failed, using mock data");
            return MockData;
        }
    }

    public async Task<CoindeskTransformedDto> GetTransformedAsync()
    {
        var raw = await GetRawAsync();
        var currencies = (await _currencyRepository.GetAllAsync()).ToDictionary(c => c.Code, c => c.ChineseName);

        var updatedTime = ParseUpdatedTime(raw.Time.UpdatedISO);

        var currencyRates = raw.Bpi.Values
            .OrderBy(b => b.Code)
            .Select(b => new CurrencyRateDto
            {
                Code = b.Code,
                ChineseName = currencies.TryGetValue(b.Code, out var name) ? name : string.Empty,
                Rate = b.Rate
            })
            .ToList();

        return new CoindeskTransformedDto
        {
            UpdatedTime = updatedTime,
            Currencies = currencyRates
        };
    }

    private static string ParseUpdatedTime(string updatedISO)
    {
        if (DateTimeOffset.TryParse(updatedISO, out var dto))
            return dto.UtcDateTime.ToString("yyyy/MM/dd HH:mm:ss");

        return DateTime.UtcNow.ToString("yyyy/MM/dd HH:mm:ss");
    }
}
