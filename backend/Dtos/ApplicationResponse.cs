using System.Text.Json.Serialization;

namespace backend.Dtos;

public class ApplicationResponse
{
    public int Id { get; set; }
    public int Number { get; set; }
    public string Title { get; set; } = "";
    public string Description { get; set; } = "";

    [JsonPropertyName("post_id")]
    public int PostId { get; set; }
    public string Status { get; set; } = "";
    public int? AssigneeUserId { get; set; }
}
