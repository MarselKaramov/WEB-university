namespace backend.Auth;

public class JwtOptions
{
    public const string SectionName = "Jwt";

    public string Issuer { get; set; } = "course-applications";
    public string Audience { get; set; } = "course-applications";
    public string Key { get; set; } = "";
}
