using BergeBulk.Modules.Users.Application.Projection;
using BergeBulk.Modules.Vessel.Application.DTOs;
using BergeBulk.Modules.Vessel.Application.Projection;
using BergeBulk.Shared.Base.DTOs;

namespace BergeBulk.Modules.Vessel.Domain.Interfaces
{
    public interface IVesselRepository
    {
        Task<List<VesselSingleChartProjection>> GetVesselSingleChart(VesselChartFilterDto filter);
        Task<List<VesselListVesselProjection>> GetListVessel(VesselChartFilterDto queryParameter);
        Task<List<VesselNameDropdownProjection>> GetVesselNameDropdown(GlobalFilterDto vesselName);
        Task<List<VesselShipyardDropdownProjection>> GetVesselShipyardDropdown(GlobalFilterDto shipyardName);
        Task<List<VesselTypeDropdownProjection>> GetVesselTypeDropdown(GlobalFilterDto vesselType);
        Task<List<VesselFleetGroupDropdownProjection>> GetFleetGroupDropdown(GlobalFilterDto fleetGroup);
        Task<VesselDetailsProjection> GetVesselDetails(VesselDetailsParameterDto paramter);
        Task<VesselSafetyDetailsProjection> GetVesselSafetyDetails(VesselDetailsParameterDto paramter);
        Task<List<CostOpexProjection>> GetVesselCostDetails(VesselCostDetailsParameterDto parameter);
        Task<VesselReliabilityDetailsProjection> GetVesselReliabilityDetails(VesselDetailsParameterDto parameter);
        Task<VesselQualityDetailsProjection> GetVesselQualityDetails(VesselDetailsParameterDto parameter);
        Task<List<VesselSeriesDropdownProjection>> GetVesselSeriesDropdown(SeriesDropdownDto series);
        Task<List<SafetyWeightProjection>> GetVesselDetailsWeight(List<string> weightList, string vesselConfigTableKey);
        Task<VesselOverallValueProjection> GetOverallValue(VesselChartFilterDto filter);
        Task<List<VesselAverageChartProjection>> GetAvgValue(SeriesDropdown series, VesselChartFilterDto filter);
        Task<VesselAverageChartProjection> GetOtherAvgValue(SeriesDropdown series, VesselChartFilterDto filter);
        Task<List<AverageVesselKpiProjection>> GetAverageVesselKpiValue(VesselChartFilterDto filter);
        Task<List<AverageVesselKpiChartProjection>> GetAverageVesselKpiChart(VesselChartFilterDto filter);

    }
}
