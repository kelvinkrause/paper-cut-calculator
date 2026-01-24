using Microsoft.AspNetCore.Mvc;
using PaperCutCalculator.Application.UseCase.PaperCut.Calculate;
using PaperCutCalculator.Communication.Requests;
using PaperCutCalculator.Communication.Responses;
using PapperCutCalculator.Communication.Responses;

namespace PaperCutCalculator.API.Controller
{
    [Route("[controller]")]
    [ApiController]
    public class PaperCutController : ControllerBase
    {
        [HttpPost]
        [ProducesResponseType(typeof(PaperCutResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status500InternalServerError)]
        public IActionResult CalculatePapperCutAsync(
            [FromBody] PaperCutRequest request,
            [FromServices] IPaperCutCalculateUseCase service)
        {
            var response = service.Execute(request);

            return Ok(response);
        }
    }
}
