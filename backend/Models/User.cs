namespace backend.Models;

public class User
{
    public int Id { get; set; }
    public string Login { get; set; } = "";
    public string PasswordHash { get; set; } = "";
    public string FullName { get; set; } = "";
    public int RoleId { get; set; }
    public int DepartmentId { get; set; }
}
