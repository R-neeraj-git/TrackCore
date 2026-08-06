using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;
using TrackCore.Application.DTO;
using TrackCore.Application.Interfaces.Repositories;
using TrackCore.Application.Interfaces.Services;
using TrackCore.Domain.Entities;
using TrackCore.Domain.Exceptions;

namespace TrackCore.Infrastructure.Services
{
    public class ProjectService : IProjectService
    {
        private readonly IProjectRepository _projectRepository;
        private readonly ILogger<ProjectService> _logger;

        public ProjectService(IProjectRepository projectRepository, ILogger<ProjectService> logger)
        {
            _projectRepository = projectRepository;
            _logger = logger;
        }

        public async Task<ProjectDto> CreateProjectAsync(ProjectDto dto)
        {
            try
            {
                var project = MapToDbModel(dto);
                var created = await _projectRepository.AddProjectAsync(project);
                return MapToDto(created);
            }
            catch (ProjectPersistenceException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error while creating a project.");
                throw new ProjectPersistenceException("An unexpected error occurred while creating the project.", ex);
            }
        }

        public async Task<ProjectDto?> GetProjectByGuidAsync(Guid projectGuid)
        {
            try
            {
                var project = await _projectRepository.GetProjectByGuidAsync(projectGuid);
                return project is null ? null : MapToDto(project);
            }
            catch (ProjectPersistenceException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error while retrieving project '{ProjectGuid}'.", projectGuid);
                throw new ProjectPersistenceException("An unexpected error occurred while retrieving the project.", ex);
            }
        }

        public async Task<IEnumerable<ProjectDto>> GetAllProjectsAsync()
        {
            try
            {
                var projects = await _projectRepository.GetAllProjectsAsync();
                return projects.Select(MapToDto);
            }
            catch (ProjectPersistenceException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error while retrieving projects.");
                throw new ProjectPersistenceException("An unexpected error occurred while retrieving projects.", ex);
            }
        }

        public async Task<ProjectDto> UpdateProjectAsync(Guid projectGuid, ProjectDto dto)
        {
            try
            {
                var existing = await _projectRepository.GetProjectByGuidAsync(projectGuid)
                    ?? throw new ProjectNotFoundException(projectGuid);

                var updated = MapToDbModel(dto, existing);
                var saved = await _projectRepository.UpdateProjectAsync(updated);

                return MapToDto(saved);
            }
            catch (ProjectNotFoundException)
            {
                throw;
            }
            catch (ProjectPersistenceException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error while updating project '{ProjectGuid}'.", projectGuid);
                throw new ProjectPersistenceException("An unexpected error occurred while updating the project.", ex);
            }
        }

        public async Task DeleteProjectAsync(Guid projectGuid)
        {
            try
            {
                var existing = await _projectRepository.GetProjectByGuidAsync(projectGuid)
                    ?? throw new ProjectNotFoundException(projectGuid);

                await _projectRepository.DeleteProjectAsync(existing);
            }
            catch (ProjectNotFoundException)
            {
                throw;
            }
            catch (ProjectPersistenceException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error while deleting project '{ProjectGuid}'.", projectGuid);
                throw new ProjectPersistenceException("An unexpected error occurred while deleting the project.", ex);
            }
        }

        #region Mapping Helper Methods
        private static ProjectEntity MapToDbModel(ProjectDto dto)
        {
            return new ProjectEntity
            {
                ProjectGuid = Guid.NewGuid(),
                Name = dto.Name,
                Description = dto.Description,
                ProjectIcon = dto.ProjectIcon,
                Status = dto.Status,
                ProjectLead = dto.ProjectLead,
                StartDate = dto.StartDate,
                EndDate = dto.EndDate,
                DevelopmentHours = 0.00m,
                QaHours = 0.00m,
                DevopsHours = 0.00m
            };
        }

        private static ProjectEntity MapToDbModel(ProjectDto dto, ProjectEntity existing)
        {
            existing.Name = dto.Name;
            existing.Description = dto.Description;
            existing.ProjectIcon = dto.ProjectIcon;
            existing.Status = dto.Status;
            existing.ProjectLead = dto.ProjectLead;
            existing.StartDate = dto.StartDate;
            existing.EndDate = dto.EndDate;
            existing.DevelopmentHours = dto.DevelopmentHours ?? existing.DevelopmentHours;
            existing.QaHours = dto.QaHours ?? existing.QaHours;
            existing.DevopsHours = dto.DevopsHours ?? existing.DevopsHours;

            return existing;
        }

        private static ProjectDto MapToDto(ProjectEntity project)
        {
            return new ProjectDto
            {
                ProjectGuid = project.ProjectGuid,
                Name = project.Name,
                Description = project.Description,
                ProjectIcon = project.ProjectIcon,
                Status = project.Status,
                ProjectLead = project.ProjectLead,
                StartDate = project.StartDate,
                EndDate = project.EndDate,
                DevelopmentHours = project.DevelopmentHours,
                QaHours = project.QaHours,
                DevopsHours = project.DevopsHours
            };
        }
        #endregion
    }
}
