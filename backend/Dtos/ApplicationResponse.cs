namespace backend.Dtos;

public class ApplicationResponse
{
    public int Id { get; set; }
    public int Number { get; set; }
    public string Title { get; set; } = "";
    public string Description { get; set; } = "";
    public int PostId { get; set; }
    public string Status { get; set; } = "";
    public int? HrId { get; set; }
}
