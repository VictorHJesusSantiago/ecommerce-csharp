using Ecommerce.Application.DTOs.Review;
using FluentValidation;

namespace Ecommerce.Application.Validators.Review;

public class ReviewDtoValidator : AbstractValidator<ReviewDto>
{
    public ReviewDtoValidator()
    {
        RuleFor(x => x.Rating).InclusiveBetween(1, 5);
        RuleFor(x => x.Title).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Comment).NotEmpty().MaximumLength(5000);
    }
}

public class CreateReviewRequestValidator : AbstractValidator<CreateReviewRequest>
{
    public CreateReviewRequestValidator()
    {
        RuleFor(x => x.ProductId).NotEmpty();
        RuleFor(x => x.Rating).InclusiveBetween(1, 5);
        RuleFor(x => x.Title).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Comment).NotEmpty().MaximumLength(5000);
        RuleForEach(x => x.ImageUrls).MaximumLength(1000);
    }
}

public class UpdateReviewRequestValidator : AbstractValidator<UpdateReviewRequest>
{
    public UpdateReviewRequestValidator()
    {
        RuleFor(x => x.Rating).InclusiveBetween(1, 5).When(x => x.Rating.HasValue);
        RuleFor(x => x.Title).MaximumLength(200).When(x => !string.IsNullOrEmpty(x.Title));
        RuleFor(x => x.Comment).MaximumLength(5000).When(x => !string.IsNullOrEmpty(x.Comment));
        RuleForEach(x => x.ImageUrls).MaximumLength(1000);
    }
}

public class VoteReviewRequestValidator : AbstractValidator<VoteReviewRequest>
{
    public VoteReviewRequestValidator()
    {
        RuleFor(x => x.IsHelpful).NotNull();
    }
}

public class ReviewSearchRequestValidator : AbstractValidator<ReviewSearchRequest>
{
    public ReviewSearchRequestValidator()
    {
        RuleFor(x => x.Page).InclusiveBetween(1, 1_000_000);
        RuleFor(x => x.PageSize).InclusiveBetween(1, 100);
        RuleFor(x => x.MinRating).InclusiveBetween(1, 5).When(x => x.MinRating.HasValue);
        RuleFor(x => x.MaxRating).InclusiveBetween(1, 5).When(x => x.MaxRating.HasValue);
        RuleFor(x => x.SearchQuery).MaximumLength(200);
    }
}
