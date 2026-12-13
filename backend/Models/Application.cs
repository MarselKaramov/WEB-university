namespace backend.Models;

public class Application
{
    public int Id { get; set; }
    public int Number { get; set; }
    public string Title { get; set; } = "";
    public string Description { get; set; } = "";
    public int PostId { get; set; }
    public int DepartmentId { get; set; }
    public string Status { get; set; } = "New";
    public DateTime CreatedAt { get; set; }
    public int CreatedByUserId { get; set; }
    public int? AssigneeUserId { get; set; }
}
