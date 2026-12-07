using Ecommerce.Application.DTOs.Order;
using FluentValidation;

namespace Ecommerce.Application.Validators.Ordering;

public class OrderDtoValidator : AbstractValidator<OrderDto>
{
    public OrderDtoValidator()
    {
        RuleFor(x => x.OrderNumber).NotEmpty().MaximumLength(50);
        RuleFor(x => x.TotalAmount).GreaterThanOrEqualTo(0);
        RuleFor(x => x.Items).NotNull();
    }
}

public class PlaceOrderRequestValidator : AbstractValidator<PlaceOrderRequest>
{
    public PlaceOrderRequestValidator()
    {
        RuleFor(x => x.ShippingAddress).NotEmpty().MaximumLength(2000);
        RuleFor(x => x.BillingAddress).MaximumLength(2000);
        RuleFor(x => x.PaymentMethod).NotEmpty().MaximumLength(100);
        RuleFor(x => x.DiscountAmount).Must(amount => !amount.HasValue || amount.Value == 0)
            .WithMessage("Discounts must be calculated by the configured coupon service.");
        RuleFor(x => x.CouponCode).Empty()
            .WithMessage("Coupon validation is not configured.");
    }
}

public class UpdateOrderStatusRequestValidator : AbstractValidator<UpdateOrderStatusRequest>
{
    public UpdateOrderStatusRequestValidator()
    {
        RuleFor(x => x.Status).IsInEnum();
        RuleFor(x => x.Notes).MaximumLength(1000);
        RuleFor(x => x.TrackingNumber).MaximumLength(100);
        RuleFor(x => x.ShippingCarrier).MaximumLength(100);
    }
}

public class OrderSearchRequestValidator : AbstractValidator<OrderSearchRequest>
{
    public OrderSearchRequestValidator()
    {
        RuleFor(x => x.Page).GreaterThan(0);
        RuleFor(x => x.PageSize).InclusiveBetween(1, 100);
        RuleFor(x => x.ToDate)
            .GreaterThanOrEqualTo(x => x.FromDate!.Value)
            .When(x => x.FromDate.HasValue && x.ToDate.HasValue);
        RuleFor(x => x.SearchQuery).MaximumLength(200);
    }
}
