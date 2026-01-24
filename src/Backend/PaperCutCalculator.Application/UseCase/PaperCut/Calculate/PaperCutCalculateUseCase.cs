using PaperCutCalculator.Application.Validate;
using PaperCutCalculator.Communication.Requests;
using PaperCutCalculator.Exceptions.Exceptions;
using PapperCutCalculator.Communication.Responses;

namespace PaperCutCalculator.Application.UseCase.PaperCut.Calculate
{
    public class PaperCutCalculateUseCase : IPaperCutCalculateUseCase
    {
        public Task<PaperCutResponse> Execute(PaperCutRequest request)
        {
            Validate(request);

            var result = new PaperCutResponse
            {
                SheetsPerLargePaper = 10,
                RequiredLargePapers = 0
            };

            return Task.FromResult(result);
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
