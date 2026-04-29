using CleanArchitectureWebApp.Application.Abstractions;
using CleanArchitectureWebApp.Domain.Entities;

namespace CleanArchitectureWebApp.Infrastructure.Services;

internal sealed class GreetingService : IGreetingService
{
    public Greeting GetGreeting()
    {
        return new Greeting("CleanArchitectureWebApp is running.",  "And here is a second");
    }
}
