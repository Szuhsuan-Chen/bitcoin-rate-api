using System.Net;
using System.Text;
using System.Text.Json;
using CathayBitcoinApi.DTOs;
using CathayBitcoinApi.Models;
using CathayBitcoinApi.Repositories;
using CathayBitcoinApi.Services;
using Microsoft.Extensions.Logging;
using Moq;
using Moq.Protected;

namespace CathayBitcoinApi.Tests;

public class CoindeskServiceTests
{
    private readonly Mock<ICurrencyRepository> _repoMock;
    private readonly Mock<ILogger<CoindeskService>> _loggerMock;

    public CoindeskServiceTests()
    {
        _repoMock = new Mock<ICurrencyRepository>();
        _loggerMock = new Mock<ILogger<CoindeskService>>();
    }

    private CoindeskService CreateService(HttpClient httpClient) =>
        new(httpClient, _repoMock.Object, _loggerMock.Object);

    private static HttpClient CreateMockHttpClient(string json, HttpStatusCode statusCode = HttpStatusCode.OK)
    {
        var handlerMock = new Mock<HttpMessageHandler>();
        handlerMock.Protected()
            .Setup<Task<HttpResponseMessage>>("SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(new HttpResponseMessage
            {
                StatusCode = statusCode,
                Content = new StringContent(json, Encoding.UTF8, "application/json")
            });
        return new HttpClient(handlerMock.Object);
    }

    [Fact]
    public async Task GetRawAsync_WhenApiSucceeds_ReturnsData()
    {
        var raw = new CoindeskRawDto
        {
            Time = new CoindeskTimeDto { Updated = "Aug 3, 2022 20:25:00 UTC", UpdatedISO = "2022-08-03T20:25:00+00:00", UpdatedUk = "" },
            ChartName = "Bitcoin",
            Bpi = new Dictionary<string, BpiItemDto>
            {
                ["USD"] = new() { Code = "USD", Rate = "23,342.0112", RateFloat = 23342.0112m }
            }
        };
        var json = JsonSerializer.Serialize(raw);
        var service = CreateService(CreateMockHttpClient(json));

        var result = await service.GetRawAsync();

        Assert.Equal("Bitcoin", result.ChartName);
        Assert.True(result.Bpi.ContainsKey("USD"));
    }

    [Fact]
    public async Task GetRawAsync_WhenApiFails_ReturnsMockData()
    {
        var service = CreateService(CreateMockHttpClient("{}", HttpStatusCode.InternalServerError));

        var result = await service.GetRawAsync();

        Assert.Equal("Bitcoin", result.ChartName);
        Assert.True(result.Bpi.ContainsKey("USD"));
        Assert.True(result.Bpi.ContainsKey("GBP"));
        Assert.True(result.Bpi.ContainsKey("EUR"));
    }

    [Fact]
    public async Task GetTransformedAsync_ReturnsFormattedTimeAndChineseNames()
    {
        var currencies = new List<Currency>
        {
            new() { Id = 1, Code = "USD", ChineseName = "美元", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
            new() { Id = 2, Code = "GBP", ChineseName = "英鎊", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
            new() { Id = 3, Code = "EUR", ChineseName = "歐元", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow }
        };
        _repoMock.Setup(r => r.GetAllAsync()).ReturnsAsync(currencies);

        var service = CreateService(CreateMockHttpClient("{}", HttpStatusCode.InternalServerError));

        var result = await service.GetTransformedAsync();

        Assert.Equal("2022/08/03 20:25:00", result.UpdatedTime);
        Assert.Equal(3, result.Currencies.Count);

        var sorted = result.Currencies.OrderBy(c => c.Code).ToList();
        Assert.Equal("EUR", sorted[0].Code);
        Assert.Equal("歐元", sorted[0].ChineseName);
        Assert.Equal("GBP", sorted[1].Code);
        Assert.Equal("英鎊", sorted[1].ChineseName);
        Assert.Equal("USD", sorted[2].Code);
        Assert.Equal("美元", sorted[2].ChineseName);
    }

    [Fact]
    public async Task GetTransformedAsync_CurrenciesSortedByCode()
    {
        _repoMock.Setup(r => r.GetAllAsync()).ReturnsAsync(new List<Currency>());
        var service = CreateService(CreateMockHttpClient("{}", HttpStatusCode.InternalServerError));

        var result = await service.GetTransformedAsync();

        var codes = result.Currencies.Select(c => c.Code).ToList();
        Assert.Equal(codes.OrderBy(c => c).ToList(), codes);
    }
}
