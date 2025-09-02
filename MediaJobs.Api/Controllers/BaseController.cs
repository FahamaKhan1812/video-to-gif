using MediaJobs.Common.Contracts;
using MediaJobs.Common.Enums;
using MediaJobs.Common.Models;
using Microsoft.AspNetCore.Mvc;

namespace MediaJobs.Api.Controllers;

public class BaseController : ControllerBase
{
    protected IActionResult HandleErrorResponse(List<Error> errors)
    {
        ErrorResponse apiError = new();

        if (errors.Any(e => e.Code == ErrorCode.NotFound))
        {
            var error = errors.FirstOrDefault(err => err.Code == ErrorCode.NotFound);

            apiError.StatusCode = (int)ErrorCode.NotFound;
            apiError.StatusPhrase = "Not Found";
            apiError.Errors.Add(error!.ErrorMessage);

            return NotFound(apiError);
        }

        if (errors.Any(e => e.Code == ErrorCode.IdentityUserAlreadyExists))
        {
            var error = errors.FirstOrDefault(e => e.Code == ErrorCode.IdentityUserAlreadyExists);

            apiError.StatusCode = 409;
            apiError.StatusPhrase = "Conflict";
            apiError.Errors.Add(error!.ErrorMessage);

            return Conflict(apiError);
        }

        if (errors.Any(e => e.Code == ErrorCode.IdentityCreationFailed))
        {
            var error = errors.FirstOrDefault(e => e.Code == ErrorCode.IdentityCreationFailed);

            apiError.StatusCode = 400;
            apiError.StatusPhrase = "Bad Request";
            apiError.Errors.Add(error!.ErrorMessage);

            return BadRequest(apiError);
        }

        if (errors.Any(e => e.Code == ErrorCode.ValidationError))
        {
            var error = errors.FirstOrDefault(e => e.Code == ErrorCode.ValidationError);

            apiError.StatusCode = 400;
            apiError.StatusPhrase = "Bad Request";
            apiError.Errors.Add(error!.ErrorMessage);

            return BadRequest(apiError);
        }

        if (errors.Any(e => e.Code == ErrorCode.InvalidModelSelection))
        {
            var error = errors.FirstOrDefault(e => e.Code == ErrorCode.InvalidModelSelection);

            apiError.StatusCode = 400;
            apiError.StatusPhrase = "Bad Request";
            apiError.Errors.Add(error!.ErrorMessage);

            return BadRequest(apiError);
        }

        if (errors.Any(e => e.Code == ErrorCode.IncorrectPassword))
        {
            var error = errors.FirstOrDefault(e => e.Code == ErrorCode.IncorrectPassword);

            apiError.StatusCode = 400;
            apiError.StatusPhrase = "Bad Request";
            apiError.Errors.Add(error!.ErrorMessage);

            return BadRequest(apiError);
        }

        if (errors.Any(e => e.Code == ErrorCode.IdentityUserNotFound))
        {
            var error = errors.FirstOrDefault(e => e.Code == ErrorCode.IdentityUserNotFound);

            apiError.StatusCode = 404;
            apiError.StatusPhrase = "Not Found";
            apiError.Errors.Add(error!.ErrorMessage);

            return NotFound(apiError);
        }

        if (errors.Any(e => e.Code == ErrorCode.UserLocked))
        {
            var error = errors.FirstOrDefault(e => e.Code == ErrorCode.UserLocked);

            apiError.StatusCode = 423;
            apiError.StatusPhrase = "Too Many Request";
            apiError.Errors.Add(error!.ErrorMessage);

            return StatusCode(StatusCodes.Status423Locked, apiError);
        }

        if (errors.Any(e => e.Code == ErrorCode.UnAuthorizedAccountRemoval))
        {
            var error = errors.FirstOrDefault(e => e.Code == ErrorCode.UnAuthorizedAccountRemoval);

            apiError.StatusCode = 403;
            apiError.StatusPhrase = "Forbidden Request";
            apiError.Errors.Add(error!.ErrorMessage);

            return new ObjectResult(apiError)
            {
                StatusCode = 403
            };
        }

        if (errors.Any(e => e.Code == ErrorCode.UserNotAllowed))
        {
            var error = errors.FirstOrDefault(e => e.Code == ErrorCode.UserNotAllowed);

            apiError.StatusCode = 403;
            apiError.StatusPhrase = "Forbidden Request";
            apiError.Errors.Add(error!.ErrorMessage);

            return new ObjectResult(apiError)
            {
                StatusCode = 403
            };
        }

        if (errors.Any(e => e.Code == ErrorCode.TokenExpired))
        {
            var error = errors.FirstOrDefault(err => err.Code == ErrorCode.TokenExpired);

            apiError.StatusCode = 400;
            apiError.StatusPhrase = "Bad Request";
            apiError.Errors.Add(error!.ErrorMessage);

            return BadRequest(apiError);
        }

        if (errors.Any(e => e.Code == ErrorCode.InvalidRequest))
        {
            var error = errors.FirstOrDefault(err => err.Code == ErrorCode.InvalidRequest);

            apiError.StatusCode = 400;
            apiError.StatusPhrase = "Bad Request";
            apiError.Errors.Add(error!.ErrorMessage);

            return BadRequest(apiError);
        }

        if (errors.Any(e => e.Code == ErrorCode.InvalidToken))
        {
            var error = errors.FirstOrDefault(err => err.Code == ErrorCode.InvalidToken);

            apiError.StatusCode = 401;
            apiError.StatusPhrase = "Unauthorized Request";
            apiError.Errors.Add(error!.ErrorMessage);

            return Unauthorized(apiError);
        }

        if (errors.Any(e => e.Code == ErrorCode.InvalidCredentials))

        {
            var error = errors.FirstOrDefault(err => err.Code == ErrorCode.InvalidCredentials);

            apiError.StatusCode = 400;
            apiError.StatusPhrase = "Bad Request";
            apiError.Errors.Add(error!.ErrorMessage);

            return BadRequest(apiError);
        }

        else
        {
            var error = errors.FirstOrDefault(e => e.Code == ErrorCode.ServerError);

            apiError.StatusCode = 500;
            apiError.StatusPhrase = "Server Error";
            apiError.Errors.Add(error!.ErrorMessage);
            return StatusCode(500, apiError);
        }
    }
}