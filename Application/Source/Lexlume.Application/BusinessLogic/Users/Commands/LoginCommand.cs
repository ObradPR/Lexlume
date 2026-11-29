using Lexlume.Application.Dtos.Users;
using Lexlume.Application.Identity.Dtos;
using Lexlume.Application.Identity.Interfaces;
using Lexlume.Common.Resources;
using Lexlume.Domain.Common;
using Lexlume.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Lexlume.Application.BusinessLogic.Users.Commands;

public class LoginCommand(LoginDto user) : IRequest<ResponseWrapper<AuthenticatedUserDto>>
{
    public LoginDto User { get; set; } = user;

    public class LoginCommandHandler(IDatabaseContext db, IUserManager userManager) : IRequestHandler<LoginCommand, ResponseWrapper<AuthenticatedUserDto>>
    {
        public async Task<ResponseWrapper<AuthenticatedUserDto>> Handle(LoginCommand request, CancellationToken cancellationToken)
        {
            var model = await db.Users
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(_ => _.Username == request.User.Username, cancellationToken);

            var verifyError = new Error(nameof(request.User), ResourceValidation.Wrong_Credentials);

            if (model is null)
                return new(verifyError);

            if (!userManager.VerifyPassword(request.User.Password, model.Password))
                return new(verifyError);

            return new(new AuthenticatedUserDto
            {
                Id = model.Id,
                Username = model.Username,
                Email = model.Email,
                RoleId = model.SystemRoleId,
            });
        }
    }
}