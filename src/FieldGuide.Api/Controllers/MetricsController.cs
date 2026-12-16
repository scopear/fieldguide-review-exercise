using FieldGuide.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace FieldGuide.Api.Controllers;

[ApiController]
[Route("api/metrics")]
public class MetricsController : ControllerBase
{
    [HttpGet]
    public Dictionary<string, int> Get() => MetricsCollector.Snapshot();
}
