using CathayBitcoinApi.DTOs;
using CathayBitcoinApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace CathayBitcoinApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class CurrencyController : ControllerBase
{
    private readonly ICurrencyService _service;

    public CurrencyController(ICurrencyService service)
    {
        _service = service;
    }

    /// <summary>查詢所有幣別（依幣別代碼排序）</summary>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<CurrencyResponseDto>>), 200)]
    public async Task<IActionResult> GetAll()
    {
        var data = await _service.GetAllAsync();
        return Ok(ApiResponse<IEnumerable<CurrencyResponseDto>>.Ok(data));
    }

    /// <summary>查詢單一幣別</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ApiResponse<CurrencyResponseDto>), 200)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> GetById(int id)
    {
        var data = await _service.GetByIdAsync(id);
        if (data is null)
            return NotFound(ApiResponse<CurrencyResponseDto>.Fail($"Currency with id {id} not found."));
        return Ok(ApiResponse<CurrencyResponseDto>.Ok(data));
    }

    /// <summary>新增幣別</summary>
    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<CurrencyResponseDto>), 201)]
    [ProducesResponseType(400)]
    public async Task<IActionResult> Create([FromBody] CurrencyCreateDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Code) || string.IsNullOrWhiteSpace(dto.ChineseName))
            return BadRequest(ApiResponse<CurrencyResponseDto>.Fail("Code and ChineseName are required."));

        var created = await _service.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = created.Id },
            ApiResponse<CurrencyResponseDto>.Ok(created, "Currency created successfully."));
    }

    /// <summary>修改幣別中文名稱</summary>
    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(ApiResponse<CurrencyResponseDto>), 200)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> Update(int id, [FromBody] CurrencyUpdateDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.ChineseName))
            return BadRequest(ApiResponse<CurrencyResponseDto>.Fail("ChineseName is required."));

        var updated = await _service.UpdateAsync(id, dto);
        if (updated is null)
            return NotFound(ApiResponse<CurrencyResponseDto>.Fail($"Currency with id {id} not found."));

        return Ok(ApiResponse<CurrencyResponseDto>.Ok(updated, "Currency updated successfully."));
    }

    /// <summary>刪除幣別</summary>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(typeof(ApiResponse<object>), 200)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _service.DeleteAsync(id);
        if (!deleted)
            return NotFound(ApiResponse<object>.Fail($"Currency with id {id} not found."));

        return Ok(ApiResponse<string>.Ok(string.Empty, "Currency deleted successfully."));
    }
}
