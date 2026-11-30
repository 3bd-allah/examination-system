using exam_system.Features.Identity.Register.Commands;
using exam_system.Features.Identity.Register.ViewModels;
using exam_system.Features.Shared.BaseController;
using exam_system.Features.Shared.EndpointResponse;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace exam_system.Features.Identity.Register.Controllers;

public class RegisterController (ISender sender) : ParentController
{
    [HttpPost]
    public async Task<ActionResult> Register(RegisterViewModel request, CancellationToken ct)
    {
        var result = await sender.Send(new RegisterStudentCommand(
            request.FullName,
            request.Email,
            request.Password), ct);

        var response = ResultMapper.Map(result);

        return StatusCode(response.StatusCode, response);
    }

}
