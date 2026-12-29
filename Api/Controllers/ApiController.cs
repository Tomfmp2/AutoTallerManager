using Api.Errors;
using Api.Security;
using Application.Common;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[ApiController]
public abstract class ApiController(ISender sender) : ControllerBase
{
    /// <summary>Id de la sesión. Solo se usa en rutas que exigen haber entrado.</summary>
    protected int UserId => User.FindUserId() ?? throw new InvalidOperationException("La ruta debe exigir una sesión.");

    protected ISender Sender => sender;

    protected async Task<ActionResult<T>> Send<T>(IRequest<Result<T>> request)
    {
        var result = await sender.Send(request, HttpContext.RequestAborted);
        return result.IsSuccess ? result.Value : Failure(result);
    }

    protected async Task<IActionResult> Send(IRequest<Result> request)
    {
        var result = await sender.Send(request, HttpContext.RequestAborted);
        return result.IsSuccess ? NoContent() : Failure(result);
    }

    /// <summary>Para lo que se crea: 201 con el id nuevo.</summary>
    protected async Task<IActionResult> Create(IRequest<Result<int>> request)
    {
        var result = await sender.Send(request, HttpContext.RequestAborted);
        return result.IsSuccess ? StatusCode(StatusCodes.Status201Created, new CreatedId(result.Value)) : Failure(result);
    }

    protected ObjectResult Failure(Result result) => result.ErrorType == ErrorType.NotFound
        ? NotFound(new ApiError(result.Error))
        : BadRequest(new ApiError(result.Error));
}

public record CreatedId(int Id);
