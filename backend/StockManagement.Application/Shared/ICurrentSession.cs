namespace StockManagement.Application.Shared;

public interface ICurrentSession
{
    int? UserId { get; set; }
    string? Username { get; set; }
}
