using PaperCutCalculator.Application.Validate;
using PaperCutCalculator.Communication.Requests;
using PaperCutCalculator.Domain.Services;
using PaperCutCalculator.Exceptions.Exceptions;
using PapperCutCalculator.Communication.Responses;

namespace PaperCutCalculator.Application.UseCase.PaperCut.Calculate
{
    public class PaperCutCalculateUseCase : IPaperCutCalculateUseCase
    {
        public PaperCutResponse Execute(PaperCutRequest request)
        {
            Validate(request);

            var service = new PaperCutCalculatorService();
            
            var result = service.CalculateAsync(
                request.LargeSheetLength,
                request.LargeSheetWidth, 
                request.SmallSheetLength,
                request.SmallSheetWidth,
                request.DesiredQuantity);

            var response = new PaperCutResponse
            {
                SheetsPerLargePaper = result.SheetsPerLargePaper,
                RequiredLargePapers = result.RequiredLargePapers
            };

            return response;
        }

        private void Validate(PaperCutRequest request)
        {
            var validator = new PaperCutCalculateValidator();

            var result = validator.Validate(request);

            if(!result.IsValid)
            {
                var errors = result.Errors.Select(error => error.ErrorMessage).ToList();

                throw new ErrorOnValidationException(errors);
            }
        }
    }
}
