namespace InnovateTaskManager.WebPages.Services;

public sealed class AvatarValidator : IAvatarValidator
{
    private static readonly HashSet<string> AllowedContentTypes = new(StringComparer.OrdinalIgnoreCase)
    {
        "image/png",
        "image/jpeg",
        "image/webp"
    };

    public string? Validate(IFormFile? file)
    {
        if (file is null || file.Length == 0)
        {
            return null;
        }

        if (file.Length > 2 * 1024 * 1024)
        {
            return "Avatar must be smaller than 2 MB.";
        }

        if (!AllowedContentTypes.Contains(file.ContentType))
        {
            return "Avatar must be PNG, JPG, or WEBP.";
        }

        return null;
    }
}
