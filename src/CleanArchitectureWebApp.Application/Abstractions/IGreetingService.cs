using CleanArchitectureWebApp.Domain.Entities;

namespace CleanArchitectureWebApp.Application.Abstractions;

public interface IGreetingService
{
    Greeting GetGreeting();
}
