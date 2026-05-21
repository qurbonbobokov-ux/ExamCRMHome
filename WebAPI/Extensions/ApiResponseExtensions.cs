using Application.Responce;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Extensions;

public static class ApiResponseExtensions
{
    public static IActionResult ToActionResult<T>(this ApiResponse<T> response)
    {
        var statusCode = response.StatusCode <= 0
            ? response.Success ? StatusCodes.Status200OK : StatusCodes.Status400BadRequest
            : response.StatusCode;

        return new ObjectResult(response)
        {
            StatusCode = statusCode
        };
    }
}
