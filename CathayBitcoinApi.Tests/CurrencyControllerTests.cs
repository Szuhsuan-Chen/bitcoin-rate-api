using CathayBitcoinApi.Controllers;
using CathayBitcoinApi.DTOs;
using CathayBitcoinApi.Services;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace CathayBitcoinApi.Tests;

public class CurrencyControllerTests
{
    private readonly Mock<ICurrencyService> _serviceMock;
    private readonly CurrencyController _controller;

    public CurrencyControllerTests()
    {
        _serviceMock = new Mock<ICurrencyService>();
        _controller = new CurrencyController(_serviceMock.Object);
    }

    [Fact]
    public async Task GetAll_ReturnsOkWithData()
    {
        var list = new List<CurrencyResponseDto>
        {
            new(1, "EUR", "歐元", DateTime.UtcNow, DateTime.UtcNow),
            new(2, "USD", "美元", DateTime.UtcNow, DateTime.UtcNow)
        };
        _serviceMock.Setup(s => s.GetAllAsync()).ReturnsAsync(list);

        var result = await _controller.GetAll();

        var ok = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<ApiResponse<IEnumerable<CurrencyResponseDto>>>(ok.Value);
        Assert.True(response.Success);
        Assert.Equal(2, response.Data!.Count());
    }

    [Fact]
    public async Task GetById_WhenExists_ReturnsOk()
    {
        var dto = new CurrencyResponseDto(1, "USD", "美元", DateTime.UtcNow, DateTime.UtcNow);
        _serviceMock.Setup(s => s.GetByIdAsync(1)).ReturnsAsync(dto);

        var result = await _controller.GetById(1);

        var ok = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<ApiResponse<CurrencyResponseDto>>(ok.Value);
        Assert.True(response.Success);
        Assert.Equal("USD", response.Data!.Code);
    }

    [Fact]
    public async Task GetById_WhenNotExists_ReturnsNotFound()
    {
        _serviceMock.Setup(s => s.GetByIdAsync(99)).ReturnsAsync((CurrencyResponseDto?)null);

        var result = await _controller.GetById(99);

        Assert.IsType<NotFoundObjectResult>(result);
    }

    [Fact]
    public async Task Create_WithValidDto_ReturnsCreated()
    {
        var dto = new CurrencyCreateDto("TWD", "新台幣");
        var created = new CurrencyResponseDto(4, "TWD", "新台幣", DateTime.UtcNow, DateTime.UtcNow);
        _serviceMock.Setup(s => s.CreateAsync(dto)).ReturnsAsync(created);

        var result = await _controller.Create(dto);

        var createdResult = Assert.IsType<CreatedAtActionResult>(result);
        var response = Assert.IsType<ApiResponse<CurrencyResponseDto>>(createdResult.Value);
        Assert.True(response.Success);
        Assert.Equal("TWD", response.Data!.Code);
    }

    [Fact]
    public async Task Create_WithEmptyCode_ReturnsBadRequest()
    {
        var result = await _controller.Create(new CurrencyCreateDto("", "新台幣"));

        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact]
    public async Task Update_WhenExists_ReturnsOk()
    {
        var updated = new CurrencyResponseDto(1, "USD", "美金", DateTime.UtcNow, DateTime.UtcNow);
        _serviceMock.Setup(s => s.UpdateAsync(1, It.IsAny<CurrencyUpdateDto>())).ReturnsAsync(updated);

        var result = await _controller.Update(1, new CurrencyUpdateDto("美金"));

        var ok = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<ApiResponse<CurrencyResponseDto>>(ok.Value);
        Assert.Equal("美金", response.Data!.ChineseName);
    }

    [Fact]
    public async Task Update_WhenNotExists_ReturnsNotFound()
    {
        _serviceMock.Setup(s => s.UpdateAsync(99, It.IsAny<CurrencyUpdateDto>())).ReturnsAsync((CurrencyResponseDto?)null);

        var result = await _controller.Update(99, new CurrencyUpdateDto("測試"));

        Assert.IsType<NotFoundObjectResult>(result);
    }

    [Fact]
    public async Task Delete_WhenExists_ReturnsOk()
    {
        _serviceMock.Setup(s => s.DeleteAsync(1)).ReturnsAsync(true);

        var result = await _controller.Delete(1);

        Assert.IsType<OkObjectResult>(result);
    }

    [Fact]
    public async Task Delete_WhenNotExists_ReturnsNotFound()
    {
        _serviceMock.Setup(s => s.DeleteAsync(99)).ReturnsAsync(false);

        var result = await _controller.Delete(99);

        Assert.IsType<NotFoundObjectResult>(result);
    }
}
