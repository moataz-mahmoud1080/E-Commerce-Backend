using System.Security.Claims;
using E_Commerce.Application.Result;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace E_Commerce.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ApiBaseController : ControllerBase
    {
        public static ActionResult<T> ToActionResult<T>(Result<T> result)
        {
            //If Success
            if (result.IsSuccess)
                return new OkObjectResult(result.data);
            //If Failure
            return ToProblem(result.Errors);
        }
        public static ActionResult ToActionResult(Result result)
        {
            //If Success
            if (result.IsSuccess)
                return new OkResult();
            //If Failure
            return ToProblem(result.Errors);
        }
        protected static ActionResult ToProblem(IReadOnlyList<Error> errors)
        {
            var firstError = errors[0];

            var stuteError = firstError.type switch
            {
                ErrorType.Validation => StatusCodes.Status400BadRequest,
                ErrorType.NotFound => StatusCodes.Status404NotFound,
                ErrorType.Conflict => StatusCodes.Status409Conflict,
                ErrorType.Unauthorized => StatusCodes.Status401Unauthorized,
                ErrorType.Forbidden => StatusCodes.Status403Forbidden,
                _ => StatusCodes.Status500InternalServerError
            };

            var problem = new ProblemDetails
            {
                Status = stuteError,
                Title = firstError.Code,
                Detail = firstError.Message,
                Extensions = { ["errors"] = errors }           
            };

            return new ObjectResult(problem) { StatusCode = stuteError };
        }

        protected string GetEmailFromToken()
            =>User.FindFirstValue(ClaimTypes.Email) ?? throw new UnauthorizedAccessException("User is not authenticated.");
    }
}
