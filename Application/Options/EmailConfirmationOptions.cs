namespace Application.Options;

public sealed class EmailConfirmationOptions
{
    public const string SectionName = "EmailConfirmation";

    public string PublicBaseUrl { get; set; } = string.Empty;
}
