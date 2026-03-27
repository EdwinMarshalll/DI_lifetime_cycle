using DependencyInjection.Services;
using Microsoft.AspNetCore.Mvc;

namespace DependencyInjection.Controllers;

[ApiController]
[Route("/api/[controller]")]
public class TransientController : ControllerBase
{
    private readonly ITransientService transientService;
    private readonly ITransientService transientService2;

    public TransientController(ITransientService transientService, ITransientService transientService2)
    {
        this.transientService = transientService;
        this.transientService2 = transientService2;
    }

    [HttpGet]
    public IActionResult Get(){
        var instanceGuid1 = transientService.GetGuid();
        var instanceGuid2 = transientService2.GetGuid();
        return Ok(new
        {
            Transient1 = instanceGuid1,
            Transient2 = instanceGuid2 + ": X -> son diferentes guids verificando que se regresan diferentes instancias al solicitarlas"
        });
    }
}