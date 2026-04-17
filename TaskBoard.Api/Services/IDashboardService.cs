using TaskBoard.Api.DTOs;

namespace TaskBoard.Api.Services;

public interface IDashboardService
{
    Task<DashboardResponse> GetDashboardDataAsync();
}