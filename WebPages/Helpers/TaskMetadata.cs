namespace InnovateTaskManager.WebPages.Helpers;

public static class TaskMetadata
{
    public static readonly IReadOnlyDictionary<int, string> Statuses = new Dictionary<int, string>
    {
        [1] = "To do",
        [2] = "In progress",
        [3] = "Review",
        [4] = "Done",
        [5] = "Blocked"
    };

    public static readonly IReadOnlyDictionary<int, string> Priorities = new Dictionary<int, string>
    {
        [1] = "Low",
        [2] = "Normal",
        [3] = "High",
        [4] = "Critical",
        [5] = "Urgent"
    };

    public static string StatusName(int value)
    {
        return Statuses.TryGetValue(value, out var name) ? name : "Unknown";
    }

    public static string PriorityName(int value)
    {
        return Priorities.TryGetValue(value, out var name) ? name : "Unknown";
    }
}
