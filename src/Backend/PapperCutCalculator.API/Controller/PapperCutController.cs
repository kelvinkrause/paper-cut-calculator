using Microsoft.AspNetCore.Mvc;
using PapperCutCalculator.Communication.Requests;
using PapperCutCalculator.Communication.Responses;

namespace PaperCutCalculator.API.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class PapperCutController : ControllerBase
    {
        [HttpPost]
        [ProducesResponseType(typeof(PaperCutResponse), StatusCodes.Status200OK)]
        public IActionResult CalculatePapperCut([FromBody] PaperCutRequest request)
        {
            return Ok(new PaperCutResponse
            {
                SheetsPerLargePaper = 0,
                RequiredLargePapers = 0
            });
        }
    }
}
