using TaskBoard.Api.DTOs;

namespace TaskBoard.Api.Services;

public interface IProjectService
{
    Task<IEnumerable<ProjectResponse>> GetAllProjectsAsync();
    Task<ProjectDetailResponse?> GetProjectByIdAsync(int id);
    Task<ProjectResponse> CreateProjectAsync(CreateProjectRequest request);
    Task<ProjectResponse?> UpdateProjectAsync(int id, UpdateProjectRequest request);
    Task<bool> DeleteProjectAsync(int id);
}