using backend.Services;
using Microsoft.AspNetCore.Mvc;

namespace backend.Controllers;

[ApiController]
[Route("api/applications")]
public class ApplicationsController : ControllerBase
{
    public ApplicationsController(IApplicationService applications)
    {
        ArgumentNullException.ThrowIfNull(applications);
    }
}
