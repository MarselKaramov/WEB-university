using System.Text.Json.Serialization;

namespace backend.Dtos;

public class CreateApplicationRequest
{
    public string? Title { get; set; }
    public string? Description { get; set; }

    [JsonPropertyName("post_id")]
    public int PostId { get; set; }
}
