namespace StockManagement.Application.Users;

public record UserDto(
    int Id,
    string Dni,
    string Username,
    string FirstName,
    string LastName,
    string FullName,
    int Status,
    string StatusName,
    DateTime CreatedAt,
    DateTime? UpdatedAt);

public record UpsertUserRequest(
    string Dni,
    string Username,
    string FirstName,
    string LastName,
    string Password,
    int Status);
