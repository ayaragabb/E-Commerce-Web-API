using ECommerce.Shared.CommenResponses;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Presentation.Controllers
{
    [ApiController]

    [Route("Api/[Controller]")]
    public class ApiBaseController:ControllerBase
    {
        // without values


      //  protected string GetEmailFromToken() => User.FindFirstValue(ClaimTypes.Email)!; 
        protected IActionResult HandelResult (Result result)
        {
            if (result.IsSuccess)
            {
                return NoContent();
            }
            else
            {
                return HandleProblems(result.Erorrs);
            }
        }

        protected string GetEmailFromToken() => User.FindFirstValue(ClaimTypes.Email)!;

        // with values

        protected ActionResult<TValue> HandleResult<TValue>(Result<TValue> result)
        {
            if (result.IsSuccess)
            {
                return Ok(result.Value);
            }

            else
            {
                return HandleProblems(result.Erorrs);
            }
        }


        private ActionResult HandleProblems(IReadOnlyList<Erorr> erorrs)
        {
            // if erorrs not has value 500

            if (erorrs.Count == 0)
            {
                return Problem(
                    title:"An Erorr Is Occurred",

                    statusCode:StatusCodes.Status500InternalServerError
                    
                    );
            }

            // if erorrs has more than erorr

            if (erorrs.All(E => E.ErrorTypes == ErrorTypes.Validation))
            {
                return HandleValidtionsErorr(erorrs);
            }

            // if erorrs has one erorr

            return HandleSingleErorr(erorrs[0]);

        }

        private ActionResult HandleSingleErorr(Erorr erorr)
        {
            return Problem
                (
                 title: erorr.Code,
                 detail: erorr.Description,
                 type: erorr.ErrorTypes.ToString(),
                 statusCode: MapErorrTypeInStutusCode(erorr.ErrorTypes)
                );
         
        }

        private ActionResult HandleValidtionsErorr (IReadOnlyList<Erorr> erorrs)
        {
            var modelState = new ModelStateDictionary();

            foreach (var erorr in erorrs)
            {
                modelState.AddModelError(erorr.Code,erorr.Description);
            }

            return ValidationProblem(modelState);
        }

        private int MapErorrTypeInStutusCode(ErrorTypes errorTypes)
            => errorTypes switch
            {
                ErrorTypes.NotFound => StatusCodes.Status404NotFound,
                ErrorTypes.UnAuthorized => StatusCodes.Status401Unauthorized,
                ErrorTypes.Forbidden => StatusCodes.Status403Forbidden,
                ErrorTypes.Validation => StatusCodes.Status400BadRequest,
                _ => StatusCodes.Status500InternalServerError
            };

    }
}
