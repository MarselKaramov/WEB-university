namespace backend.Models;

public class Application
{
    public int Id { get; set; }
    public int Number { get; set; }
    public string Title { get; set; } = "";
    public string Description { get; set; } = "";
    public int PostId { get; set; }
    public string Status { get; set; } = "New";
    public int? AssigneeUserId { get; set; }
}
