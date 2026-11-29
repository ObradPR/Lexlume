using Lexlume.Application.Identity.Dtos;
using Lexlume.Domain.Common;
using Lexlume.Domain.Interfaces;
using Lexlume.Web.Api.Controllers._Base;
using Lexlume.Web.Api.ReinforcedTypings.Generator;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Lexlume.Web.Api.Controllers;

public class UserController(IMediator mediator, IIdentityUser identityUser) : BaseController(mediator)
{
    [HttpGet]
    [AngularMethod(typeof(ResponseWrapper<AuthenticatedUserDto>))]
    [Authorize]
    public async Task<IActionResult> GetCurrent()
    {
        return Result(new ResponseWrapper<AuthenticatedUserDto>(new AuthenticatedUserDto
        {
            Id = identityUser.Id,
            Username = identityUser.Username,
            Email = identityUser.Email,
            RoleId = identityUser.RoleId.Value,
        }));
    }
}