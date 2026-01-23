using Microsoft.AspNetCore.Mvc;
using PaperCutCalculator.Application.UseCase.PaperCut.Calculate;
using PaperCutCalculator.Communication.Requests;
using PapperCutCalculator.Communication.Responses;

namespace PaperCutCalculator.API.Controller
{
    [Route("[controller]")]
    [ApiController]
    public class PaperCutController : ControllerBase
    {
        [HttpPost]
        [ProducesResponseType(typeof(PaperCutResponse), StatusCodes.Status200OK)]
        public IActionResult CalculatePapperCut([FromBody] PaperCutRequest request)
        {
            var useCase = new PaperCutCalculateUseCase();

            var response = useCase.Execute(request);

            return Ok(new PaperCutResponse
            {
                SheetsPerLargePaper = 0,
                RequiredLargePapers = 0
            });
        }
    }
}
