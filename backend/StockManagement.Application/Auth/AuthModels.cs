namespace StockManagement.Application.Auth;

public record LoginRequest(string Username, string Password);

public record LoginResponse(
    int Id,
    string Username,
    string FullName,
    string Dni,
    string Status);
