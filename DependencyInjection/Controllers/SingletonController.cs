using DependencyInjection.Services;
using Microsoft.AspNetCore.Mvc;

namespace DependencyInjection.Controllers;

[ApiController]
[Route("/api/[controller]")]
public class SingletonController : ControllerBase
{
    private readonly ISingletonService singletonService;
    private readonly ISingletonService singletonService2;

    public SingletonController(ISingletonService singletonService, ISingletonService singletonService2)
    {
        this.singletonService = singletonService;
        this.singletonService2 = singletonService2;
    }

    [HttpGet]
    public IActionResult Get() {
        return Ok( new
        {
            SingletonId_1 = singletonService.GetGuid(),
            SingletonId_2 = singletonService2.GetGuid() + ": Se usa la misma instancia en todo la aplicacion."
        });
    }
}