namespace backend.Dtos;

public class ProfileResponse
{
    public int Id { get; set; }
    public string Login { get; set; } = "";
    public string FullName { get; set; } = "";
    public string Role { get; set; } = "";
    public string RoleName { get; set; } = "";
    public string DepartmentName { get; set; } = "";
    public int AssignedCount { get; set; }
    public List<ApplicationResponse> Applications { get; set; } = [];
}
