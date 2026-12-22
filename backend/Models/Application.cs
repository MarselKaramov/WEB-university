namespace backend.Models;

public class Application
{
    public int Id { get; set; }
    public int Number { get; set; }
    public string Title { get; set; } = "";
    public string Description { get; set; } = "";
    public int PostId { get; set; }
    public int DepartmentId { get; set; }
    public int StatusId { get; set; }
    public ApplicationStatus? Status { get; set; }
    public DateTime CreatedAt { get; set; }
    public int CreatedByUserId { get; set; }
    public int? AssigneeUserId { get; set; }
}
