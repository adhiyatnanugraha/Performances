using BergeBulk.Modules.User.Application.Interfaces;
using BergeBulk.Shared.Base.DTOs;
using BergeBulk.Shared.Helpers.Responses;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using BergeBulk.Modules.User.Application.DTOs;

namespace BergeBulk.Modules.User.API.Controllers
{
    [Authorize]
    [ApiController]
    [Route("user")]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly ILogger<UserController> _logger;

        public UserController(IUserService userService, ILogger<UserController> logger)
        {
            _userService = userService;
            _logger = logger;
        }

        [HttpGet("manager-dropdown")]
        public async Task<ActionResult<ApiResponse<List<DropdownDto>>>> GetManagerDropdown([FromQuery] GlobalFilterDto dto)
        {
            try
            {
                var data = await _userService.GetManagerDropdown(dto);
                var response = ApiResponse<List<DropdownDto>>.Success(data, "Data retrieved successfully");
                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to retrieve data.");
                var errorResponse = ApiResponse<string>.Fail(null, "Failed to retrieve data");
                return StatusCode(500, errorResponse);
            }
        }

        [HttpGet("superintendent-dropdown")]
        public async Task<ActionResult<ApiResponse<List<DropdownDto>>>> GetSuperintendentDropdown([FromQuery] GlobalFilterDto dto)
        {
            try
            {
                var data = await _userService.GetSuperintendentDropdown(dto);
                var response = ApiResponse<List<DropdownDto>>.Success(data, "Data retrieved successfully");
                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to retrieve data.");
                var errorResponse = ApiResponse<string>.Fail(null, "Failed to retrieve data");
                return StatusCode(500, errorResponse);
            }
        }

        [HttpGet("series-dropdown")]
        public async Task<ActionResult<ApiResponse<List<DropdownDto>>>> GetSeriesDropdown([FromQuery] SeriesDropdownDto dto)
        {
            if (!Enum.IsDefined(typeof(UserSeriesType), dto.Type))
            {
                var validValues = string.Join(", ", Enum.GetNames(typeof(UserSeriesType)));
                return BadRequest(ApiResponse<string>.Fail(null, $"Invalid type '{dto.Type}'. Must be one of: {validValues}"));
            }

            try
            {
                var data = await _userService.GetUserSeriesDropdown(dto);
                _logger.LogInformation("Raw query: {QueryString}", HttpContext.Request.QueryString.ToString());
                var response = ApiResponse<List<DropdownDto>>.Success(data, "Data retrieved successfully");
                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to retrieve series dropdown");
                var errorResponse = ApiResponse<string>.Fail(null, "Failed to retrieve dropdown data");
                return StatusCode(500, errorResponse);
            }
        }
    }
}
