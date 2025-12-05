using ECommerce.Shared.CommentResult;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.presentation.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class ApiBaseController: ControllerBase
    {





        protected IActionResult HandelResult(Result result)
        {
            if (result.IsSucces)
                return NoContent();
            else
                return HandelProblem(result.Errors);

        }

        protected IActionResult HandelResult<TValue>(Result<TValue>result)
        {
            if (result.IsSucces)
                return Ok(result.Value);
            else
                return HandelProblem(result.Errors);
        }

        private ActionResult HandelProblem(IReadOnlyList<Error>  errors)
        {
            if (errors.Count == 0)
                return Problem(statusCode: StatusCodes.Status500InternalServerError,
                               title: "Internal Server Error",
                               detail: "Unexpected Error Occured !");
            if(errors.All(E=>E.Type==ErrorType.Validation))
                return HandleValidationProblem(errors);
            return HandelSingleErrorProblem(errors[0]);
        
        
        }
        private ActionResult HandelSingleErrorProblem(Error error)
        {
            return Problem(
                title:error.Code,
                detail:error.Description,
                type:error.Type.ToString(),
                statusCode: MapErorrTypeToStatusCode(error.Type));



        }
        private static int MapErorrTypeToStatusCode(ErrorType errorType) => errorType switch
        {
            ErrorType.NotFound=>StatusCodes.Status404NotFound,
            ErrorType.Validation=>StatusCodes.Status400BadRequest,
            ErrorType.Unauthorized=>StatusCodes.Status401Unauthorized,
            ErrorType.Forbidden=>StatusCodes.Status403Forbidden,
            ErrorType.InvalidCredentials=>StatusCodes.Status401Unauthorized,
            ErrorType.Failure =>StatusCodes.Status500InternalServerError,
            _=>StatusCodes.Status500InternalServerError
        };
       



        private ActionResult HandleValidationProblem(IReadOnlyList<Error> errors)
        {
            var ModelState = new ModelStateDictionary();
            foreach (var error in errors)
            {
                ModelState.AddModelError(error.Code, error.Description);
            }
            return ValidationProblem(ModelState);
        
        }
    }
}
