using backend.Dtos;

namespace backend.Services;

public interface IApplicationService
{
    List<ApplicationResponse> GetAll();
    ApplicationResponse Get(int id);
    ApplicationResponse Create(CreateApplicationRequest request);
    ApplicationResponse AssignHr(int id, AssignHrRequest request);
    ApplicationResponse ChangeStatus(int id, ChangeStatusRequest request);
}
