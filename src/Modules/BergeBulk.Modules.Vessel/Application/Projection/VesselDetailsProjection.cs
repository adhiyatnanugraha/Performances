namespace BergeBulk.Modules.Vessel.Application.Projection
{
    public class VesselDetailsProjection
    {
        public int VesselId { get; set; }
        public string VesselName { get; set; }
        public string VesselType { get; set; }
        public int DeadweightTonnage { get; set; }
        public DateTime? DateBuilt { get; set; }
        public DateTime? DateReceived { get; set; }
        public string SisterVessel { get; set; }
        public int VesselAge { get; set; }
        public string DryDocking { get; set; }
        public string DryDockingType { get; set; }
        public decimal? OverallSafetyIndexSelectedYear { get; set; }
        public decimal? OverallCostIndexSelectedYear { get; set; }
        public decimal? OverallSafetyIndexPreviouseYear { get; set; }
        public decimal? OverallCostIndexPreviouseYear { get; set; }
        public decimal? OverallReliabilityIndexSelectedYear { get; set; }
        public decimal? OverallReliabilityIndexPreviousYear { get; set; }
        public decimal? OverallQualityIndexSelectedYear { get; set; }
        public decimal? OverallQualityIndexPreviousYear { get; set; }
        public string Shipyard { get; set; }
        public string FleetGroup { get; set; }
        public string Manager { get; set; }
        public string SuperIntendent { get; set; }
    }

    public class VesselSafetyDetailsProjection
    {
        public decimal? PermanentTotalDisability { get; set; }
        public decimal? LostTimeInjuries { get; set; }
        public decimal? RestrictedWorkingCondition { get; set; }
        public decimal? MedicalTreatmentCase { get; set; }
        public decimal? FirstAidCase { get; set; }
        public decimal? NearMisses { get; set; }
        public decimal? NormPermanentTotalDisability { get; set; }
        public decimal? NormLostTimeInjuries { get; set; }
        public decimal? NormRestrictedWorkingConditions { get; set; }
        public decimal? NormMedicalTreatmentCase { get; set; }
        public decimal? NormFirstAidCase { get; set; }
        public decimal? NormNearMisses { get; set; }
        public decimal? OverallSafetyIndex { get; set; }
    }
    public class CostSummaryProjection
    {
        public List<decimal>? ListOpex { get; set; }
    }

    public class VesselReliabilityDetailsProjection
    {
        public decimal? PmsTotal { get; set; }
        public decimal? PmsCriticalJobsOverdue { get; set; }
        public decimal? OffhireTotal { get; set; }
        public decimal? PmsNonCriticalJobsOverdue { get; set; }
        public DateTime? LastDryDocking { get; set; }
        public decimal? YearsFromLastDD { get; set; }
        public decimal? VesselAge { get; set; }
        public decimal? NormPmsTotal { get; set; }
        public decimal? NormPmsCritical { get; set; }
        public decimal? NormPmsNonCritical { get; set; }
        public decimal? NormOffhireTotal { get; set; }
        public decimal? NormVesselAge { get; set; }
        public decimal? NormYearSinceLastDD { get; set; }
        public decimal? OverallReliabilityIndex { get; set; }
    }

    public class VesselQualityDetailsProjection
    {
        public decimal? HighRiskDef { get; set; }
        public decimal? DetainedDef { get; set; }
        public decimal? PrePsc { get; set; }
        public decimal? PrePscInspection { get; set; }
        public decimal? PrePscDefPerInspection { get; set; }
        public decimal? NormHighRiskDef { get; set; }
        public decimal? NormDetainedDef { get; set; }
        public decimal? NormPrePsc { get; set; }
        public int? NormHighRiskDefWeight { get; set; }
        public int? NormDetainedDefWeight { get; set; }
        public int? NormPrePscWeight { get; set; }
        public decimal? OverallQualityIndex { get; set; }

    }

    public class CostOpexProjection
    {
        public string Year { get; set; }
        public decimal? DailyCost { get; set; }
        public decimal? Cagr { get; set; }
        public decimal? AvgDailyCost { get; set; }
        public decimal? PctChange { get; set; }
        public decimal? NormCagr { get; set; }
        public decimal? NormOpex { get; set; }
        public decimal? NormPctChange { get; set; }
        public decimal? NormAvgOpex { get; set; }
        public decimal? OverallCostIndex { get; set; }
    }



}
