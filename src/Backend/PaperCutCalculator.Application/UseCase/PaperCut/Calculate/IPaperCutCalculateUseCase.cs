using PaperCutCalculator.Communication.Requests;
using PapperCutCalculator.Communication.Responses;

namespace PaperCutCalculator.Application.UseCase.PaperCut.Calculate
{
    internal interface IPaperCutCalculateUseCase
    {
        public PaperCutResponse Execute(PaperCutRequest request);
    }
}
