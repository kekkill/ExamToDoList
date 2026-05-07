namespace InnovateTaskManager.WebPages.Models;

public class TaskViewModel
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string? Description { get; set; }
    public DateTime? DueDate { get; set; }
    public int Status { get; set; }
    public int Priority { get; set; }
    public int EmployeeId { get; set; }
    public string EmployeeName { get; set; } = "";
}