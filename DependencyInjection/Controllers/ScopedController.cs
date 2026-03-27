using DependencyInjection.Services;
using Microsoft.AspNetCore.Mvc;

namespace DependencyInjection.Controllers;

[ApiController]
[Route("/api/[controller]")]
public class ScopedController : ControllerBase
{
    private readonly IScopedService scopedService;
    private readonly IScopedService scopedService2;
    private readonly ITransientService transientService;
    private readonly ITransientService transientService2;

    public ScopedController(
        IScopedService scopedService, 
        IScopedService scopedService2, 
        ITransientService transientService, 
        ITransientService transientService2)
    {
        this.scopedService = scopedService;
        this.scopedService2 = scopedService2;
        this.transientService = transientService;
        this.transientService2 = transientService2;
    }   

    [HttpGet]
    public IActionResult Get()
    {
        return Ok(
            new
            {
                transient_1 = transientService.GetGuid(),
                transient_2 = transientService2.GetGuid(),
                scoped1 = scopedService.GetGuid(),
                scoped2 = scopedService2.GetGuid() + ": En scoped, siempre se regresa la misma instancia dentro de la misma peticion HTTP, a difrencia de TRansiente que nos regresa instancias diferentes, aun siendo dentro de la mis peticion"
            }
        );
    }
}