using MediatR;
using Ecommerce.Application.DTOs.Marketing;
using Ecommerce.Application.Wrappers;

namespace Ecommerce.Application.Handlers;

public class GetCouponsHandler : IRequestHandler<GetCouponsQuery, ApiResponse<List<CouponDto>>>
{
    public Task<ApiResponse<List<CouponDto>>> Handle(GetCouponsQuery request, CancellationToken ct)
    {
        return Task.FromResult(ApiResponse<List<CouponDto>>.FailResponse("Coupon management is not configured.", 501));
    }
}

public class CreateCouponHandler : IRequestHandler<CreateCouponCommand, ApiResponse<CouponDto>>
{
    public Task<ApiResponse<CouponDto>> Handle(CreateCouponCommand request, CancellationToken ct)
    {
        return Task.FromResult(ApiResponse<CouponDto>.FailResponse("Coupon creation is not configured.", 501));
    }
}

public class UpdateCouponHandler : IRequestHandler<UpdateCouponCommand, ApiResponse<CouponDto>>
{
    public Task<ApiResponse<CouponDto>> Handle(UpdateCouponCommand request, CancellationToken ct)
    {
        return Task.FromResult(ApiResponse<CouponDto>.FailResponse("Coupon updates are not configured.", 501));
    }
}

public class ValidateCouponHandler : IRequestHandler<ValidateCouponCommand, ApiResponse<ValidateCouponResponse>>
{
    public Task<ApiResponse<ValidateCouponResponse>> Handle(ValidateCouponCommand request, CancellationToken ct)
    {
        return Task.FromResult(ApiResponse<ValidateCouponResponse>.FailResponse("Coupon validation is not configured.", 501));
    }
}

public class DeleteCouponHandler : IRequestHandler<DeleteCouponCommand, ApiResponse>
{
    public Task<ApiResponse> Handle(DeleteCouponCommand request, CancellationToken ct)
    {
        return Task.FromResult(ApiResponse.FailResponse("Coupon deletion is not configured.", 501));
    }
}

public class GetBannersHandler : IRequestHandler<GetBannersQuery, ApiResponse<List<BannerDto>>>
{
    public Task<ApiResponse<List<BannerDto>>> Handle(GetBannersQuery request, CancellationToken ct)
    {
        return Task.FromResult(ApiResponse<List<BannerDto>>.FailResponse("Marketing banners are not configured.", 501));
    }
}

public class CreateBannerHandler : IRequestHandler<CreateBannerCommand, ApiResponse<BannerDto>>
{
    public Task<ApiResponse<BannerDto>> Handle(CreateBannerCommand request, CancellationToken ct)
    {
        return Task.FromResult(ApiResponse<BannerDto>.FailResponse("Banner creation is not configured.", 501));
    }
}

public class GetCouponsQuery : IRequest<ApiResponse<List<CouponDto>>>
{
    public bool? IsActive { get; set; }
    public string? SearchTerm { get; set; }
}

public class CreateCouponCommand : IRequest<ApiResponse<CouponDto>>
{
    public CreateCouponRequest Request { get; set; } = null!;
}

public class UpdateCouponCommand : IRequest<ApiResponse<CouponDto>>
{
    public Guid Id { get; set; }
    public UpdateCouponRequest Request { get; set; } = null!;
}

public class ValidateCouponCommand : IRequest<ApiResponse<ValidateCouponResponse>>
{
    public ValidateCouponRequest Request { get; set; } = null!;
}

public class DeleteCouponCommand : IRequest<ApiResponse>
{
    public Guid Id { get; set; }
}

public class GetBannersQuery : IRequest<ApiResponse<List<BannerDto>>>
{
    public string? Position { get; set; }
    public bool? IsActive { get; set; }
}

public class CreateBannerCommand : IRequest<ApiResponse<BannerDto>>
{
    public BannerDto Request { get; set; } = null!;
}
