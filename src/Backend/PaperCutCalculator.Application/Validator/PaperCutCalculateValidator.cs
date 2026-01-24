using FluentValidation;
using PaperCutCalculator.Communication.Requests;
using PaperCutCalculator.Exceptions.Resources;

namespace PaperCutCalculator.Application.Validate
{
    public class PaperCutCalculateValidator : AbstractValidator<PaperCutRequest>
    {
        public PaperCutCalculateValidator()
        {
            RuleFor(request => request.LargeSheetLength)
                .Cascade(CascadeMode.Stop)
                .GreaterThan(0)
                .WithMessage(ResourceMessageException.PAPERCUT_LARGE_LENGTH_GREATER_THAN_ZERO)
                .GreaterThan(request => request.SmallSheetLength)
                .WithMessage(ResourceMessageException.PAPERCUT_LARGE_LENGTH_GT_SMALL_LENGTH)
                .GreaterThan(request => request.SmallSheetWidth)
                .WithMessage(ResourceMessageException.PAPERCUT_LARGE_LENGTH_GT_SMALL_WIDTH);

            RuleFor(request => request.LargeSheetWidth)
                .Cascade(CascadeMode.Stop)
                .GreaterThan(0)
                .WithMessage(ResourceMessageException.PAPERCUT_LARGE_WIDTH_GREATER_THAN_ZERO)
                .GreaterThan(request => request.SmallSheetWidth)
                .WithMessage(ResourceMessageException.PAPERCUT_LARGE_WIDTH_GT_SMALL_WIDTH)
                .GreaterThan(request => request.SmallSheetLength)
                .WithMessage(ResourceMessageException.PAPERCUT_LARGE_WIDTH_GT_SMALL_LENGTH);

            RuleFor(request => request.SmallSheetLength)
                .Cascade(CascadeMode.Stop)
                .GreaterThan(0)
                .WithMessage(ResourceMessageException.PAPERCUT_SMALL_LENGTH_GREATER_THAN_ZERO)
                .LessThanOrEqualTo(request => request.LargeSheetLength)
                .WithMessage(ResourceMessageException.PAPERCUT_SMALL_LENGTH_LTE_LARGE_LENGTH)
                .LessThanOrEqualTo(request => request.LargeSheetWidth)
                .WithMessage(ResourceMessageException.PAPERCUT_SMALL_LENGTH_LTE_LARGE_WIDTH);

            RuleFor(request => request.SmallSheetWidth)
                .Cascade(CascadeMode.Stop)
                .GreaterThan(0)
                .WithMessage(ResourceMessageException.PAPERCUT_SMALL_WIDTH_GREATER_THAN_ZERO)
                .LessThanOrEqualTo(request => request.LargeSheetWidth)
                .WithMessage(ResourceMessageException.PAPERCUT_SMALL_WIDTH_LTE_LARGE_WIDTH)
                .LessThanOrEqualTo(request => request.LargeSheetLength)
                .WithMessage(ResourceMessageException.PAPERCUT_SMALL_WIDTH_LTE_LARGE_LENGTH);

            RuleFor(request => request.DesiredQuantity)
                .GreaterThan(0)
                .WithMessage(ResourceMessageException.PAPERCUT_DESIRED_QUANTITY_GREATER_THAN_ZERO);
        }
    }
}
