namespace BergeBulk.Modules.Vessel.Application.Consstant
{
    public static class VesselConstant
    {
        public class VesselConfig
        {
            public string TableName { get; set; }
            public string YearColumn { get; set; }
            public string AliasTableName { get; set; }
        }

        public static readonly Dictionary<string, VesselConfig> VesselTableConfig = new()
        {
            { "Safety", new VesselConfig { TableName = "vessel_performance_gold.dbo.safety", AliasTableName ="safety", YearColumn = "safety.event_year"} },
            { "Cost", new VesselConfig { TableName = "vessel_performance_gold.dbo.cost", AliasTableName ="cost", YearColumn = "cost.posting_year" } },
            {"Reliability", new VesselConfig { TableName = "vessel_performance_gold.dbo.reliability", AliasTableName ="reliability", YearColumn = "posting_year" } },
            {"Weight", new VesselConfig { TableName = "vessel_performance_silver.dbo.calculation_weight", AliasTableName ="weight", YearColumn = "" } },
            { "Quality", new VesselConfig { TableName = "vessel_performance_gold.dbo.quality", AliasTableName ="quality", YearColumn = "posting_year" } },
        };

        public static readonly Dictionary<string, string> VesselColumnKey = new()
        {
             // safety
            { "NormPtd", "norm_ptd" },
            { "NormLti", "norm_lti" },
            { "NormRwc", "norm_rwc" },
            { "NormMtc", "norm_mtc" },
            { "NormFac", "norm_fac" },
            { "NormNearMisses", "norm_near_miss" },
            { "OveralSafetyIndex", "overall_safety_index" },

            // cost
            { "NormCagr", "norm_cagr" },
            { "NormChange", "norm_pct_change" },
            { "NormAverageOpex", "norm_avg_opex" },
            { "NormActualOpex", "norm_opex" },
            { "OverallCostIndex","overall_cost_index" },

            // reliability
            { "NormTotalPmsOverdue", "norm_total_pms" },
            { "NormPmsCriticalJobsOverdue", "norm_pms_critical"},
            { "NormOffhireTotal", "norm_offhire" },
            { "NormVesselAge", "norm_vessel_age" },
            { "NormYearSinceLastDD","norm_years_from_dd"},
            { "NormNonCritPmsOverdue","norm_pms_non_critical"},
            { "OverallReliabilityIndex","overall_reliability_index"},

            // quality
            { "NormHighRiskDef", "norm_high_risk" },
            { "NormDetainedDef", "norm_det_def" },
            { "NormPrePsc","norm_pre_psc" },
            {"OverallQualityIndex", "overall_quality_index"}
        };

    }
}
