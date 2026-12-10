using backend.Dtos;
using backend.Services;
using Microsoft.AspNetCore.Mvc;

namespace backend.Controllers;

[ApiController]
[Route("api/applications")]
public class ApplicationsController : ControllerBase
{
    private readonly IApplicationService _applications;

    public ApplicationsController(IApplicationService applications)
    {
        _applications = applications;
    }

    [HttpGet]
    public List<ApplicationResponse> GetAll()
    {
        return _applications.GetAll();
    }

    [HttpGet("{id:int}")]
    public ApplicationResponse Get(int id)
    {
        return _applications.Get(id);
    }

    [HttpPost]
    public ActionResult<ApplicationResponse> Create(CreateApplicationRequest request)
    {
        var created = _applications.Create(request);
        return Created($"/api/applications/{created.Id}", created);
    }

    [HttpPatch("{id:int}/hr")]
    public ApplicationResponse AssignHr(int id, AssignHrRequest request)
    {
        return _applications.AssignHr(id, request);
    }

    [HttpPatch("{id:int}/status")]
    public ApplicationResponse ChangeStatus(int id, ChangeStatusRequest request)
    {
        return _applications.ChangeStatus(id, request);
    }
}
