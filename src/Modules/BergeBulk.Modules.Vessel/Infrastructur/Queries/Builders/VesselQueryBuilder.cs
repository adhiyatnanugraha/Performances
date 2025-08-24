using BergeBulk.Modules.Vessel.Application.Consstant;
using BergeBulk.Shared.Base.DTOs;
using BergeBulk.Shared.Helpers.SqlQueryBuilder;
using static BergeBulk.Modules.Vessel.Infrastructur.Queries.Parameters.VesselQueryParameter;

namespace BergeBulk.Modules.Vessel.Infrastructur.Queries.Builders
{
    public class VesselQueryBuilder
    {
        public static string GetVesselSingleDataQuery(VesselSingleDataQueryParameter vesselParameterQuery)
        {
            var selectCase = $@"CASE 
                        WHEN {vesselParameterQuery.AliasTableName}.{vesselParameterQuery.ColumnName} >= 0.00 AND {vesselParameterQuery.AliasTableName}.{vesselParameterQuery.ColumnName} <= 2.00 THEN 'group_a'
                        WHEN {vesselParameterQuery.AliasTableName}.{vesselParameterQuery.ColumnName} > 2.00 AND {vesselParameterQuery.AliasTableName}.{vesselParameterQuery.ColumnName} <= 4.00 THEN 'group_b'
                        WHEN {vesselParameterQuery.AliasTableName}.{vesselParameterQuery.ColumnName} > 4.00 AND {vesselParameterQuery.AliasTableName}.{vesselParameterQuery.ColumnName} <= 6.00 THEN 'group_c'
                        WHEN {vesselParameterQuery.AliasTableName}.{vesselParameterQuery.ColumnName} > 6.00 AND {vesselParameterQuery.AliasTableName}.{vesselParameterQuery.ColumnName} <= 8.00 THEN 'group_d'
                        WHEN {vesselParameterQuery.AliasTableName}.{vesselParameterQuery.ColumnName} > 8.00 AND {vesselParameterQuery.AliasTableName}.{vesselParameterQuery.ColumnName} <= 10.00 THEN 'group_e'
                        ELSE 'out_of_range'
                    END";

            IQueryBuilder queryGrouped = new SqlQueryBuilder()
                            .Select($" {selectCase} AS range_group,COUNT(*) AS count_data ")
                            .From($"{vesselParameterQuery.TableName} {vesselParameterQuery.AliasTableName} ")
                            .InnerJoin($"vessel_performance_gold.dbo.vessel v ON {vesselParameterQuery.AliasTableName}.vessel_id = v.vessel_id ")
                            .Where($@"{vesselParameterQuery.YearQuery} 
                                        {vesselParameterQuery.VesselTypeQuery}                   
                                        {vesselParameterQuery.VesselManagerQuery}
                                        {vesselParameterQuery.VesselSuperintendentQuery}                   
                                        {vesselParameterQuery.VesselShipyardQuery}                
                                        {vesselParameterQuery.VesselFleetGroupQuery}                   
                                        {vesselParameterQuery.VesselIdQuery}")
                            .Where($@"{vesselParameterQuery.AliasTableName}.{vesselParameterQuery.ColumnName} IS NOT NULL ")
                            .GroupBy($" {selectCase} ");

            IQueryBuilder queryTotal = new SqlQueryBuilder()
                            .Select($"SUM(count_data) AS total_data ")
                            .From($"grouped ");

            IQueryBuilder query = new SqlQueryBuilder()
                            .WithCte("grouped", queryGrouped.Build())
                            .WithCte("total", queryTotal.Build())
                            .Select($@"g.range_group AS RangeGroup,
                                        g.count_data AS CountData,
                                        t.total_data AS TotalData,
                                        CAST(g.count_data * 100.0 / t.total_data AS DECIMAL(5,2)) AS Percentage ")
                            .From("grouped g")
                            .InnerJoin($"total t ON 1 = 1")
                            .OrderBy("g.range_group");

            return query.Build();
        }
        public static string GetListVesselDataQuery(VesselSingleDataQueryParameter vesselParameterQuery)
        {
            IQueryBuilder query = new SqlQueryBuilder()
                        .Select($@"{vesselParameterQuery.AliasTableName}.vessel_id AS VesselId,
                                v.name AS VesselName,
                                {vesselParameterQuery.AliasTableName}.{vesselParameterQuery.ColumnName} AS Value ")
                        .From($@"{vesselParameterQuery.TableName} {vesselParameterQuery.AliasTableName} ")
                        .InnerJoin($@"vessel_performance_gold.dbo.vessel v ON {vesselParameterQuery.AliasTableName}.vessel_id = v.vessel_id ")
                        .Where($@"{vesselParameterQuery.YearQuery}
                                    {vesselParameterQuery.VesselTypeQuery}                   
                                    {vesselParameterQuery.VesselManagerQuery}
                                    {vesselParameterQuery.VesselSuperintendentQuery}                   
                                    {vesselParameterQuery.VesselShipyardQuery}                
                                    {vesselParameterQuery.VesselFleetGroupQuery}                   
                                    {vesselParameterQuery.VesselIdQuery}")
                        .OrderBy($@"{vesselParameterQuery.AliasTableName}.vessel_id");

            return query.Build();
        }

        public static string GetVesselNameDropdownQuery(string whereQuery)
        {
            string query = $@"
                SELECT DISTINCT
                    vessel_id AS VesselId,
                    name AS VesselName
                FROM vessel_performance_gold.dbo.vessel v
                LEFT JOIN vessel_performance_gold.dbo.[user] u ON v.manager = u.user_id OR v.superintendent = u.user_id 
                {whereQuery}
                ORDER BY name;
            ";

            return query;
        }

        public static string GetShipyardDropdownQuery(string whereQuery)
        {
            string query = $@"
                SELECT DISTINCT
                    shipyard AS Shipyard
                FROM vessel_performance_gold.dbo.vessel v
                LEFT JOIN vessel_performance_gold.dbo.[user] u ON v.manager = u.user_id OR v.superintendent = u.user_id
                {whereQuery}
                ORDER BY shipyard;
            ";

            return query;
        }
        public static string GetFleetGroupDropdownQuery(string whereQuery)
        {
            string query = $@"
                SELECT DISTINCT
                    fleet_group AS FleetGroup
                FROM vessel_performance_gold.dbo.vessel v
                LEFT JOIN vessel_performance_gold.dbo.[user] u ON v.manager = u.user_id OR v.superintendent = u.user_id 
                {whereQuery}
                ORDER BY fleet_group;
            ";


            return query;
        }

        public static string GetVesselSeriesDropdownQuery(string identifier, string column, string whereQuery)
        {
            string query = "";
            if (!string.IsNullOrEmpty(identifier))
            {
                query = $@"
                SELECT DISTINCT
                {identifier} AS Identifier,
                {column} AS Series
                    FROM vessel_performance_gold.dbo.vessel v
                LEFT JOIN vessel_performance_gold.dbo.[user] u ON v.manager = u.user_id OR v.superintendent = u.user_id 
                {whereQuery}
                ORDER BY Series;
                ";

            }
            else
            {
                query = $@"
                SELECT DISTINCT 
                {column} AS Series
                    FROM vessel_performance_gold.dbo.vessel v
                LEFT JOIN vessel_performance_gold.dbo.[user] u ON v.manager = u.user_id OR v.superintendent = u.user_id 
                {whereQuery}
                ORDER BY Series;
                ";
            }

            return query;
        }

        public static string GetVesselTypeDropdownQuery(string whereQuery)
        {
            string query = $@"
                SELECT DISTINCT
                    type AS VesselType
                FROM vessel_performance_gold.dbo.vessel v
                LEFT JOIN vessel_performance_gold.dbo.[user] u ON v.manager = u.user_id OR v.superintendent = u.user_id 
                {whereQuery}
                ORDER BY type;
            ";

            return query;
        }

        public static string GetVesselDetailsQuery(string vesselId, int year)
        {
            int previouseYear = year - 1;

            string query = $@"
                SELECT 
                    v.vessel_id AS VesselId,
                    v.name AS VesselName,
                    v.type AS VesselType,
                    v.dwt AS DeadweightTonnage,
                    v.date_built AS DateBuilt,
                    v.date_received AS DateReceived,
                    v.sister_vessel AS SisterVessel,
                    r_selected.overall_reliability_index AS OverallReliabilityIndexSelectedYear,
                    r_previous.overall_reliability_index AS OverallReliabilityIndexPreviousYear,
                    s_select.overall_safety_index AS OverallSafetyIndexSelectedYear,
                    c_select.overall_cost_index AS OverallCostIndexSelectedYear,
                    s_previouse.overall_safety_index AS OverallSafetyIndexPreviouseYear,
                    c_previouse.overall_cost_index AS OverallCostIndexPreviouseYear,
                    q_selected.overall_quality_index AS OverallQualityIndexSelectedYear,
                    q_previous.overall_quality_index AS OverallQualityIndexPreviousYear,
                    v.shipyard as Shipyard,
                    v.fleet_group as FleetGroup,
                    m.full_name as Manager, 
                    sp.full_name as SuperIntendent
                FROM vessel_performance_gold.dbo.vessel v
                LEFT JOIN vessel_performance_gold.dbo.safety s_select ON s_select.vessel_id = v.vessel_id AND s_select.event_year = {year}
                LEFT JOIN vessel_performance_gold.dbo.safety s_previouse ON s_previouse.vessel_id = v.vessel_id AND s_previouse.event_year = {previouseYear}
                LEFT JOIN vessel_performance_gold.dbo.cost c_select ON c_select.vessel_id = v.vessel_id AND c_select.posting_year = {year}
                LEFT JOIN vessel_performance_gold.dbo.cost c_previouse ON c_previouse.vessel_id = v.vessel_id AND c_previouse.posting_year = {previouseYear}
                LEFT JOIN vessel_performance_gold.dbo.[user] m on m.user_id = v.manager
                LEFT JOIN vessel_performance_gold.dbo.[user] sp on sp.user_id = v.superintendent
                LEFT JOIN vessel_performance_gold.dbo.reliability r_selected ON r_selected.vessel_id = v.vessel_id AND r_selected.posting_year = {year}
                LEFT JOIN vessel_performance_gold.dbo.reliability r_previous ON r_previous.vessel_id = v.vessel_id AND r_previous.posting_year = {previouseYear}
                LEFT JOIN vessel_performance_gold.dbo.quality q_selected ON q_selected.vessel_id = v.vessel_id AND q_selected.posting_year = {year}
                LEFT JOIN vessel_performance_gold.dbo.quality q_previous ON q_previous.vessel_id = v.vessel_id AND q_previous.posting_year = {previouseYear}
                WHERE v.vessel_id = {vesselId}
            ";

            return query;
        }

        public static string GetVesselSafetyDetailsQuery(string vesselId, string year)
        {
            string query = $@"
                SELECT 
                    ptd AS PermanentTotalDisability,
                    lti AS LostTimeInjuries,
                    rwc AS RestrictedWorkingCondition,
                    mtc AS MedicalTreatmentCase,
                    fac AS FirstAidCase,
                    near_miss AS NearMisses,
                    norm_ptd AS NormPermanentTotalDisability,
                    norm_lti AS NormLostTimeInjuries,
                    norm_rwc AS NormRestrictedWorkingConditions,
                    norm_mtc AS NormMedicalTreatmentCase,
                    norm_fac AS NormFirstAidCase,
                    norm_near_miss AS NormNearMisses,
                    overall_safety_index AS OverallSafetyIndex
                FROM vessel_performance_gold.dbo.safety
                WHERE vessel_id = {vesselId} AND event_year = {year}
            ";

            return query;
        }

        public static string GetVesselCostDetailsQuery(string vesselId, string yearQuery)
        {
            string query = $@"
               SELECT 
                    c.posting_year AS Year,
                    c.daily_cost AS DailyCost,
                    c.cagr AS Cagr,
                    c.avg_daily_cost AS AvgDailyCost ,
                    c.norm_cagr AS NormCagr,
                    c.pct_change AS PctChange,
                    c.norm_opex AS NormOpex,
                    c.norm_pct_change AS NormPctChange,
                    c.norm_avg_opex AS NormAvgOpex,
                    c.overall_cost_index AS OverallCostIndex
                FROM vessel_performance_gold.dbo.cost c
                WHERE c.vessel_id = {vesselId} {yearQuery}
            ";

            return query;
        }

        public static string GetVesselReliabilityDetailsQuery(string vesselId, int year)
        {
            string query = $@"
              SELECT
                    vessel_age AS VesselAge,
                    years_from_dd AS YearsFromLastDD,
                    last_dry_docking AS LastDryDocking,
                    off_hire AS OffhireTotal,
                    pms_non_critical AS PmsNonCriticalJobsOverdue,
                    pms_critical AS PmsCriticalJobsOverdue,
                    total_pms AS PmsTotal,
                    norm_vessel_age AS NormVesselAge,
                    norm_years_from_dd AS NormYearSinceLastDD,
                    norm_offhire AS NormOffhireTotal,
                    norm_pms_non_critical AS NormPmsNonCritical,
                    norm_pms_critical AS NormPmsCritical,
                    norm_total_pms AS NormPmsTotal,
                    overall_reliability_index as OverallReliabilityIndex
                FROM vessel_performance_gold.dbo.reliability 
                WHERE vessel_id = {vesselId} AND posting_year = {year}
            ";

            return query;
        }

        public static string GetVesselQualityDetailsQuery(string vesselId, int year)
        {
            string query = $@"
              SELECT
                    high_risk_def AS HighRiskDef,
                    det_def AS DetainedDef,
                    pre_psc_def AS PrePsc,
                    pre_psc_ins AS PrePscInspection,
                    def_per_insp AS PrePscDefPerInspection,
                    norm_high_risk AS NormHighRiskDef,
                    norm_det_def AS NormDetainedDef,
                    norm_pre_psc AS NormPrePsc,
                    overall_quality_index as OverallQualityIndex
                FROM vessel_performance_gold.dbo.quality 
                WHERE vessel_id = {vesselId} AND posting_year = {year}
            ";
            return query;
        }

        public static string GetAvgVesselKpi(string year, string whereQuery)
        {
            int currentYear = int.Parse(year);

            string query = $@"
            WITH AllKpis AS (
                SELECT vessel_id, overall_safety_index AS OverallValue
                FROM vessel_performance_gold.dbo.safety WHERE event_year = {currentYear}

                UNION ALL

                SELECT vessel_id, overall_cost_index AS OverallValue
                FROM vessel_performance_gold.dbo.cost WHERE posting_year = {currentYear}

                UNION ALL

                SELECT vessel_id, overall_reliability_index AS OverallValue
                FROM vessel_performance_gold.dbo.reliability WHERE posting_year = {currentYear}

                UNION ALL

                SELECT vessel_id, overall_quality_index AS OverallValue
                FROM vessel_performance_gold.dbo.quality WHERE posting_year = {currentYear}
            ),
            AllKpisPrev AS (
                SELECT vessel_id, overall_safety_index AS OverallValue
                FROM vessel_performance_gold.dbo.safety WHERE event_year = {currentYear} - 1

                UNION ALL

                SELECT vessel_id, overall_cost_index AS OverallValue
                FROM vessel_performance_gold.dbo.cost WHERE posting_year = {currentYear} - 1

                UNION ALL

                SELECT vessel_id, overall_reliability_index AS OverallValue
                FROM vessel_performance_gold.dbo.reliability WHERE posting_year = {currentYear} - 1

                UNION ALL

                SELECT vessel_id, overall_quality_index AS OverallValue
                FROM vessel_performance_gold.dbo.quality WHERE posting_year = {currentYear} - 1
            )
            SELECT 
                v.vessel_id AS VesselId,
                v.type AS VesselType,
                v.shipyard AS VesselShipyard,
                v.fleet_group AS VesselFleetGroup,
                v.name AS VesselName,
                m.full_name as Manager,
                sp.full_name AS Superintendent,
                AVG(a.OverallValue) AS CurrentAverageVesselKpi,
                AVG(p.OverallValue) AS PreviousAverageVesselKpi
            FROM AllKpis a
            LEFT JOIN AllKpisPrev p ON p.vessel_id = a.vessel_id
            LEFT JOIN vessel_performance_gold.dbo.vessel v ON a.vessel_id = v.vessel_id
            LEFT JOIN vessel_performance_gold.dbo.[user] m ON m.full_name = v.manager
            LEFT JOIN vessel_performance_gold.dbo.[user] sp ON sp.full_name = v.superintendent
            {whereQuery}
            GROUP BY 
                v.vessel_id, 
                v.type,
                v.shipyard,
                v.fleet_group,
                v.name,
                m.full_name,
                sp.full_name
            ORDER BY CurrentAverageVesselKpi DESC
        
        ";

            return query;
        }

        public static string GetAvgVesselKpiChart(string year, string whereQuery)
        {
            string query = $@"
            WITH AllKpis AS (
                SELECT vessel_id, overall_safety_index AS OverallValue
                FROM vessel_performance_gold.dbo.safety WHERE event_year = {year}

                UNION ALL

                SELECT vessel_id, overall_cost_index AS OverallValue
                FROM vessel_performance_gold.dbo.cost WHERE posting_year = {year}

                UNION ALL

                SELECT vessel_id, overall_reliability_index AS OverallValue
                FROM vessel_performance_gold.dbo.reliability WHERE posting_year = {year}

                UNION ALL

                SELECT vessel_id, overall_quality_index AS OverallValue
                FROM vessel_performance_gold.dbo.quality WHERE posting_year = {year}
            ),
            VesselWithAvg AS (
            SELECT 
                v.vessel_id AS VesselId,
                v.type AS VesselType,
                v.shipyard AS VesselShipyard,
                v.fleet_group AS VesselFleetGroup,
                v.name AS VesselName,
                m.full_name as Manager,
                sp.full_name AS Superintendent,
                AVG(a.OverallValue) AS AverageVesselKpi
            FROM AllKpis a
            LEFT JOIN vessel_performance_gold.dbo.vessel v ON a.vessel_id = v.vessel_id
            LEFT JOIN vessel_performance_gold.dbo.[user] m ON m.user_id = v.manager
            LEFT JOIN vessel_performance_gold.dbo.[user] sp ON sp.user_id = v.superintendent
            {whereQuery}
            GROUP BY 
                v.vessel_id, 
                v.type,
                v.shipyard,
                v.fleet_group,
                v.name,
                m.full_name,
                sp.full_name
            ),
            Grouped AS (
            SELECT 
                CASE 
                    WHEN AverageVesselKpi >= 0.00 AND AverageVesselKpi <= 2.00 THEN 'group_a'
                    WHEN AverageVesselKpi > 2.00 AND AverageVesselKpi <= 4.00 THEN 'group_b'
                    WHEN AverageVesselKpi > 4.00 AND AverageVesselKpi <= 6.00 THEN 'group_c'
                    WHEN AverageVesselKpi > 6.00 AND AverageVesselKpi <= 8.00 THEN 'group_d'
                    WHEN AverageVesselKpi > 8.00 AND AverageVesselKpi <= 10.00 THEN 'group_e'
                ELSE 'out_of_range'
                END AS RangeGroup,
                COUNT(*) AS CountData
            FROM VesselWithAvg
            GROUP BY 
                CASE 
                    WHEN AverageVesselKpi >= 0.00 AND AverageVesselKpi <= 2.00 THEN 'group_a'
                    WHEN AverageVesselKpi > 2.00 AND AverageVesselKpi <= 4.00 THEN 'group_b'
                    WHEN AverageVesselKpi > 4.00 AND AverageVesselKpi <= 6.00 THEN 'group_c'
                    WHEN AverageVesselKpi > 6.00 AND AverageVesselKpi <= 8.00 THEN 'group_d'
                    WHEN AverageVesselKpi > 8.00 AND AverageVesselKpi <= 10.00 THEN 'group_e'
                    ELSE 'out_of_range'
                END
            ),
            Total AS (
                SELECT SUM(CountData) AS TotalData
                FROM Grouped
            )
            SELECT 
                g.RangeGroup,
                g.CountData,
                t.TotalData,
            CAST(g.CountData * 100.0 / t.TotalData AS DECIMAL(5,2)) AS Percentage
            FROM Grouped g
            CROSS JOIN Total t
                ORDER BY RangeGroup DESC;
                ";

            return query;
        }


        public static string GetVesselDetailsWeight(string weightList, VesselConstant.VesselConfig config)
        {
            var query = new SqlQueryBuilder()
                            .Select($"{config.AliasTableName}.metric as Metric,{config.AliasTableName}.weight as Weight")
                            .From($"{config.TableName} {config.AliasTableName}")
                            .Where($"{config.AliasTableName}.metric IN {weightList}");
            return query.Build();
        }

        // Special Query for Overall Average KPI Chart
        public static string GetAvgOverallKpi(VesselSingleDataQueryParameter vesselParameterQuery)
        {
            IQueryBuilder query = new SqlQueryBuilder()
                        .Select($@" AVG({vesselParameterQuery.AliasTableName}.{vesselParameterQuery.ColumnName}) AS OverallValue, COUNT(*) as CountData")
                        .From($@"{vesselParameterQuery.TableName} {vesselParameterQuery.AliasTableName} ")
                        .LeftJoin($"vessel_performance_gold.dbo.vessel v ON {vesselParameterQuery.AliasTableName}.vessel_id = v.vessel_id ")
                        .LeftJoin($"vessel_performance_gold.dbo.[user] m ON v.manager = m.user_id ")
                        .LeftJoin($"vessel_performance_gold.dbo.[user] s ON v.superintendent = s.user_id ")
                        .Where($@"{vesselParameterQuery.YearQuery}
                                    {vesselParameterQuery.VesselIdQuery}
                                    {vesselParameterQuery.VesselTypeQuery}                                    
                                    {vesselParameterQuery.VesselFleetGroupQuery}
                                    {vesselParameterQuery.VesselShipyardQuery}
                                    {vesselParameterQuery.VesselManagerQuery}
                                    {vesselParameterQuery.VesselSuperintendentQuery}");

            return query.Build();
        }

        public static string GetAverageValue(SeriesDropdown series, VesselSingleDataQueryParameter vesselParameterQuery)
        {
            var selectedSeries = series switch
            {
                SeriesDropdown.VesselName => "v.name",
                SeriesDropdown.VesselType => "v.type",
                SeriesDropdown.Shipyard => "v.shipyard",
                SeriesDropdown.FleetGroup => "v.fleet_group",
                SeriesDropdown.Manager => "u.full_name",
                SeriesDropdown.Superintendent => "u.full_name",
                _ => throw new ArgumentException("Invalid series type for average chart.")
            };

            IQueryBuilder query = new SqlQueryBuilder()
                        .Select($@" AVG({vesselParameterQuery.AliasTableName}.{vesselParameterQuery.ColumnName}) AS AverageValue,{selectedSeries} AS Series")
                        .From($@"{vesselParameterQuery.TableName} {vesselParameterQuery.AliasTableName} ")
                        .InnerJoin($"vessel_performance_gold.dbo.vessel v ON {vesselParameterQuery.AliasTableName}.vessel_id = v.vessel_id ");

            if (series.Equals(SeriesDropdown.Manager) || series.Equals(SeriesDropdown.Superintendent))
            {
                string onJoinSelect = string.Empty;

                if (series.Equals(SeriesDropdown.Manager))
                    onJoinSelect = "v.manager";
                else
                    onJoinSelect = "v.superintendent";

                query.InnerJoin($"vessel_performance_gold.dbo.[user] u ON {onJoinSelect} = u.user_id");

            }

            query.Where($@"{vesselParameterQuery.YearQuery}
                            {vesselParameterQuery.VesselIdQuery}
                            {vesselParameterQuery.VesselTypeQuery}
                            {vesselParameterQuery.VesselTypeQuery}
                            {vesselParameterQuery.VesselFleetGroupQuery}
                            {vesselParameterQuery.VesselShipyardQuery}
                            {vesselParameterQuery.VesselManagerQuery}
                            {vesselParameterQuery.VesselSuperintendentQuery}
                            ");

            query.GroupBy($"{selectedSeries}");

            return query.Build();
        }

        public static string GetOtherAverageValue(SeriesDropdown series, VesselSingleDataQueryParameter vesselParameterQuery)
        {

            switch (series)
            {
                case SeriesDropdown.VesselName:
                    vesselParameterQuery.VesselIdQuery = vesselParameterQuery.VesselIdQuery.Replace("IN", " NOT IN ");
                    break;
                case SeriesDropdown.VesselType:
                    vesselParameterQuery.VesselTypeQuery = vesselParameterQuery.VesselTypeQuery.Replace("IN", " NOT IN ");
                    break;
                case SeriesDropdown.Shipyard:
                    vesselParameterQuery.VesselShipyardQuery = vesselParameterQuery.VesselShipyardQuery.Replace("IN", " NOT IN ");
                    break;
                case SeriesDropdown.FleetGroup:
                    vesselParameterQuery.VesselFleetGroupQuery = vesselParameterQuery.VesselFleetGroupQuery.Replace("IN", " NOT IN ");
                    break;
                case SeriesDropdown.Manager:
                    vesselParameterQuery.VesselManagerQuery = vesselParameterQuery.VesselManagerQuery.Replace("IN", " NOT IN ");
                    break;
                case SeriesDropdown.Superintendent:
                    vesselParameterQuery.VesselSuperintendentQuery = vesselParameterQuery.VesselSuperintendentQuery.Replace("IN", " NOT IN ");
                    break;
                default:
                    throw new ArgumentException("Invalid series type for average chart.");
            }

            IQueryBuilder query = new SqlQueryBuilder()
                        .Select($@" AVG({vesselParameterQuery.AliasTableName}.{vesselParameterQuery.ColumnName}) AS AverageValue, 'Other' AS Series")
                        .From($@"{vesselParameterQuery.TableName} {vesselParameterQuery.AliasTableName} ")
                        .InnerJoin($"vessel_performance_gold.dbo.vessel v ON {vesselParameterQuery.AliasTableName}.vessel_id = v.vessel_id ");

            if (series.Equals(SeriesDropdown.Manager) || series.Equals(SeriesDropdown.Superintendent))
            {
                string onJoinSelect = string.Empty;

                if (series.Equals(SeriesDropdown.Manager))
                    onJoinSelect = "v.manager";
                else
                    onJoinSelect = "v.superintendent";

                query.InnerJoin($"vessel_performance_gold.dbo.[user] u ON {onJoinSelect} = u.user_id");

            }

            query.Where($@"{vesselParameterQuery.YearQuery}
                            {vesselParameterQuery.VesselIdQuery}
                            {vesselParameterQuery.VesselTypeQuery}
                            {vesselParameterQuery.VesselTypeQuery}
                            {vesselParameterQuery.VesselFleetGroupQuery}
                            {vesselParameterQuery.VesselShipyardQuery}
                            {vesselParameterQuery.VesselManagerQuery}
                            {vesselParameterQuery.VesselSuperintendentQuery}
                            ");

            return query.Build();
        }



    }
}
