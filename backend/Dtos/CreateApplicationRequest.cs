namespace backend.Dtos;

public class CreateApplicationRequest
{
    public string? Title { get; set; }
    public string? Description { get; set; }
    public int PostId { get; set; }
}
