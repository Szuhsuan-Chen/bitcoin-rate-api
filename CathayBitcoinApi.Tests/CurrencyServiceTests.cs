using CathayBitcoinApi.DTOs;
using CathayBitcoinApi.Models;
using CathayBitcoinApi.Repositories;
using CathayBitcoinApi.Services;
using Moq;

namespace CathayBitcoinApi.Tests;

public class CurrencyServiceTests
{
    private readonly Mock<ICurrencyRepository> _repoMock;
    private readonly CurrencyService _service;

    public CurrencyServiceTests()
    {
        _repoMock = new Mock<ICurrencyRepository>();
        _service = new CurrencyService(_repoMock.Object);
    }

    [Fact]
    public async Task GetAllAsync_ReturnsAllCurrenciesSortedByCode()
    {
        var currencies = new List<Currency>
        {
            new() { Id = 1, Code = "EUR", ChineseName = "歐元", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
            new() { Id = 2, Code = "GBP", ChineseName = "英鎊", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
            new() { Id = 3, Code = "USD", ChineseName = "美元", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow }
        };
        _repoMock.Setup(r => r.GetAllAsync()).ReturnsAsync(currencies);

        var result = (await _service.GetAllAsync()).ToList();

        Assert.Equal(3, result.Count);
        Assert.Equal("EUR", result[0].Code);
        Assert.Equal("GBP", result[1].Code);
        Assert.Equal("USD", result[2].Code);
    }

    [Fact]
    public async Task GetByIdAsync_WhenExists_ReturnsCurrency()
    {
        var currency = new Currency { Id = 1, Code = "USD", ChineseName = "美元", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow };
        _repoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(currency);

        var result = await _service.GetByIdAsync(1);

        Assert.NotNull(result);
        Assert.Equal("USD", result.Code);
        Assert.Equal("美元", result.ChineseName);
    }

    [Fact]
    public async Task GetByIdAsync_WhenNotExists_ReturnsNull()
    {
        _repoMock.Setup(r => r.GetByIdAsync(99)).ReturnsAsync((Currency?)null);

        var result = await _service.GetByIdAsync(99);

        Assert.Null(result);
    }

    [Fact]
    public async Task CreateAsync_CreatesAndReturnsCurrency()
    {
        var dto = new CurrencyCreateDto("twd", "新台幣");
        _repoMock.Setup(r => r.CreateAsync(It.IsAny<Currency>()))
            .ReturnsAsync((Currency c) => { c.Id = 4; return c; });

        var result = await _service.CreateAsync(dto);

        Assert.Equal(4, result.Id);
        Assert.Equal("TWD", result.Code);
        Assert.Equal("新台幣", result.ChineseName);
        _repoMock.Verify(r => r.CreateAsync(It.Is<Currency>(c => c.Code == "TWD")), Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_WhenExists_UpdatesChineseName()
    {
        var existing = new Currency { Id = 1, Code = "USD", ChineseName = "美元", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow };
        _repoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(existing);
        _repoMock.Setup(r => r.UpdateAsync(It.IsAny<Currency>()))
            .ReturnsAsync((Currency c) => c);

        var result = await _service.UpdateAsync(1, new CurrencyUpdateDto("美金"));

        Assert.NotNull(result);
        Assert.Equal("美金", result.ChineseName);
    }

    [Fact]
    public async Task UpdateAsync_WhenNotExists_ReturnsNull()
    {
        _repoMock.Setup(r => r.GetByIdAsync(99)).ReturnsAsync((Currency?)null);

        var result = await _service.UpdateAsync(99, new CurrencyUpdateDto("美金"));

        Assert.Null(result);
    }

    [Fact]
    public async Task DeleteAsync_WhenExists_ReturnsTrue()
    {
        var currency = new Currency { Id = 1, Code = "USD", ChineseName = "美元", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow };
        _repoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(currency);
        _repoMock.Setup(r => r.DeleteAsync(currency)).Returns(Task.CompletedTask);

        var result = await _service.DeleteAsync(1);

        Assert.True(result);
        _repoMock.Verify(r => r.DeleteAsync(currency), Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_WhenNotExists_ReturnsFalse()
    {
        _repoMock.Setup(r => r.GetByIdAsync(99)).ReturnsAsync((Currency?)null);

        var result = await _service.DeleteAsync(99);

        Assert.False(result);
    }
}
