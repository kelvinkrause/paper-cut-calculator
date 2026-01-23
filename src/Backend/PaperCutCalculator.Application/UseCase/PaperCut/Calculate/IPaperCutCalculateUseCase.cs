using PaperCutCalculator.Communication.Requests;
using PapperCutCalculator.Communication.Responses;

namespace PaperCutCalculator.Application.UseCase.PaperCut.Calculate
{
    internal interface IPaperCutCalculateUseCase
    {
        public Task<PaperCutResponse> Execute(PaperCutRequest request);
    }
}
