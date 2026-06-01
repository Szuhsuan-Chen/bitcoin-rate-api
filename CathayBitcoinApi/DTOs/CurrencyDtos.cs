namespace CathayBitcoinApi.DTOs;

public record CurrencyCreateDto(string Code, string ChineseName);

public record CurrencyUpdateDto(string ChineseName);

public record CurrencyResponseDto(int Id, string Code, string ChineseName, DateTime CreatedAt, DateTime UpdatedAt);
