using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;
using TrackCore.Application.Interfaces.Repositories;
using TrackCore.Domain.Entities;
using TrackCore.Domain.Exceptions;
using TrackCore.Infrastructure.Data;
using Umbraco.Cms.Persistence.EFCore.Scoping;

namespace TrackCore.Infrastructure.Repositories
{
    public class ProjectRepository : IProjectRepository
    {
        private readonly IEFCoreScopeProvider<TrackCoreDbContext> _scopeProvider;
        private readonly ILogger<ProjectRepository> _logger;

        public ProjectRepository(IEFCoreScopeProvider<TrackCoreDbContext> scopeProvider, ILogger<ProjectRepository> logger)
        {
            _scopeProvider = scopeProvider;
            _logger = logger;
        }

        public async Task<ProjectEntity> AddProjectAsync(ProjectEntity project)
        {
            try
            {
                using IEfCoreScope<TrackCoreDbContext> scope = _scopeProvider.CreateScope();

                await scope.ExecuteWithContextAsync<Task>(async db =>
                {
                    await db.Projects.AddAsync(project);
                    await db.SaveChangesAsync();
                });

                scope.Complete();
                return project;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to add project '{ProjectName}'.", project.Name);
                throw new ProjectPersistenceException("Failed to create the project.", ex);
            }
        }

        public async Task<ProjectEntity?> GetProjectByGuidAsync(Guid projectGuid)
        {
            try
            {
                using IEfCoreScope<TrackCoreDbContext> scope = _scopeProvider.CreateScope();

                ProjectEntity? project = await scope.ExecuteWithContextAsync(async db =>
                    await db.Projects.FirstOrDefaultAsync(p => p.ProjectGuid == projectGuid));

                scope.Complete();
                return project;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to retrieve project '{ProjectGuid}'.", projectGuid);
                throw new ProjectPersistenceException("Failed to retrieve the project.", ex);
            }
        }

        public async Task<IEnumerable<ProjectEntity>> GetAllProjectsAsync()
        {
            try
            {
                using IEfCoreScope<TrackCoreDbContext> scope = _scopeProvider.CreateScope();

                IEnumerable<ProjectEntity> projects = await scope.ExecuteWithContextAsync(async db =>
                    await db.Projects.AsNoTracking().ToListAsync());

                scope.Complete();
                return projects;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to retrieve project list.");
                throw new ProjectPersistenceException("Failed to retrieve projects.", ex);
            }
        }

        public async Task<ProjectEntity> UpdateProjectAsync(ProjectEntity project)
        {
            try
            {
                using IEfCoreScope<TrackCoreDbContext> scope = _scopeProvider.CreateScope();

                await scope.ExecuteWithContextAsync<Task>(async db =>
                {
                    db.Projects.Update(project);
                    await db.SaveChangesAsync();
                });

                scope.Complete();
                return project;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to update project '{ProjectGuid}'.", project.ProjectGuid);
                throw new ProjectPersistenceException("Failed to update the project.", ex);
            }
        }

        public async Task DeleteProjectAsync(ProjectEntity project)
        {
            try
            {
                using IEfCoreScope<TrackCoreDbContext> scope = _scopeProvider.CreateScope();

                await scope.ExecuteWithContextAsync<Task>(async db =>
                {
                    db.Projects.Remove(project);
                    await db.SaveChangesAsync();
                });

                scope.Complete();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to delete project '{ProjectGuid}'.", project.ProjectGuid);
                throw new ProjectPersistenceException("Failed to delete the project.", ex);
            }
        }
    }
}
