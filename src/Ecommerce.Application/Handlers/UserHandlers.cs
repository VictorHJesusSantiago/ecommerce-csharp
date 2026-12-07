using MediatR;
using Ecommerce.Application.DTOs.User;
using Ecommerce.Application.Wrappers;

namespace Ecommerce.Application.Handlers;

public class GetUserByIdHandler : IRequestHandler<GetUserByIdQuery, ApiResponse<UserDto>>
{
    public Task<ApiResponse<UserDto>> Handle(GetUserByIdQuery request, CancellationToken ct)
    {
        return Task.FromResult(ApiResponse<UserDto>.FailResponse("User lookup is not configured.", 501));
    }
}

public class RegisterUserHandler : IRequestHandler<RegisterUserCommand, ApiResponse<AuthResponse>>
{
    public Task<ApiResponse<AuthResponse>> Handle(RegisterUserCommand request, CancellationToken ct)
    {
        return Task.FromResult(ApiResponse<AuthResponse>.FailResponse("User registration is not configured.", 501));
    }
}

public class LoginUserHandler : IRequestHandler<LoginUserCommand, ApiResponse<AuthResponse>>
{
    public Task<ApiResponse<AuthResponse>> Handle(LoginUserCommand request, CancellationToken ct)
    {
        return Task.FromResult(ApiResponse<AuthResponse>.FailResponse("User authentication is not configured.", 501));
    }
}

public class UpdateUserProfileHandler : IRequestHandler<UpdateUserProfileCommand, ApiResponse<UserDto>>
{
    public Task<ApiResponse<UserDto>> Handle(UpdateUserProfileCommand request, CancellationToken ct)
    {
        return Task.FromResult(ApiResponse<UserDto>.FailResponse("Profile updates are not configured.", 501));
    }
}

public class ChangePasswordHandler : IRequestHandler<ChangePasswordCommand, ApiResponse>
{
    public Task<ApiResponse> Handle(ChangePasswordCommand request, CancellationToken ct)
    {
        return Task.FromResult(ApiResponse.FailResponse("Password changes are not configured.", 501));
    }
}

public class GetUserByIdQuery : IRequest<ApiResponse<UserDto>>
{
    public Guid Id { get; set; }
}

public class RegisterUserCommand : IRequest<ApiResponse<AuthResponse>>
{
    public RegisterRequest Request { get; set; } = null!;
}

public class LoginUserCommand : IRequest<ApiResponse<AuthResponse>>
{
    public LoginRequest Request { get; set; } = null!;
}

public class UpdateUserProfileCommand : IRequest<ApiResponse<UserDto>>
{
    public Guid UserId { get; set; }
    public UpdateProfileRequest Request { get; set; } = null!;
}

public class ChangePasswordCommand : IRequest<ApiResponse>
{
    public Guid UserId { get; set; }
    public ChangePasswordRequest Request { get; set; } = null!;
}

public class RefreshTokenCommand : IRequest<ApiResponse<AuthResponse>>
{
    public RefreshTokenRequest Request { get; set; } = null!;
}
