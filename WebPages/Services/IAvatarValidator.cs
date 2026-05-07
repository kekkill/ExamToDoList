namespace InnovateTaskManager.WebPages.Services;

public interface IAvatarValidator
{
    string? Validate(IFormFile? file);
}
