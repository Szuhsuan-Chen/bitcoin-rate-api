using System.Text.Json.Serialization;

namespace CathayBitcoinApi.DTOs;

public class CoindeskRawDto
{
    [JsonPropertyName("time")]
    public CoindeskTimeDto Time { get; set; } = new();

    [JsonPropertyName("disclaimer")]
    public string Disclaimer { get; set; } = string.Empty;

    [JsonPropertyName("chartName")]
    public string ChartName { get; set; } = string.Empty;

    [JsonPropertyName("bpi")]
    public Dictionary<string, BpiItemDto> Bpi { get; set; } = new();
}

public class CoindeskTimeDto
{
    [JsonPropertyName("updated")]
    public string Updated { get; set; } = string.Empty;

    [JsonPropertyName("updatedISO")]
    public string UpdatedISO { get; set; } = string.Empty;

    [JsonPropertyName("updateduk")]
    public string UpdatedUk { get; set; } = string.Empty;
}

public class BpiItemDto
{
    [JsonPropertyName("code")]
    public string Code { get; set; } = string.Empty;

    [JsonPropertyName("symbol")]
    public string Symbol { get; set; } = string.Empty;

    [JsonPropertyName("rate")]
    public string Rate { get; set; } = string.Empty;

    [JsonPropertyName("description")]
    public string Description { get; set; } = string.Empty;

    [JsonPropertyName("rate_float")]
    public decimal RateFloat { get; set; }
}

public class CoindeskTransformedDto
{
    public string UpdatedTime { get; set; } = string.Empty;
    public List<CurrencyRateDto> Currencies { get; set; } = new();
}

public class CurrencyRateDto
{
    public string Code { get; set; } = string.Empty;
    public string ChineseName { get; set; } = string.Empty;
    public string Rate { get; set; } = string.Empty;
}
