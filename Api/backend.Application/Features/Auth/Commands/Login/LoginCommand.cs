using backend.Application.Common.Interfaces;
using backend.Domain.Entities.Identity;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Identity;
using backend.Shared.Results;

namespace backend.Application.Features.Auth.Commands.Login
{
    public record LoginCommand(string Email, string Password) : IRequest<Result<LoginResponse>>;
    public record LoginResponse(string AccessToken, string RefreshToken, DateTime ExpiresAt);

    public class LoginCommandValidator : AbstractValidator<LoginCommand>
    {
        public LoginCommandValidator()
        {
            RuleFor(x => x.Email).NotEmpty().EmailAddress();
            RuleFor(x => x.Password).NotEmpty().MinimumLength(6);
        }
    }

    public class LoginCommandHandler(
        UserManager<User> userManager,
        SignInManager<User> signInManager,
        IJwtProvider jwtProvider)
        : IRequestHandler<LoginCommand, Result<LoginResponse>>
    {
        public async Task<Result<LoginResponse>> Handle(LoginCommand request, CancellationToken cancellationToken)
        {
            var user = await userManager.FindByEmailAsync(request.Email);
            if (user is null)
                return Result.Failure<LoginResponse>(new AppError("Auth.InvalidCredentials", "Invalid email or password."));

            var result = await signInManager.CheckPasswordSignInAsync(user, request.Password, lockoutOnFailure: true);
            if (!result.Succeeded)
                return Result.Failure<LoginResponse>(new AppError("Auth.InvalidCredentials", "Invalid email or password."));

            var tokenResult = await jwtProvider.GenerateAccessToken(user);
            var refreshToken = await jwtProvider.GenerateRefreshToken();

            return Result.Success(new LoginResponse(tokenResult.AccessToken, refreshToken, tokenResult.Expiration));
        }
    }
}
