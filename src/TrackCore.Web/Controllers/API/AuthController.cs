using Microsoft.AspNetCore.Mvc;
using TrackCore.Application.DTO.Auth;
using TrackCore.Application.Interfaces.Auth;

namespace TrackCore.Web.Controllers.API
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly IAppMemberService _appMemberService;
        private readonly ILogger<AuthController> _logger;

        public AuthController(IAppMemberService appMemberService, ILogger<AuthController> logger)
        {
            _appMemberService = appMemberService;
            _logger = logger;
        }

        [HttpPost("register")]
        public async Task<ActionResult<AuthResultDto>> RegisterMemberAsync([FromBody] SignUpDto dto)
        {
            try
            {
                var result = await _appMemberService.RegisterMemberAsync(dto);

                if (!result.IsSuccess)
                {
                    return BadRequest(result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError($"[AuthController] Error in RegisterMemberAsync {ex.Message}", ex);
                throw;
            }
        }

        [HttpPost("login")]
        public async Task<ActionResult<AuthResultDto>> LoginAsync([FromBody] LoginDto dto)
        {
            try
            {
                var result = await _appMemberService.LoginMemberAsync(dto);

                if (!result.IsSuccess)
                {
                    return Unauthorized(result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError($"[AuthController] Error in LoginAsync {ex.Message}", ex);
                throw;
            }
        }

        [HttpPost("logout")]
        public async Task<IActionResult> LogoutAsync()
        {
            try
            {
                await _appMemberService.LogoutMemberAsync();
                return Ok();
            }
            catch (Exception ex)
            {
                _logger.LogError($"[AuthController] Error in LogoutAsync {ex.Message}", ex);
                throw;
            }
        }
    }
}
