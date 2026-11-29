using Lexlume.Domain.Enums;

namespace Lexlume.Application.Identity.Dtos;

public class AuthenticatedUserDto
{
    public long Id { get; set; }

    public string Username { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public eSystemRole RoleId { get; set; }
}