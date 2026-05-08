namespace Api.Infrastructure.Options;

public sealed class InternalServiceOptions
{
    public const string SectionName = "InternalService";

    public string ApiKey { get; set; } = string.Empty;
}