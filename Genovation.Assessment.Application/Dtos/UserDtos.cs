using System;

namespace Genovation.Assessment.Application.Dtos
{
    public record UserDto(Guid Id, string Username, string Email, string Role, DateTime CreatedAt);
    public record UpdateUserDto(string Username, string Email, string? Role);
}

