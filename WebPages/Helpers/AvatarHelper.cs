namespace InnovateTaskManager.WebPages.Helpers;

public static class AvatarHelper
{
    public static string Initials(string? name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            return "?";
        }

        var parts = name
            .Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Take(2)
            .Select(x => char.ToUpperInvariant(x[0]).ToString())
            .ToArray();

        return parts.Length == 0 ? "?" : string.Concat(parts);
    }
}
