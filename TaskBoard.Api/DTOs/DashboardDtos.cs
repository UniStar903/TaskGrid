namespace TaskBoard.Api.DTOs;

public class DashboardResponse
{
    public int TotalProjects { get; set; }
    public Dictionary<string, int> TasksByStatus { get; set; } = new();
    public int OverdueTasks { get; set; }
    public int DueWithin7Days { get; set; }
}