using System;
using BergeBulk.Modules.Vessel.Application.Consstant;
using BergeBulk.Shared.Base.DTOs;
using BergeBulk.Shared.Helpers;
using BergeBulk.Shared.Helpers.SqlQueryBuilder;

namespace BergeBulk.Modules.Vessel.Infrastructur.Queries.Builders;

public class StackedQueryBuilder
{

    public static string TypeSeriesQuery(string type, string orderBy)
    {
        string where = string.Empty;
        if (string.IsNullOrEmpty(orderBy))
            orderBy = "ASC"; // Default order
        else
            orderBy = orderBy.ToUpper() == "DESC" ? "DESC" : "ASC";


        var sqlQuery = new SqlQueryBuilder()
                        .Select(" v.type AS VesselType")
                        .From(" vessel_performance_gold.dbo.vessel v");

        if (!string.IsNullOrEmpty(type))
        {
            where = $"LOWER(v.type) LIKE LOWER('%{type}%')";
            sqlQuery.Where(where);
        }

        sqlQuery.GroupBy(" v.type").OrderBy(" v.type", orderBy);


        return sqlQuery.Build();
    }

    public static string ShipyardSeriesQuery(string shipyard, string orderBy)
    {
        string where = string.Empty;
        if (string.IsNullOrEmpty(orderBy))
            orderBy = "ASC"; // Default order
        else
            orderBy = orderBy.ToUpper() == "DESC" ? "DESC" : "ASC";


        var sqlQuery = new SqlQueryBuilder()
                        .Select(" v.shipyard AS Shipyard")
                        .From(" vessel_performance_gold.dbo.vessel v");

        if (!string.IsNullOrEmpty(shipyard))
        {
            where = $"LOWER(v.shipyard) LIKE LOWER('%{shipyard}%')";
            sqlQuery.Where(where);
        }

        sqlQuery.GroupBy(" v.shipyard").OrderBy(" v.shipyard", orderBy);


        return sqlQuery.Build();
    }

    public static string FleetGroupSeriesQuery(string fleet, string orderBy)
    {
        string where = string.Empty;
        if (string.IsNullOrEmpty(orderBy))
            orderBy = "ASC"; // Default order
        else
            orderBy = orderBy.ToUpper() == "DESC" ? "DESC" : "ASC";


        var sqlQuery = new SqlQueryBuilder()
                        .Select(" v.fleet_group AS FleetGroup")
                        .From(" vessel_performance_gold.dbo.vessel v");

        if (!string.IsNullOrEmpty(fleet))
        {
            where = $"LOWER(v.fleet_group) LIKE LOWER('%{fleet}%')";
            sqlQuery.Where(where);
        }

        sqlQuery.GroupBy(" v.fleet_group").OrderBy(" v.fleet_group", orderBy);


        return sqlQuery.Build();
    }

    public static string VesselNameSeriesQuery(string name, string orderBy)
    {
        string where = string.Empty;
        if (string.IsNullOrEmpty(orderBy))
            orderBy = "ASC"; // Default order
        else
            orderBy = orderBy.ToUpper() == "DESC" ? "DESC" : "ASC";


        var sqlQuery = new SqlQueryBuilder()
                        .Select(" v.name as VesselName, v.vessel_id as VesselId")
                        .From(" vessel_performance_gold.dbo.vessel v");

        if (!string.IsNullOrEmpty(name))
        {
            where = $"LOWER(v.name) LIKE LOWER('%{name}%')";
            sqlQuery.Where(where);
        }

        sqlQuery.GroupBy(" v.name,v.vessel_id").OrderBy("v.name", orderBy);


        return sqlQuery.Build();
    }

    public static string ManagerSeriesQuery(string name, string orderBy)
    {

        if (string.IsNullOrEmpty(orderBy))
            orderBy = "ASC"; // Default order
        else
            orderBy = orderBy.ToUpper() == "DESC" ? "DESC" : "ASC";


        var sqlQuery = new SqlQueryBuilder()
                        .Select("v.manager as ManagerId, u.full_name as ManagerName ")
                        .From("vessel_performance_gold.dbo.vessel v")
                        .InnerJoin("vessel_performance_gold.dbo.[user] u ON v.manager = u.user_id ")
                        .Where("v.manager IS NOT NULL");

        if (!string.IsNullOrEmpty(name))
        {
            sqlQuery.Where($"LOWER(u.full_name) LIKE LOWER('%{name}%')");
        }

        sqlQuery.GroupBy(" v.manager,u.full_name").OrderBy(" u.full_name", orderBy);


        return sqlQuery.Build();
    }

    public static string SuperIntendentSeriesQuery(string name, string orderBy)
    {

        if (string.IsNullOrEmpty(orderBy))
            orderBy = "ASC"; // Default order
        else
            orderBy = orderBy.ToUpper() == "DESC" ? "DESC" : "ASC";


        var sqlQuery = new SqlQueryBuilder()
                        .Select(" v.superintendent AS SuperintendentId, u.full_name AS SuperintendentName")
                        .From(" vessel_performance_gold.dbo.vessel v")
                        .InnerJoin(" vessel_performance_gold.dbo.[user] u ON v.superintendent = u.user_id")
                        .Where(" WHERE v.superintendent IS NOT NULL ");

        if (!string.IsNullOrEmpty(name))
        {
            sqlQuery.Where($"LOWER(u.full_name) LIKE LOWER('%{name}%')");
        }

        sqlQuery.GroupBy(" v.manager,u.full_name").OrderBy(" u.full_name", orderBy);


        return sqlQuery.Build();
    }


