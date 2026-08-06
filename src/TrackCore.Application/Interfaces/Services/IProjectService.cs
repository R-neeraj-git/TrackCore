using System;
using System.Collections.Generic;
using System.Text;
using TrackCore.Application.DTO;

namespace TrackCore.Application.Interfaces.Services
{
    public interface IProjectService
    {
        Task<ProjectDto> CreateProjectAsync(ProjectDto createProjectDto);
        Task<ProjectDto?> GetProjectByGuidAsync(Guid projectGuid);
        Task<IEnumerable<ProjectDto>> GetAllProjectsAsync();
        Task<ProjectDto> UpdateProjectAsync(Guid projectGuid, ProjectDto updateProjectDto);
        Task DeleteProjectAsync(Guid projectGuid);
    }
}
