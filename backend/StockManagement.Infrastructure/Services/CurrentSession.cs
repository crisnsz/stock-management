using StockManagement.Application.Shared;

namespace StockManagement.Infrastructure.Services;

public class CurrentSession : ICurrentSession
{
    public int? UserId { get; set; }
    public string? Username { get; set; }
}