    public static string GetStackedCostQuery(VesselConstant.VesselConfig config, string year, SeriesDropdown serieType, string columnCase, string series, string orderBy)
    {
        var userCondition = new List<SeriesDropdown> { SeriesDropdown.VesselName, SeriesDropdown.Manager, SeriesDropdown.Superintendent }; // Define the user condition types

        var selectAlias = (userCondition.Contains(serieType) && serieType != SeriesDropdown.VesselName) ? "u." : "v.";
        string tableName = config.TableName;
        string alias = config.AliasTableName;
        string yearColumn = config.YearColumn;
        string seriesTypeUse = selectAlias + ConstantValue.SeriesType[serieType];
        string joinUser = string.Empty;
        string selectUser = string.Empty;

        if (serieType == SeriesDropdown.Manager)
        {
            joinUser = "v.manager";
            selectUser += $",{joinUser} as Manager";
        }

        if (serieType == SeriesDropdown.Superintendent)
        {
            joinUser = "v.superintendent";
            selectUser += $",{joinUser} as Superintendent";
        }

        if (serieType == SeriesDropdown.VesselName)
        {
            joinUser = "v.vessel_id ";
            selectUser += $",{joinUser} as VesselId";
        }

        if (string.IsNullOrEmpty(orderBy))
            orderBy = "ASC"; // Default order
        else
            orderBy = orderBy.ToUpper() == "DESC" ? "DESC" : "ASC";

        var selectCase = $@"CASE 
                            WHEN {alias}.{columnCase} >= 0 and {alias}.{columnCase} <= 2 then 'group_a'
                            WHEN {alias}.{columnCase} > 2 and {alias}.{columnCase} <= 4 then 'group_b'
                            WHEN {alias}.{columnCase} > 4 and {alias}.{columnCase} <= 6 then 'group_c'
                            WHEN {alias}.{columnCase} > 6 and {alias}.{columnCase} <= 8 then 'group_d'
                            WHEN {alias}.{columnCase} > 8 and {alias}.{columnCase} <= 10 then 'group_e'
                            ELSE 'out_of_range'   
                        END as region {selectUser}";

        var selectColumn = $@" COUNT(*) as CountData, 
                            t.total_data as TotalData,
                            g.series as StackGroup ,
                            g.region as RangeGroup,
                            CAST(COUNT(*) * 100.0 / t.total_data AS DECIMAL(5,2)) AS Percentage";

        var groupedCostQuery = new SqlQueryBuilder()
                        .Select($"{seriesTypeUse} as series, {selectCase}")
                        .From($"{tableName} {alias}")
                        .InnerJoin($"vessel_performance_gold.dbo.vessel v ON {alias}.vessel_id = v.vessel_id");

        if (userCondition.Contains(serieType) && (serieType != SeriesDropdown.VesselName))
        {
            groupedCostQuery.InnerJoin($"vessel_performance_gold.dbo.[user] u ON u.user_id = {joinUser}");
        }

        var groupedQuery = groupedCostQuery.Where($"{yearColumn} = {year}").Build();

        var cteSqlQuery = new SqlQueryBuilder()
                        .WithCte("groupedCTE", groupedQuery)
                        .WithCte("totalCTE", "SELECT COUNT(*) AS total_data FROM groupedCTE")
                        .Select(selectColumn)
                        .From("groupedCTE g")
                        .InnerJoin("totalCTE t ON 1 = 1");


        if (!string.IsNullOrEmpty(series))
        {
            var whereClause = $"LOWER(g.series) IN ({series.ToLower()})";
            if (serieType == SeriesDropdown.Manager)
            {
                whereClause = $"g.Manager IN ({series})";
            }
            else if (serieType == SeriesDropdown.Superintendent)
            {
                whereClause = $"g.Superintendent IN ({series})";
            }
            else if (serieType == SeriesDropdown.VesselName)
            {
                whereClause = $"g.VesselId IN ({series})";
            }
            else if (serieType == SeriesDropdown.FleetGroup)
            {
                if (series.Contains("null"))
                {
                    var seriesParam = string.Empty;
                    var arraySeries = series.Split(',').ToList();
                    arraySeries.Remove("'null'");
                    if(arraySeries.Count > 0)
                    {
                        seriesParam = string.Join(",", arraySeries);
                        whereClause = $"LOWER(g.series) IN ({seriesParam.ToLower()})";
                        whereClause += $" or g.series IS NULL";    
                    }
                    else
                    {                                                
                        whereClause = $" g.series IS NULL";
                    }
                    
                }
            }
            cteSqlQuery.Where($"{whereClause}");
        }

        var resultQ = cteSqlQuery.GroupBy($"g.series, g.region, t.total_data")
                     .OrderBy("COUNT(*)", orderBy)
                     .Build();


        return resultQ;
    }

}