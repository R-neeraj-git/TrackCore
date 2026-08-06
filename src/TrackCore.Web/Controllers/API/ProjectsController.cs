using Microsoft.AspNetCore.Mvc;
using TrackCore.Application.DTO;
using TrackCore.Application.Interfaces.Services;
using TrackCore.Domain.Exceptions;

namespace TrackCore.Web.Controllers.API
{
    [ApiController]
    [Route("api/projects")]
    public class ProjectsController : ControllerBase
    {
        private readonly IProjectService _projectService;
        private readonly ILogger<ProjectsController> _logger;

        public ProjectsController(IProjectService projectService, ILogger<ProjectsController> logger)
        {
            _projectService = projectService;
            _logger = logger;
        }

        [HttpPost("createproject")]
        public async Task<ActionResult<ProjectDto>> CreateProject([FromBody] ProjectDto dto)
        {
            try
            {
                var result = await _projectService.CreateProjectAsync(dto);
                return CreatedAtAction(nameof(GetProjectByGuid), new { projectGuid = result.ProjectGuid }, result);
            }
            catch (ProjectPersistenceException ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unhandled error creating a project.");
                return StatusCode(StatusCodes.Status500InternalServerError, new { message = "An unexpected error occurred." });
            }
        }

        [HttpGet("getbyid")]
        public async Task<ActionResult<ProjectDto>> GetProjectByGuid(Guid projectGuid)
        {
            try
            {
                var result = await _projectService.GetProjectByGuidAsync(projectGuid);
                return result is null ? NotFound() : Ok(result);
            }
            catch (ProjectPersistenceException ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unhandled error retrieving project '{ProjectGuid}'.", projectGuid);
                return StatusCode(StatusCodes.Status500InternalServerError, new { message = "An unexpected error occurred." });
            }
        }

        [HttpGet("getallprojects")]
        public async Task<ActionResult<IEnumerable<ProjectDto>>> GetAllProjects()
        {
            try
            {
                var results = await _projectService.GetAllProjectsAsync();
                return Ok(results);
            }
            catch (ProjectPersistenceException ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unhandled error retrieving projects.");
                return StatusCode(StatusCodes.Status500InternalServerError, new { message = "An unexpected error occurred." });
            }
        }

        [HttpPut("updateproject")]
        public async Task<ActionResult<ProjectDto>> UpdateProject(Guid projectGuid, [FromBody] ProjectDto dto)
        {
            try
            {
                var result = await _projectService.UpdateProjectAsync(projectGuid, dto);
                return Ok(result);
            }
            catch (ProjectNotFoundException ex)
            {
                _logger.LogWarning("Update failed - {Message}", ex.Message);
                return NotFound(new { message = ex.Message });
            }
            catch (ProjectPersistenceException ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unhandled error updating project '{ProjectGuid}'.", projectGuid);
                return StatusCode(StatusCodes.Status500InternalServerError, new { message = "An unexpected error occurred." });
            }
        }

        [HttpDelete("deleteproject")]
        public async Task<IActionResult> DeleteProject(Guid projectGuid)
        {
            try
            {
                await _projectService.DeleteProjectAsync(projectGuid);
                return NoContent();
            }
            catch (ProjectNotFoundException ex)
            {
                _logger.LogWarning("Delete failed - {Message}", ex.Message);
                return NotFound(new { message = ex.Message });
            }
            catch (ProjectPersistenceException ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unhandled error deleting project '{ProjectGuid}'.", projectGuid);
                return StatusCode(StatusCodes.Status500InternalServerError, new { message = "An unexpected error occurred." });
            }
        }
    }
}
