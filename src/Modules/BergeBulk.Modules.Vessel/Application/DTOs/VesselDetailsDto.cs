
namespace BergeBulk.Modules.Vessel.Application.DTOs
{
    public class VesselDetailsParameterDto
    {
        public string VesselId { get; set; }
        public int Year { get; set; }
    }

    public class VesselCostDetailsParameterDto
    {
        public string VesselId { get; set; }
        public int Year { get; set; }
        public int RangeYear { get; set; }
    }

    public class VesselDetailsDto
    {
        public int VesselId { get; set; }
        public VesselDetailsOveralYearsDto OverallSafetyIndex { get; set; }
        public VesselDetailsOveralYearsDto OverallQualityIndex { get; set; }
        public VesselDetailsOveralYearsDto OverallReliabilityIndex { get; set; }
        public VesselDetailsOveralYearsDto OverallCostIndex { get; set; }
        public VesselDetailsOveralYearsDto AverageOverallVesselScoring { get; set; }
        public VesselDetailsOveralYearsDto OverallEmissionIndex { get; set; }

        // Vessel Information
        public string VesselName { get; set; }
        public string VesselType { get; set; }
        public int DeadweightTonnage { get; set; }
        public DateTime? DateBuilt { get; set; }
        public DateTime? DateReceived { get; set; }
        public string SisterVessel { get; set; }
        public string Shipyard { get; set; }
        public string FleetGroup { get; set; }
        public string Manager { get; set; }
        public string SuperIntendent { get; set; }
    }

    public class VesselDetailsOveralYearsDto
    {
        public decimal? SelectedYear { get; set; }
        public decimal? PreviouseYear { get; set; }
    }

    public class VesselDetailsSafetyDto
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
        public int? NormPermanentTotalDisabilityWeight { get; set; }
        public int? NormLostTimeInjuryWeight { get; set; }
        public int? NormRestrictedWorkingConditionWeight { get; set; }
        public int? NormMedicalTreatmentCaseWeight { get; set; }
        public int? NormFirstAidCaseWeight { get; set; }
        public int? NormNearMissesWeight { get; set; }
    }
    public class VesselDetailsQualityDto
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
    public class VesselDetailsReliabilityDto
    {
        public decimal? VesselAge { get; set; }
        public decimal? YearsFromLastDD { get; set; }
        public DateTime? LastDryDocking { get; set; }
        public decimal? OffhireTotal { get; set; }
        public decimal? PmsNonCriticalJobsOverdue { get; set; }
        public decimal? PmsCriticalJobsOverdue { get; set; }
        public decimal? PmsTotal { get; set; }
        public decimal? NormVesselAge { get; set; }
        public decimal? NormYearSinceLastDD { get; set; }
        public decimal? NormOffhireTotal { get; set; }
        public decimal? NormPmsNonCritical { get; set; }
        public decimal? NormPmsCritical { get; set; }
        public decimal? NormPmsTotal { get; set; }
        public decimal? OverallReliabilityIndex { get; set; }
        public int? NormVesselAgeWeight { get; set; }
        public int? NormYearSinceLastDDWeight { get; set; }
        public int? NormOffhireTotalWeight { get; set; }
        public int? NormPmsCriticalWeight { get; set; }
        public int? NormPmsTotalWeight { get; set; }
    }

    public class VesselDetailsCostDto
    {
        public List<VesselDetailsCostOpexYears> OpexYears { get; set; }
        public decimal? Cagr { get; set; }
        public decimal? AvgDailyCost { get; set; }
        public decimal? PctChange { get; set; }
        public decimal? NormCagr { get; set; }
        public decimal? NormOpex { get; set; }
        public decimal? NormPctChange { get; set; }
        public decimal? NormAvgOpex { get; set; }
        public decimal? OverallCostIndex { get; set; }
    }
    public class VesselDetailsCostOpexYears
    {
        public decimal? Opex { get; set; }
        public string Year { get; set; }
    }

    public class VesselDetailsEmissionDto
    {
        public int HfoOrLfo { get; set; }
        public int MdoOrMgo { get; set; }
        public int TotalCo2Emissions { get; set; }
        public int CalculatedCo2Emissions { get; set; }
        public int DeltaCo2Emission { get; set; }
        public int AverageSpeedInBallast { get; set; }
        public int AverageSpeedInLaden { get; set; }
        public int TimeUnderownPropulsion { get; set; }
        public int TimeDriftingOrAnchoring { get; set; }
        public int TimelnPort { get; set; }
        public int NumberOfDaysAtSea { get; set; }
        public int NumberOfDaysManeuvering { get; set; }
        public int NumberOfDaysInPort { get; set; }
    }

}
