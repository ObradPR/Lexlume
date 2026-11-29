using Lexlume.Application.BusinessLogic.Users.Commands;
using Lexlume.Application.Dtos.Users;
using Lexlume.Domain.Common;
using Lexlume.Web.Api.Controllers._Base;
using Lexlume.Web.Api.ReinforcedTypings.Generator;
using MediatR;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using System.Security.Claims;

namespace Lexlume.Web.Api.Controllers;

public class AuthController(IMediator mediator) : BaseController(mediator)
{
    [HttpPost]
    [AngularMethod(typeof(BaseResponseWrapper))]
    public async Task<IActionResult> Registration([FromBody] RegistrationDto data)
    {
        var result = await Mediator.Send(new RegistrationCommand(data));

        var user = result.Data;

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Name, user.Username),
            new(ClaimTypes.Email, user.Email)
        };

        claims.AddRange(new Claim(ClaimTypes.Role, user.RoleId.ToString()));

        var identity = new ClaimsIdentity(
            claims,
            CookieAuthenticationDefaults.AuthenticationScheme);

        var principal = new ClaimsPrincipal(identity);

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            principal,
            new AuthenticationProperties
            {
                IsPersistent = true,
                AllowRefresh = true
            });

        return Result(new());
    }

    [HttpPost]
    [AngularMethod(typeof(BaseResponseWrapper))]
    public async Task<IActionResult> Login([FromBody] LoginDto data)
    {
        var result = await Mediator.Send(new LoginCommand(data));

        var user = result.Data;

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Name, user.Username),
            new(ClaimTypes.Email, user.Email)
        };

        claims.AddRange(new Claim(ClaimTypes.Role, user.RoleId.ToString()));

        var identity = new ClaimsIdentity(
            claims,
            CookieAuthenticationDefaults.AuthenticationScheme);

        var principal = new ClaimsPrincipal(identity);

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            principal,
            new AuthenticationProperties
            {
                IsPersistent = true,
                AllowRefresh = true
            });

        return Result(new());
    }

    [HttpPost]
    [AngularMethod(typeof(BaseResponseWrapper))]
    [Authorize]
    public async Task<IActionResult> LogOut()
    {
        await HttpContext.SignOutAsync(
            CookieAuthenticationDefaults.AuthenticationScheme);

        return Result(new(error: null, code: HttpStatusCode.NoContent));
    }
}