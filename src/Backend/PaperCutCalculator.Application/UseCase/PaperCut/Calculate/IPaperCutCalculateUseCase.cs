using PaperCutCalculator.Communication.Requests;
using PapperCutCalculator.Communication.Responses;

namespace PaperCutCalculator.Application.UseCase.PaperCut.Calculate
{
    public interface IPaperCutCalculateUseCase
    {
        public PaperCutResponse Execute(PaperCutRequest request);
    }
}
