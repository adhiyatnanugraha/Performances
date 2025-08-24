using System.ComponentModel;
using BergeBulk.Shared.Base.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace BergeBulk.Modules.Vessel.Application.DTOs
{
    public class VesselDto
    {
        public string Name { get; set; }
        public List<string> LabelValue { get; set; }
        public List<decimal> Value { get; set; }
        public List<decimal> PercentageValue { get; set; }
    }

    public class VesselListVesselDataDto
    {
        public decimal? Average { get; set; }
        public List<VesselDataDto> Vessels { get; set; }
    }


    public class VesselDataDto
    {
        public int VesselId { get; set; }
        public string VesselName { get; set; }
        public decimal? Value { get; set; }
    }

    public class VesselChartFilterDto
    {
        public DashboardType DashboardType { get; set; }
        public KpiType KpiType { get; set; }
        public string? SpesificKpiTypeValue { get; set; } // for spesific KpiType === SpesificKpiType
        public string Year { get; set; }
        public ChartTypeVessel? ChartType { get; set; }
        public string? Theme { get; set; }
        public SeriesDropdown? SeriesType { get; set; }
        public List<string>? Series { get; set; }
        public List<string>? VesselNameGroupChart { get; set; }
        public List<string>? VesselType { get; set; }
        public List<string>? VesselManager { get; set; }
        public List<string>? VesselSuperintendent { get; set; }
        public List<string>? VesselShipyard { get; set; }
        public List<string>? VesselFleetGroup { get; set; }
        public List<string>? VesselId { get; set; }
        public ChartValue? ChartValue { get; set; }
        public string? XAxisType { get; set; }
        public string? YAxisType { get; set; }
        public List<string>? XAxisSelected { get; set; }
        public List<string>? YAxisSelected { get; set; }

    }

    public class SeriesDropdownDto
    {
        [FromQuery(Name = "type")]
        public VesselSeriesType Type { get; set; }

        [FromQuery]
        public List<string>? VesselFleetGroup { get; set; }

        [FromQuery]
        public List<string>? VesselId { get; set; }

        [FromQuery]
        public List<string>? VesselType { get; set; }

        [FromQuery]
        public List<string>? VesselManager { get; set; }

        [FromQuery]
        public List<string>? VesselSuperintendent { get; set; }

        [FromQuery]
        public List<string>? VesselShipyard { get; set; }

        public SeriesDropdownDto ToDto()
        {
            return new SeriesDropdownDto
            {
                Type = this.Type,
                VesselFleetGroup = this.VesselFleetGroup,
                VesselId = this.VesselId,
                VesselType = this.VesselType,
                VesselManager = this.VesselManager,
                VesselSuperintendent = this.VesselSuperintendent,
                VesselShipyard = this.VesselShipyard
            };
        }

    }

    public class GlobalFilterDto
    {
        public string? SearchString { get; set; }

        [FromQuery]
        public List<string>? VesselFleetGroup { get; set; }

        [FromQuery]
        public List<string>? VesselId { get; set; }

        [FromQuery]
        public List<string>? VesselType { get; set; }

        [FromQuery]
        public List<string>? VesselManager { get; set; }

        [FromQuery]
        public List<string>? VesselSuperintendent { get; set; }

        [FromQuery]
        public List<string>? VesselShipyard { get; set; }
    }

    public enum VesselSeriesType
    {
        FleetGroup,
        VesselType,
        VesselName,
        Shipyard,

    }


    public enum KpiType
    {
        // safety
        NormPtd,
        NormLti,
        NormRwc,
        NormMtc,
        NormFac,
        NormNearMisses,
        OveralSafetyIndex,

        // cost 
        NormCagr,
        NormChange,
        NormActualOpex,
        NormAverageOpex,
        OverallCostIndex,

        // reliability
        NormTotalPmsOverdue,
        NormPmsCriticalJobsOverdue,
        NormOffhireTotal,
        NormVesselAge,
        NormYearSinceLastDD,
        NormNonCritPmsOverdue,
        OverallReliabilityIndex,

        // quality
        NormHighRiskDef,
        NormDetainedDef,
        NormPrePsc,
        OverallQualityIndex,
        Norm12mPsc,
        NormRsDef,
        NormTotalPsc,

        // overall
        OverallKpi,
        OverallAvgVessel

    }

    public enum DashboardType
    {
        Safety,
        Cost,
        Reliability,
        Quality,
        Overall
    }

    public enum ChartTypeVessel
    {
        Stacked,
        Single
    }

    public enum ChartValue
    {
        Score,
        Average
    }

}
