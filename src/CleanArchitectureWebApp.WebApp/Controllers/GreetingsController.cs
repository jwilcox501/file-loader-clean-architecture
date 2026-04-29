using CleanArchitectureWebApp.Application.Abstractions;
using Microsoft.AspNetCore.Mvc;

namespace CleanArchitectureWebApp.WebApp.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class GreetingsController(IGreetingService greetingService) : ControllerBase
{
    [HttpGet]
    public ActionResult<GreetingResponse> Get()
    {
        var greeting = greetingService.GetGreeting();

        return Ok(new GreetingResponse(greeting.Message, greeting.SecondMessage));
    }

    public sealed record GreetingResponse(string Message, string SecondMessage);
}
