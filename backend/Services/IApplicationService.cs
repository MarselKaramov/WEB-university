using backend.Dtos;

namespace backend.Services;

public interface IApplicationService
{
    List<ApplicationResponse> GetAll();
    ApplicationResponse Get(int id);
    ApplicationResponse Create(CreateApplicationRequest request);
    ApplicationResponse Assign(int id, AssignRequest request);
    ApplicationResponse ChangeStatus(int id, ChangeStatusRequest request);
}
