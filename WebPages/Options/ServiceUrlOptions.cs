namespace InnovateTaskManager.WebPages.Options;

public sealed class ServiceUrlOptions
{
    public const string SectionName = "ServiceUrls";

    public string Api { get; init; } = string.Empty;

    public string Auth { get; init; } = string.Empty;
}