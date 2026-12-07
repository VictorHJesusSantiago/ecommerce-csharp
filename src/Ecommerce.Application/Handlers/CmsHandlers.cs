using MediatR;
using Ecommerce.Application.DTOs.Product;
using Ecommerce.Application.DTOs.Order;
using Ecommerce.Application.DTOs.User;
using Ecommerce.Application.DTOs.Cart;
using Ecommerce.Application.DTOs.Review;
using Ecommerce.Application.DTOs.Marketing;
using Ecommerce.Application.DTOs.Catalog;
using Ecommerce.Application.DTOs.Inventory;
using Ecommerce.Application.DTOs.Notification;
using Ecommerce.Application.DTOs.CMS;
using Ecommerce.Application.DTOs.Report;
using Ecommerce.Application.DTOs.Search;
using Ecommerce.Application.Wrappers;

namespace Ecommerce.Application.Handlers;

public class GetCmsPageBySlugHandler : IRequestHandler<GetCmsPageBySlugQuery, ApiResponse<CmsPageDto>>
{
    public Task<ApiResponse<CmsPageDto>> Handle(GetCmsPageBySlugQuery request, CancellationToken ct)
    {
        return Task.FromResult(ApiResponse<CmsPageDto>.FailResponse("CMS page lookup is not configured.", 501));
    }
}

public class CreateCmsPageHandler : IRequestHandler<CreateCmsPageCommand, ApiResponse<CmsPageDto>>
{
    public Task<ApiResponse<CmsPageDto>> Handle(CreateCmsPageCommand request, CancellationToken ct)
    {
        return Task.FromResult(ApiResponse<CmsPageDto>.FailResponse("CMS page creation is not configured.", 501));
    }
}

public class UpdateCmsPageHandler : IRequestHandler<UpdateCmsPageCommand, ApiResponse<CmsPageDto>>
{
    public Task<ApiResponse<CmsPageDto>> Handle(UpdateCmsPageCommand request, CancellationToken ct)
    {
        return Task.FromResult(ApiResponse<CmsPageDto>.FailResponse("CMS page updates are not configured.", 501));
    }
}

public class DeleteCmsPageHandler : IRequestHandler<DeleteCmsPageCommand, ApiResponse>
{
    public Task<ApiResponse> Handle(DeleteCmsPageCommand request, CancellationToken ct)
    {
        return Task.FromResult(ApiResponse.FailResponse("CMS page deletion is not configured.", 501));
    }
}

public class GetNavigationMenuHandler : IRequestHandler<GetNavigationMenuQuery, ApiResponse<NavigationMenuDto>>
{
    public Task<ApiResponse<NavigationMenuDto>> Handle(GetNavigationMenuQuery request, CancellationToken ct)
    {
        return Task.FromResult(ApiResponse<NavigationMenuDto>.FailResponse("CMS navigation menus are not configured.", 501));
    }
}

public class GetSiteSettingsHandler : IRequestHandler<GetSiteSettingsQuery, ApiResponse<List<SiteSettingDto>>>
{
    public Task<ApiResponse<List<SiteSettingDto>>> Handle(GetSiteSettingsQuery request, CancellationToken ct)
    {
        return Task.FromResult(ApiResponse<List<SiteSettingDto>>.FailResponse("CMS settings are not configured.", 501));
    }
}

public class UpdateSiteSettingHandler : IRequestHandler<UpdateSiteSettingCommand, ApiResponse<SiteSettingDto>>
{
    public Task<ApiResponse<SiteSettingDto>> Handle(UpdateSiteSettingCommand request, CancellationToken ct)
    {
        return Task.FromResult(ApiResponse<SiteSettingDto>.FailResponse("CMS setting updates are not configured.", 501));
    }
}

public class GetMediaFilesHandler : IRequestHandler<GetMediaFilesQuery, ApiResponse<List<MediaFileDto>>>
{
    public Task<ApiResponse<List<MediaFileDto>>> Handle(GetMediaFilesQuery request, CancellationToken ct)
    {
        return Task.FromResult(ApiResponse<List<MediaFileDto>>.FailResponse("CMS media lookup is not configured.", 501));
    }
}

public class UploadMediaHandler : IRequestHandler<UploadMediaCommand, ApiResponse<MediaFileDto>>
{
    public Task<ApiResponse<MediaFileDto>> Handle(UploadMediaCommand request, CancellationToken ct)
    {
        return Task.FromResult(ApiResponse<MediaFileDto>.FailResponse("CMS media upload is not configured.", 501));
    }
}

public class DeleteMediaHandler : IRequestHandler<DeleteMediaCommand, ApiResponse>
{
    public Task<ApiResponse> Handle(DeleteMediaCommand request, CancellationToken ct)
    {
        return Task.FromResult(ApiResponse.FailResponse("CMS media deletion is not configured.", 501));
    }
}

public class GetCmsPageBySlugQuery : IRequest<ApiResponse<CmsPageDto>>
{
    public string Slug { get; set; } = string.Empty;
}

public class CreateCmsPageCommand : IRequest<ApiResponse<CmsPageDto>>
{
    public CreateCmsPageRequest Request { get; set; } = null!;
}

public class UpdateCmsPageCommand : IRequest<ApiResponse<CmsPageDto>>
{
    public Guid Id { get; set; }
    public UpdateCmsPageRequest Request { get; set; } = null!;
}

public class DeleteCmsPageCommand : IRequest<ApiResponse>
{
    public Guid Id { get; set; }
}

public class GetNavigationMenuQuery : IRequest<ApiResponse<NavigationMenuDto>>
{
    public string Position { get; set; } = "Header";
}

public class GetSiteSettingsQuery : IRequest<ApiResponse<List<SiteSettingDto>>>
{
    public string? Group { get; set; }
    public bool? IsPublic { get; set; }
}

public class UpdateSiteSettingCommand : IRequest<ApiResponse<SiteSettingDto>>
{
    public Guid Id { get; set; }
    public UpdateSiteSettingRequest Request { get; set; } = null!;
}

public class GetMediaFilesQuery : IRequest<ApiResponse<List<MediaFileDto>>>
{
    public string? Folder { get; set; }
    public string? ContentType { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
}

public class UploadMediaCommand : IRequest<ApiResponse<MediaFileDto>>
{
    public UploadMediaRequest Request { get; set; } = null!;
}

public class DeleteMediaCommand : IRequest<ApiResponse>
{
    public Guid Id { get; set; }
}
