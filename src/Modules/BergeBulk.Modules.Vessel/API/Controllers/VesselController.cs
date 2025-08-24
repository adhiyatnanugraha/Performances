using BergeBulk.Modules.Vessel.Application.DTOs;
using BergeBulk.Modules.Vessel.Application.Interfaces;
using BergeBulk.Shared.Base.DTOs;
using BergeBulk.Shared.Helpers.Responses;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace BergeBulk.Modules.Vessel.API.Controllers
{
    [Authorize]
    [ApiController]
    [Route("vessel")]
    public class VesselController : ControllerBase
    {
        private readonly IVesselService _vesselKpiService;
        private readonly ILogger<VesselController> _logger;

        public VesselController(IVesselService vesselKpiService, IConfiguration configuration, ILogger<VesselController> logger)
        {
            _vesselKpiService = vesselKpiService;
            _logger = logger;
        }

        [HttpGet("chart")]
        public async Task<IActionResult> GetVesselKpiChartData([FromQuery] VesselChartFilterDto vesselKpiChartFilterDto)
        {
            try
            {
                var data = await _vesselKpiService.GetVesselChartData(vesselKpiChartFilterDto);
                var response = ApiResponse<List<VesselDto>>.Success(data, "Data retrieved successfully");
                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to retrieve data.");
                var errorResponse = ApiResponse<string>.Fail(null, "Failed to retrieve data");
                return StatusCode(500, errorResponse);
            }
        }

        [HttpGet("list")]
        public async Task<ActionResult<ApiResponse<VesselListVesselDataDto>>> GetListVesselKpiData([FromQuery] VesselChartFilterDto vesselKpiChartFilterDto)
        {
            try
            {
                var data = await _vesselKpiService.GetLisstVesselData(vesselKpiChartFilterDto);
                var response = ApiResponse<VesselListVesselDataDto>.Success(data, "Data retrieved successfully");
                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to retrieve data.");
                var errorResponse = ApiResponse<string>.Fail(null, "Failed to retrieve data");
                return StatusCode(500, errorResponse);
            }
        }

        [HttpGet("vessel-name-dropdown")]
        public async Task<ActionResult<ApiResponse<List<DropdownDto>>>> GetVesselNameDropdown([FromQuery] GlobalFilterDto dto)
        {
            try
            {
                var data = await _vesselKpiService.GetVesselNameDropdown(dto);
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

        [HttpGet("shipyard-dropdown")]
        public async Task<ActionResult<ApiResponse<List<DropdownDto>>>> GetVesselShipyardDropdown([FromQuery] GlobalFilterDto dto)
        {
            try
            {
                var data = await _vesselKpiService.GetVesselShipyardDropdown(dto);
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

        [HttpGet("fleet-group-dropdown")]
        public async Task<ActionResult<ApiResponse<List<DropdownDto>>>> GetFleetGroupDropdown([FromQuery] GlobalFilterDto dto)
        {
            try
            {
                var data = await _vesselKpiService.GetFleetGroupDropdown(dto);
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
            if (!Enum.IsDefined(typeof(VesselSeriesType), dto.Type))
            {
                var validValues = string.Join(", ", Enum.GetNames(typeof(VesselSeriesType)));
                return BadRequest(ApiResponse<string>.Fail(null, $"Invalid type '{dto.Type}'. Must be one of: {validValues}"));
            }

            try
            {
                var data = await _vesselKpiService.GetVesselSeriesDropdown(dto);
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


        [HttpGet("vessel-type-dropdown")]
        public async Task<ActionResult<ApiResponse<List<DropdownDto>>>> GetVesselTypeDropdown([FromQuery] GlobalFilterDto dto)
        {
            try
            {
                var data = await _vesselKpiService.GetVesselTypeDropdown(dto);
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

        [HttpGet("details")]
        public async Task<ActionResult<ApiResponse<VesselDetailsDto>>> GetVesselDetails([FromQuery] VesselDetailsParameterDto paramter)
        {
            try
            {
                var data = await _vesselKpiService.GetVesselDetails(paramter);
                var response = ApiResponse<VesselDetailsDto>.Success(data, "Data retrieved successfully");
                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to retrieve data.");
                var errorResponse = ApiResponse<string>.Fail(null, "Failed to retrieve data");
                return StatusCode(500, errorResponse);
            }
        }

        [HttpGet("quality-details")]
        public async Task<ActionResult<ApiResponse<VesselDetailsQualityDto>>> GetVesselQualityDetails([FromQuery] VesselDetailsParameterDto parameter)
        {
            try
            {
                var data = await _vesselKpiService.GetVesselQualityDetails(parameter);
                var response = ApiResponse<VesselDetailsQualityDto>.Success(data, "Data retrieved successfully");
                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to retrieve data.");
                var errorResponse = ApiResponse<string>.Fail(null, "Failed to retrieve data");
                return StatusCode(500, errorResponse);
            }
        }

        [HttpGet("safety-details")]
        public async Task<ActionResult<ApiResponse<VesselDetailsSafetyDto>>> GetVesselSafetyDetails([FromQuery] VesselDetailsParameterDto paramter)
        {
            try
            {
                VesselDetailsSafetyDto data = await _vesselKpiService.GetVesselSafetyDetails(paramter);
                var response = ApiResponse<VesselDetailsSafetyDto>.Success(data, "Data retrieved successfully");
                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to retrieve data.");
                var errorResponse = ApiResponse<string>.Fail(null, "Failed to retrieve data");
                return StatusCode(500, errorResponse);
            }
        }

        [HttpGet("cost-details")]
        public async Task<ActionResult<ApiResponse<VesselDetailsCostDto>>> GetVesselCostDetailsCost([FromQuery] VesselCostDetailsParameterDto paramter)
        {
            try
            {
                VesselDetailsCostDto data = await _vesselKpiService.GetVesselCostDetails(paramter);
                var response = ApiResponse<VesselDetailsCostDto>.Success(data, "Data retrieved successfully");
                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to retrieve data.");
                var errorResponse = ApiResponse<string>.Fail(null, "Failed to retrieve data");
                return StatusCode(500, errorResponse);
            }
        }

        [HttpGet("reliability-details")]
        public async Task<ActionResult<ApiResponse<VesselDetailsReliabilityDto>>> GetVesselReliabilityDetails([FromQuery] VesselDetailsParameterDto parameter)
        {
            try
            {
                VesselDetailsReliabilityDto data = await _vesselKpiService.GetVesselReliabilityDetails(parameter);
                var response = ApiResponse<VesselDetailsReliabilityDto>.Success(data, "Data retrieved succesfully");
                return Ok(response);
            }

            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to retrieve data.");
                var errorResponse = ApiResponse<VesselDetailsReliabilityDto>.Success(null, "Failed to retrieved data");
                return StatusCode(500, errorResponse);
            }
        }
    }
}
