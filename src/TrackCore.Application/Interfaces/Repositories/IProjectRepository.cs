using System;
using System.Collections.Generic;
using System.Text;
using TrackCore.Domain.Entities;

namespace TrackCore.Application.Interfaces.Repositories
{
    public interface IProjectRepository
    {
        Task<ProjectEntity> AddProjectAsync(ProjectEntity project);
        Task<ProjectEntity?> GetProjectByGuidAsync(Guid projectGuid);
        Task<IEnumerable<ProjectEntity>> GetAllProjectsAsync();
        Task<ProjectEntity> UpdateProjectAsync(ProjectEntity project);
        Task DeleteProjectAsync(ProjectEntity project);
    }
}
