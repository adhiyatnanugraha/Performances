
namespace BergeBulk.Modules.Users.Application.Projection
{
    public class VesselSingleChartProjection
    {
        public string RangeGroup { get; set; }
        public int CountData { get; set; }
        public int TotalData { get; set; }
        public decimal Percentage { get; set; }
        public string VesselName { get; set; }
    }

    public class VesselListVesselProjection
    {
        public int VesselId { get; set; }
        public string VesselName { get; set; }
        public decimal? Value { get; set; }
    }

    public class VesselNameDropdownProjection
    {
        public string VesselId { get; set; }
        public string VesselName { get; set; }
    }

    public class VesselShipyardDropdownProjection
    {
        public string Shipyard { get; set; }
    }

    public class VesselTypeDropdownProjection
    {
        public string VesselType { get; set; }
    }

    public class VesselFleetGroupDropdownProjection
    {
        public string FleetGroup { get; set; }
    }

    public class VesselStackedChartProjection : VesselSingleChartProjection
    {
        public string StackGroup { get; set; }

    }

    public class ManagerDropdownProjection
    {
        public string ManagerId { get; set; }
        public string ManagerName { get; set; }
    }

    public class SuperintendentDropdownProjection
    {
        public string SuperintendentId { get; set; }
        public string SuperintendentName { get; set; }
    }

    public class VesselSeriesDropdownProjection
    {
        public string? Identifier { get; set; }
        public string Series { get; set; }
    }

    public class VesselOverallValueProjection
    {
        public decimal OverallValue { get; set; }
        public int CountData { get; set; }
    }
    public class VesselAverageChartProjection
    {
        public string Series { get; set; }
        public decimal AverageValue { get; set; } = 0;
    }

    public class AverageVesselKpiProjection
    {
        public int VesselId { get; set; }
        public string VesselName { get; set; }
        public string Year { get; set; }
        public decimal CurrentAverageVesselKpi { get; set; }
    }

    public class AverageVesselKpiChartProjection
    {
        public string RangeGroup { get; set; }
        public int CountData { get; set; }
        public int TotalData { get; set; }
        public decimal Percentage { get; set; }
        public string VesselName { get; set; }
    }

}

