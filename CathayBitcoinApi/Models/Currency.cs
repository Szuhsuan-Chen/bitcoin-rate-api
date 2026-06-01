namespace CathayBitcoinApi.Models;

public class Currency
{
    public int Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string ChineseName { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}
