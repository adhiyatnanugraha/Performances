using BergeBulk.Modules.Users.Application.Projection;
using BergeBulk.Modules.Vessel.Application.DTOs;
using BergeBulk.Shared.Base.DTOs;

namespace BergeBulk.Modules.Vessel.Application.Interfaces
{
    public interface IVesselService
    {
        Task<List<VesselDto>> GetVesselChartData(VesselChartFilterDto filter);
        Task<VesselListVesselDataDto> GetLisstVesselData(VesselChartFilterDto filter);
        Task<List<DropdownDto>> GetVesselNameDropdown(GlobalFilterDto vesselName);
        Task<List<DropdownDto>> GetVesselShipyardDropdown(GlobalFilterDto shipyardName);
        Task<List<DropdownDto>> GetVesselTypeDropdown(GlobalFilterDto vesselType);
        Task<List<DropdownDto>> GetFleetGroupDropdown(GlobalFilterDto fleetGroup);
        Task<List<DropdownDto>> GetVesselSeriesDropdown(SeriesDropdownDto seriesType);
        Task<VesselDetailsDto> GetVesselDetails(VesselDetailsParameterDto parameter);
        Task<VesselDetailsSafetyDto> GetVesselSafetyDetails(VesselDetailsParameterDto parameter);
        Task<VesselDetailsCostDto> GetVesselCostDetails(VesselCostDetailsParameterDto parameter);
        Task<VesselDetailsReliabilityDto> GetVesselReliabilityDetails(VesselDetailsParameterDto parameter);
        Task<VesselDetailsQualityDto> GetVesselQualityDetails(VesselDetailsParameterDto parameter);
        Task<List<VesselDto>> GetOverallValue(VesselChartFilterDto filter);
    }
}
