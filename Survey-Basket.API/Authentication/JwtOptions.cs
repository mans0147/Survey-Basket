using System.ComponentModel.DataAnnotations;

namespace Survey_Basket.API.Authentication;

public class JwtOptions
{
    public static string SectionName = "Jwt";

    [Required]
    public string Key { get; init; } = string.Empty;

    [Required]
    public string Issuer { get; init; } = string.Empty;

    [Required]
    public string Audience { get; init; } = string.Empty;

    [Range(5, int.MaxValue)]
    public int ExpirationInMinutes { get; init; }
}