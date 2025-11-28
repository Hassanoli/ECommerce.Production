using Microsoft.AspNetCore.Mvc;

namespace E.Commerce.WebApi.Factories
{
    public static class ApiResponseFactory
    {
        #region Generate Validation Response
        /// <summary>
        /// Generate a unified validation error response
        /// </summary>
        public static IActionResult GenerateApiValidationResponse(ActionContext actionContext)
        {
            #region Extract Errors
            var errors = actionContext.ModelState
                .Where(x => x.Value.Errors.Count > 0)
                .ToDictionary(
                    x => x.Key,
                    x => x.Value.Errors.Select(e => e.ErrorMessage).ToArray()
                );
            #endregion

            #region Create Problem Details Object
            var problem = new ValidationProblemDetails(errors)
            {
                Title = "Validation Error",
                Detail = "One or more validation errors occurred.",
                Status = StatusCodes.Status400BadRequest
            };
            #endregion

            #region Return Response
            return new BadRequestObjectResult(problem);
            #endregion
        }
        #endregion
    }
}
