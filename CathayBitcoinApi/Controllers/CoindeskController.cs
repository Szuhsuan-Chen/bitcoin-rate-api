using CathayBitcoinApi.DTOs;
using CathayBitcoinApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace CathayBitcoinApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class CoindeskController : ControllerBase
{
    private readonly ICoindeskService _service;

    public CoindeskController(ICoindeskService service)
    {
        _service = service;
    }

    /// <summary>呼叫 CoinDesk API 並回傳原始資料</summary>
    [HttpGet("raw")]
    [ProducesResponseType(typeof(ApiResponse<CoindeskRawDto>), 200)]
    public async Task<IActionResult> GetRaw()
    {
        var data = await _service.GetRawAsync();
        return Ok(ApiResponse<CoindeskRawDto>.Ok(data));
    }

    /// <summary>呼叫 CoinDesk API 並轉換格式（含幣別中文名稱、格式化時間）</summary>
    [HttpGet("transformed")]
    [ProducesResponseType(typeof(ApiResponse<CoindeskTransformedDto>), 200)]
    public async Task<IActionResult> GetTransformed()
    {
        var data = await _service.GetTransformedAsync();
        return Ok(ApiResponse<CoindeskTransformedDto>.Ok(data));
    }
}
