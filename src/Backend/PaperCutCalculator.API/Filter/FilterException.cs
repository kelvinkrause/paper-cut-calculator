using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using PaperCutCalculator.Communication.Responses;
using PaperCutCalculator.Exceptions.Exceptions;
using PaperCutCalculator.Exceptions.Resources;

namespace PaperCutCalculator.API.Filter
{
    public class FilterException : IExceptionFilter
    {
        public void OnException(ExceptionContext context)
        {
            if(context.Exception is PaperCutCalculateException)
            {
                HandleProjectException(context);
            }
            else
            {
                ThrownUnknownException(context);
            }
        }

        private void ThrownUnknownException(ExceptionContext context)
        {
            context.HttpContext.Response.StatusCode = (int)StatusCodes.Status500InternalServerError;
            context.Result = new ObjectResult(new ResponseErrorJson(ResourceMessageException.UNKNOW_ERROR));
        }

        private void HandleProjectException(ExceptionContext context)
        {
            if(context.Exception is ErrorOnValidationException exception)
            {
                context.HttpContext.Response.StatusCode = (int)exception.HttpStatusCode;
                context.Result = new BadRequestObjectResult(new ResponseErrorJson(exception.ErrorsMessage));
            }
        }
    }
}
