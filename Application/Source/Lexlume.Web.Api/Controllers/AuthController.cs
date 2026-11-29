using Lexlume.Application.BusinessLogic.Users.Commands;
using Lexlume.Application.Dtos.Users;
using Lexlume.Application.Identity.Interfaces;
using Lexlume.Domain.Common;
using Lexlume.Web.Api.Controllers._Base;
using Lexlume.Web.Api.ReinforcedTypings.Generator;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace Lexlume.Web.Api.Controllers;

public class AuthController(IMediator mediator, ICookieService cookieService) : BaseController(mediator)
{
    [HttpPost]
    [AngularMethod(typeof(BaseResponseWrapper))]
    public async Task<IActionResult> Registration([FromBody] RegistrationDto data)
    {
        var result = await Mediator.Send(new RegistrationCommand(data));

        if (result.Code != HttpStatusCode.OK)
            return Result(result);

        if (result.Data is null)
            return StatusCode(StatusCodes.Status500InternalServerError);

        await cookieService.SignInAsync(result.Data);

        return Result(new());
    }

    [HttpPost]
    [AngularMethod(typeof(BaseResponseWrapper))]
    public async Task<IActionResult> LogIn([FromBody] LoginDto data)
    {
        var result = await Mediator.Send(new LoginCommand(data));

        if (result.Code != HttpStatusCode.OK)
            return Result(result);

        if (result.Data is null)
            return StatusCode(StatusCodes.Status500InternalServerError);

        await cookieService.SignInAsync(result.Data);

        return Result(new());
    }

    [HttpPost]
    [AngularMethod(typeof(BaseResponseWrapper))]
    [Authorize]
    public async Task<IActionResult> LogOut()
    {
        await cookieService.SignOutAsync();

        return Result(new(error: null, code: HttpStatusCode.NoContent));
    }
}