using Lexlume.Application.Identity.Dtos;

namespace Lexlume.Application.Identity.Interfaces;

public interface ICookieService
{
    Task SignInAsync(AuthenticatedUserDto user);

    Task SignOutAsync();
}