using FluentValidation;
using PaperCutCalculator.Communication.Requests;

namespace PaperCutCalculator.Application.Validate
{
    public class PaperCutCalculateValidator : AbstractValidator<PaperCutRequest>
    {
        public PaperCutCalculateValidator()
        {
            RuleFor(request => request.LargeSheetLength)
                .Cascade(CascadeMode.Stop)
                .GreaterThan(0)
                .WithMessage("Large sheet length must be greater than zero.")
                .GreaterThan(request => request.SmallSheetLength)
                .WithMessage("Large sheet length must be greater than small sheet length.")
                .GreaterThan(request => request.SmallSheetWidth)
                .WithMessage("Large sheet length must be greater than small sheet width.");

            RuleFor(request => request.LargeSheetWidth)
                .Cascade(CascadeMode.Stop)
                .GreaterThan(0)
                .WithMessage("Large sheet width must be greater than zero.")
                .GreaterThan(request => request.SmallSheetWidth)
                .WithMessage("Large sheet width must be greater than small sheet width.")
                .GreaterThan(request => request.SmallSheetLength)
                .WithMessage("Large sheet width must be greater than small sheet length.");

            RuleFor(request => request.SmallSheetLength)
                .Cascade(CascadeMode.Stop)
                .GreaterThan(0)
                .WithMessage("Small sheet length must be greater than zero.")
                .LessThanOrEqualTo(request => request.LargeSheetLength)
                .WithMessage("Small sheet length must be less than or equal to large sheet length.")
                .LessThanOrEqualTo(request => request.LargeSheetWidth)
                .WithMessage("Small sheet length must be less than or equal to large sheet width.");

            RuleFor(request => request.SmallSheetWidth)
                .Cascade(CascadeMode.Stop)
                .GreaterThan(0)
                .WithMessage("Small sheet width must be greater than zero.")
                .LessThanOrEqualTo(request => request.LargeSheetWidth)
                .WithMessage("Small sheet width must be less than or equal to large sheet width.")
                .LessThanOrEqualTo(request => request.LargeSheetLength)
                .WithMessage("Small sheet width must be less than or equal to large sheet length.");

            RuleFor(request => request.DesiredQuantity)
                .GreaterThan(0)
                .WithMessage("Desired quantity must be greater than zero.");
        }
    }
}
