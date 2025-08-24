using BergeBulk.Shared.Database;
using BergeBulk.Modules.Vessel.Domain.Interfaces;
using Dapper;
using BergeBulk.Modules.Users.Application.Projection;
using BergeBulk.Modules.Vessel.Application.DTOs;
using BergeBulk.Modules.Vessel.Infrastructur.Queries.Builders;
using static BergeBulk.Modules.Vessel.Infrastructur.Queries.Parameters.VesselQueryParameter;
using BergeBulk.Modules.Vessel.Application.Consstant;
using BergeBulk.Modules.Vessel.Application.Projection;
using System.Reflection.Metadata;
using BergeBulk.Shared.Base.DTOs;

namespace BergeBulk.Modules.Vessel.Infrastructur.Persistence
{
    public class VesselRepository : IVesselRepository
    {
        private readonly IFabricTokenConnection _fabricTokenConnection;

        public VesselRepository(IFabricTokenConnection fabricTokenConnection)
        {
            _fabricTokenConnection = fabricTokenConnection;
        }


        public VesselSingleDataQueryParameter LoadVesselSingleQueryParameter(VesselChartFilterDto filter, out DynamicParameters dynamicParameters)
        {
            string filterYearQuery = string.Empty;
            var vesselTableConfig = VesselConstant.VesselTableConfig[filter.DashboardType.ToString()];
            string columnName = VesselConstant.VesselColumnKey[filter.KpiType.ToString()];
            string yearQuery = $@"{vesselTableConfig.YearColumn} = @YearQuery";
            filterYearQuery = filter.Year;
            string vesselNameGroupChart = string.Join("', '", filter.VesselNameGroupChart ?? new List<string>());
            string vesselIdQuery = "";
            string vesselTypeQuery = $@"";
            string vesselManagerQuery = $@"";
            string vesselSuperintendentQuery = $@"";
            string vesselShipyardQuery = $@"";
            string vesselFleetGroupQuery = $@"";

            dynamicParameters = new DynamicParameters();

            // filter vessel id
            if (filter?.VesselId?.Count > 0)
            {
                var vesselIdList = string.Join(",", filter.VesselId.Select(t => $"'{t}'"));
                vesselIdQuery = $"AND v.vessel_id IN @VesselIdList";
                dynamicParameters.Add("VesselIdList", filter.VesselId.Select(t => $"{t}").ToList());
            }

            // filter vessel type
            if (filter?.VesselType?.Count > 0)
            {
                var typeList = string.Join(",", filter.VesselType.Select(t => $"'{t}'"));
                vesselTypeQuery = $@"AND v.type IN @VesselTypeList";
                dynamicParameters.Add("VesselTypeList", filter.VesselType.Select(t => $"{t}").ToList());
            }

            // filter vessel manager
            if (filter?.VesselManager?.Count > 0)
            {
                var managerList = string.Join(",", filter.VesselManager.Select(t => $"'{t}'"));
                vesselManagerQuery = $@"AND v.manager IN @VesselManagerList";
                dynamicParameters.Add("VesselManagerList", filter.VesselManager.Select(t => $"{t}").ToList());
            }

            // filter vessel superintendent
            if (filter?.VesselSuperintendent?.Count > 0)
            {
                var vesselSuperintendentList = string.Join(",", filter.VesselSuperintendent.Select(t => $"'{t}'"));
                vesselManagerQuery = $@"AND v.superintendent IN @VesselSuperintendentList";
                dynamicParameters.Add("VesselSuperintendentList", filter.VesselSuperintendent.Select(t => $"{t}").ToList());
            }

            // filter vessel shipyard
            if (filter?.VesselShipyard?.Count > 0)
            {
                var vesselShipyardList = string.Join(",", filter.VesselShipyard.Select(t => $"'{t}'"));
                vesselShipyardQuery = $@"AND v.shipyard IN @VesselShipyardList";
                dynamicParameters.Add("VesselShipyardList", filter.VesselShipyard.Select(t => $"{t}").ToList());
            }

            // filter vessel fleet group
            if (filter?.VesselFleetGroup?.Count > 0)
            {
                // null = Vessel that doesn't belong to any fleet group
                bool includeNull = filter.VesselFleetGroup.Contains("null");

                // Fleet that has a group (A, B, or C)
                var groupedFleets = filter.VesselFleetGroup
                    .Where(t => t != "null")
                    .ToList();

                // Query to contain vessel that does not belong to any fleet group
                // Remove the "null" so the result is not duplicated
                if (groupedFleets.Count > 0)
                {
                    var vesselFleetGroupList = string.Join(",", groupedFleets.Select(t => $"'{t}'"));

                    if (includeNull)
                    {
                        vesselFleetGroupQuery = $@"AND (v.fleet_group IS NULL OR v.fleet_group IN @VesselFleetGroupList)";
                    }
                    else
                    {
                        vesselFleetGroupQuery = $@"AND v.fleet_group IN @VesselFleetGroupList";
                    }
                    dynamicParameters.Add("VesselFleetGroupList", groupedFleets.Select(t => $"{t}").ToList());
                }
                else if (includeNull)
                {
                    vesselFleetGroupQuery = "AND v.fleet_group IS NULL";
                    //dynamicParameters.Add("VesselFleetGroupNull", DBNull.Value);
                }
            }



            if (filter.DashboardType == DashboardType.Cost)
            {

                if (!string.IsNullOrEmpty(filter?.SpesificKpiTypeValue))
                {
                    filterYearQuery = $"{filter.SpesificKpiTypeValue}";
                    yearQuery = $@"{vesselTableConfig.YearColumn} = @YearQuery";
                }
            }
            dynamicParameters.Add("YearQuery", filterYearQuery);

            return new VesselSingleDataQueryParameter
            {
                ColumnName = columnName,
                TableName = vesselTableConfig.TableName,
                YearQuery = yearQuery,
                AliasTableName = vesselTableConfig.AliasTableName,
                VesselNames = vesselNameGroupChart,
                VesselTypeQuery = vesselTypeQuery,
                VesselManagerQuery = vesselManagerQuery,
                VesselSuperintendentQuery = vesselSuperintendentQuery,
                VesselShipyardQuery = vesselShipyardQuery,
                VesselFleetGroupQuery = vesselFleetGroupQuery,
                VesselIdQuery = vesselIdQuery,
            };
        }

        public async Task<List<VesselSingleChartProjection>> GetVesselSingleChart(VesselChartFilterDto filter)
        {
            using var sqlConnection = await _fabricTokenConnection.CreateOpenConnectionAsync();

            DynamicParameters dynamicParameters;
            VesselSingleDataQueryParameter queryParameter = LoadVesselSingleQueryParameter(filter, out dynamicParameters);
            var sql = VesselQueryBuilder.GetVesselSingleDataQuery(queryParameter);
            var result = await sqlConnection.QueryAsync<VesselSingleChartProjection>(sql, dynamicParameters);
            return result.ToList();
        }

        public async Task<List<VesselListVesselProjection>> GetListVessel(VesselChartFilterDto filter)
        {
            using var sqlConnection = await _fabricTokenConnection.CreateOpenConnectionAsync();

            DynamicParameters dynamicParameters;
            VesselSingleDataQueryParameter queryParameter = LoadVesselSingleQueryParameter(filter, out dynamicParameters);
            var sql = VesselQueryBuilder.GetListVesselDataQuery(queryParameter);
            var result = await sqlConnection.QueryAsync<VesselListVesselProjection>(sql, dynamicParameters);
            return result.ToList();
        }

        public async Task<List<VesselNameDropdownProjection>> GetVesselNameDropdown(GlobalFilterDto vesselName)
        {
            using var sqlConnection = await _fabricTokenConnection.CreateOpenConnectionAsync();

            var whereClauses = new List<string>();
            // "No Grouping" requires special WHERE query "v.fleet_group IS NULL"
            var searchNull = false;

            var dynamicParameters = new DynamicParameters();
            // Build WHERE clause
            if (vesselName.VesselFleetGroup?.Any() == true)
            {
                whereClauses.Add($"v.fleet_group IN @VesselFleetGroup");
                dynamicParameters.Add("VesselFleetGroup", vesselName.VesselFleetGroup);

                if (vesselName.VesselFleetGroup.Contains("null")) searchNull = true;
            }

            if (vesselName.VesselId?.Any() == true)
            {
                whereClauses.Add("v.vessel_id IN @VesselId");
                dynamicParameters.Add("VesselId", vesselName.VesselId);
            }

            if (vesselName.VesselType?.Any() == true)
            {
                whereClauses.Add("v.type IN @VesselType");
                dynamicParameters.Add("VesselType", vesselName.VesselType);
            }

            if (vesselName.VesselManager?.Any() == true)
            {
                whereClauses.Add("v.manager IN @VesselManager");
                dynamicParameters.Add("VesselManager", vesselName.VesselManager);
            }

            if (vesselName.VesselSuperintendent?.Any() == true)
            {
                whereClauses.Add("v.superintendent IN @VesselSuperintendent");
                dynamicParameters.Add("VesselSuperintendent", vesselName.VesselSuperintendent);
            }

            if (vesselName.VesselShipyard?.Any() == true)
            {
                whereClauses.Add("v.shipyard IN @VesselShipyard");
                dynamicParameters.Add("VesselShipyard", vesselName.VesselShipyard);
            }


            if (!string.IsNullOrEmpty(vesselName.SearchString))
            {
                whereClauses.Add("LOWER(v.name) LIKE @SearchString");
                dynamicParameters.Add("SearchString", $"%{vesselName.SearchString.ToLower()}%");
            }

            string whereQuery = whereClauses.Count != 0 ? " WHERE " + string.Join(" AND ", whereClauses) : "";


            if (searchNull) whereQuery += " OR v.fleet_group IS NULL";


            string sql = VesselQueryBuilder.GetVesselNameDropdownQuery(whereQuery);

            var result = await sqlConnection.QueryAsync<VesselNameDropdownProjection>(sql, dynamicParameters);
            return result.ToList();
        }

        public async Task<List<VesselShipyardDropdownProjection>> GetVesselShipyardDropdown(GlobalFilterDto shipyardName)
        {
            using var sqlConnection = await _fabricTokenConnection.CreateOpenConnectionAsync();

            var whereClauses = new List<string>();
            // "No Grouping" requires special WHERE query "v.fleet_group IS NULL"
            var searchNull = false;

            var dynamicParameters = new DynamicParameters();
            // Build WHERE clause
            if (shipyardName.VesselFleetGroup?.Any() == true)
            {
                whereClauses.Add($"v.fleet_group IN @VesselFleetGroup");
                dynamicParameters.Add("VesselFleetGroup", shipyardName.VesselFleetGroup);

                if (shipyardName.VesselFleetGroup.Contains("null")) searchNull = true;
            }

            if (shipyardName.VesselId?.Any() == true)
            {
                whereClauses.Add("v.vessel_id IN @VesselId");
                dynamicParameters.Add("VesselId", shipyardName.VesselId);
            }

            if (shipyardName.VesselType?.Any() == true)
            {
                whereClauses.Add("v.type IN @VesselType");
                dynamicParameters.Add("VesselType", shipyardName.VesselType);
            }

            if (shipyardName.VesselManager?.Any() == true)
            {
                whereClauses.Add("v.manager IN @VesselManager");
                dynamicParameters.Add("VesselManager", shipyardName.VesselManager);
            }

            if (shipyardName.VesselSuperintendent?.Any() == true)
            {
                whereClauses.Add("v.superintendent IN @VesselSuperintendent");
                dynamicParameters.Add("VesselSuperintendent", shipyardName.VesselSuperintendent);
            }

            if (shipyardName.VesselShipyard?.Any() == true)
            {
                whereClauses.Add("v.shipyard IN @VesselShipyard");
                dynamicParameters.Add("VesselShipyard", shipyardName.VesselShipyard);
            }

            if (!string.IsNullOrEmpty(shipyardName.SearchString))
            {
                whereClauses.Add("LOWER(v.shipyard) LIKE @SearchString");
                dynamicParameters.Add("SearchString", $"%{shipyardName.SearchString.ToLower()}%");
            }

            whereClauses.Add("v.shipyard IS NOT NULL");

            var parameter = new
            {
                ShipyardName = "%" + shipyardName + "%"
            };

            string whereQuery = whereClauses.Count != 0 ? " WHERE " + string.Join(" AND ", whereClauses) : "";

            if (searchNull) whereQuery += " OR v.fleet_group IS NULL";


            string sql = VesselQueryBuilder.GetShipyardDropdownQuery(whereQuery);

            var result = await sqlConnection.QueryAsync<VesselShipyardDropdownProjection>(sql, dynamicParameters);
            return result.ToList();
        }

        public async Task<List<VesselTypeDropdownProjection>> GetVesselTypeDropdown(GlobalFilterDto vesselType)
        {
            using var sqlConnection = await _fabricTokenConnection.CreateOpenConnectionAsync();

            var whereClauses = new List<string>();
            // "No Grouping" requires special WHERE query "v.fleet_group IS NULL"
            var searchNull = false;

            var dynamicParameters = new DynamicParameters();
            // Build WHERE clause
            if (vesselType.VesselFleetGroup?.Any() == true)
            {
                whereClauses.Add($"v.fleet_group IN @VesselFleetGroup");
                dynamicParameters.Add("VesselFleetGroup", vesselType.VesselFleetGroup);

                if (vesselType.VesselFleetGroup.Contains("null")) searchNull = true;
            }

            if (vesselType.VesselId?.Any() == true)
            {
                whereClauses.Add("v.vessel_id IN @VesselId");
                dynamicParameters.Add("VesselId", vesselType.VesselId);
            }

            if (vesselType.VesselType?.Any() == true)
            {
                whereClauses.Add("v.type IN @VesselType");
                dynamicParameters.Add("VesselType", vesselType.VesselType);
            }

            if (vesselType.VesselManager?.Any() == true)
            {
                whereClauses.Add("v.manager IN @VesselManager");
                dynamicParameters.Add("VesselManager", vesselType.VesselManager);
            }

            if (vesselType.VesselSuperintendent?.Any() == true)
            {
                whereClauses.Add("v.superintendent IN @VesselSuperintendent");
                dynamicParameters.Add("VesselSuperintendent", vesselType.VesselSuperintendent);
            }

            if (vesselType.VesselShipyard?.Any() == true)
            {
                whereClauses.Add("v.shipyard IN @VesselShipyard");
                dynamicParameters.Add("VesselShipyard", vesselType.VesselShipyard);
            }

            if (!string.IsNullOrEmpty(vesselType.SearchString))
            {
                whereClauses.Add("LOWER(v.type) LIKE @SearchString");
                dynamicParameters.Add("SearchString", $"%{vesselType.SearchString.ToLower()}%");
            }

            whereClauses.Add("v.type IS NOT NULL");

            var parameter = new
            {
                VesselType = "%" + vesselType + "%"
            };

            string whereQuery = whereClauses.Count != 0 ? " WHERE " + string.Join(" AND ", whereClauses) : "";

            if (searchNull) whereQuery += " OR v.fleet_group IS NULL";


            string sql = VesselQueryBuilder.GetVesselTypeDropdownQuery(whereQuery);

            var result = await sqlConnection.QueryAsync<VesselTypeDropdownProjection>(sql, dynamicParameters);
            return result.ToList();
        }

        public async Task<List<VesselFleetGroupDropdownProjection>> GetFleetGroupDropdown(GlobalFilterDto fleetGroup)
        {
            using var sqlConnection = await _fabricTokenConnection.CreateOpenConnectionAsync();

            var whereClauses = new List<string>();
            // "No Grouping" requires special WHERE query "v.fleet_group IS NULL"
            var searchNull = false;

            var dynamicParameters = new DynamicParameters();
            // Build WHERE clause
            if (fleetGroup.VesselFleetGroup?.Any() == true)
            {
                whereClauses.Add($"v.fleet_group IN @VesselFleetGroup");
                dynamicParameters.Add("VesselFleetGroup", fleetGroup.VesselFleetGroup);

                if (fleetGroup.VesselFleetGroup.Contains("null")) searchNull = true;
            }

            if (fleetGroup.VesselId?.Any() == true)
            {
                whereClauses.Add("v.vessel_id IN @VesselId");
                dynamicParameters.Add("VesselId", fleetGroup.VesselId);
            }

            if (fleetGroup.VesselType?.Any() == true)
            {
                whereClauses.Add("v.type IN @VesselType");
                dynamicParameters.Add("VesselType", fleetGroup.VesselType);
            }

            if (fleetGroup.VesselManager?.Any() == true)
            {
                whereClauses.Add("v.manager IN @VesselManager");
                dynamicParameters.Add("VesselManager", fleetGroup.VesselManager);
            }

            if (fleetGroup.VesselSuperintendent?.Any() == true)
            {
                whereClauses.Add("v.superintendent IN @VesselSuperintendent");
                dynamicParameters.Add("VesselSuperintendent", fleetGroup.VesselSuperintendent);
            }

            if (fleetGroup.VesselShipyard?.Any() == true)
            {
                whereClauses.Add("v.shipyard IN @VesselShipyard");
                dynamicParameters.Add("VesselShipyard", fleetGroup.VesselShipyard);
            }

            if (!string.IsNullOrEmpty(fleetGroup.SearchString))
            {
                whereClauses.Add("LOWER(v.fleet_group) LIKE @SearchString");
                dynamicParameters.Add("SearchString", $"%{fleetGroup.SearchString.ToLower()}%");
            }


            var parameter = new
            {
                FleetGroup = "%" + fleetGroup + "%"
            };

            string whereQuery = whereClauses.Count != 0 ? " WHERE " + string.Join(" AND ", whereClauses) : "";

            if (searchNull) whereQuery += " OR v.fleet_group IS NULL";


            string sql = VesselQueryBuilder.GetFleetGroupDropdownQuery(whereQuery);

            var result = await sqlConnection.QueryAsync<VesselFleetGroupDropdownProjection>(sql, dynamicParameters);
            return result.ToList();
        }

        public async Task<List<VesselSeriesDropdownProjection>> GetVesselSeriesDropdown(SeriesDropdownDto series)
        {
            using var sqlConnection = await _fabricTokenConnection.CreateOpenConnectionAsync();

            var whereClauses = new List<string>();
            var column = "";
            var identifier = "";

            // "No Grouping" requires special WHERE query "v.fleet_group IS NULL"
            var searchNull = false;


            // Determine table column to query from
            switch (series?.Type)
            {
                case VesselSeriesType.FleetGroup:
                    column = "fleet_group";
                    break;
                case VesselSeriesType.VesselType:
                    column = "type";
                    break;
                case VesselSeriesType.VesselName:
                    identifier = "vessel_id";
                    column = "name";
                    break;
                case VesselSeriesType.Shipyard:
                    column = "shipyard";
                    break;
            }

            var dynamicParameters = new DynamicParameters();
            // Build WHERE clause
            if (series.VesselFleetGroup?.Any() == true)
            {
                whereClauses.Add($"v.fleet_group IN @VesselFleetGroup");
                dynamicParameters.Add("VesselFleetGroup", series.VesselFleetGroup);

                if (series.VesselFleetGroup.Contains("null")) searchNull = true;
            }

            if (series.VesselId?.Any() == true)
            {
                whereClauses.Add("v.vessel_id IN @VesselId");
                dynamicParameters.Add("VesselId", series.VesselId);
            }

            if (series.VesselType?.Any() == true)
            {
                whereClauses.Add("v.type IN @VesselType");
                dynamicParameters.Add("VesselType", series.VesselType);
            }

            if (series.VesselManager?.Any() == true)
            {
                whereClauses.Add("v.manager IN @VesselManager");
                dynamicParameters.Add("VesselManager", series.VesselManager);
            }

            if (series.VesselSuperintendent?.Any() == true)
            {
                whereClauses.Add("v.superintendent IN @VesselSuperintendent");
                dynamicParameters.Add("VesselSuperintendent", series.VesselSuperintendent);
            }

            if (series.VesselShipyard?.Any() == true)
            {
                whereClauses.Add("v.shipyard IN @VesselShipyard");
                dynamicParameters.Add("VesselShipyard", series.VesselShipyard);
            }


            string whereQuery = whereClauses.Count != 0 ? " WHERE " + string.Join(" AND ", whereClauses) : "";

            if (searchNull) whereQuery += " OR v.fleet_group IS NULL";


            string sql = VesselQueryBuilder.GetVesselSeriesDropdownQuery(identifier, column, whereQuery);

            var result = await sqlConnection.QueryAsync<VesselSeriesDropdownProjection>(sql, dynamicParameters);
            return result.ToList();
        }

        public async Task<VesselDetailsProjection> GetVesselDetails(VesselDetailsParameterDto parameter)
        {
            using var sqlConnection = await _fabricTokenConnection.CreateOpenConnectionAsync();
            var param = new
            {
                VesselId = parameter.VesselId,
            };
            var sql = VesselQueryBuilder.GetVesselDetailsQuery("@VesselId", parameter.Year);
            var result = await sqlConnection.QueryAsync<VesselDetailsProjection>(sql, param);
            return result.FirstOrDefault();
        }
        public async Task<VesselSafetyDetailsProjection> GetVesselSafetyDetails(VesselDetailsParameterDto parameter)
        {
            using var sqlConnection = await _fabricTokenConnection.CreateOpenConnectionAsync();
            var param = new
            {
                VesselId = parameter.VesselId,
                Year = parameter.Year
            };
            var sql = VesselQueryBuilder.GetVesselSafetyDetailsQuery("@VesselId", "@Year");
            var result = await sqlConnection.QueryAsync<VesselSafetyDetailsProjection>(sql, param);
            return result.FirstOrDefault();
        }

        public async Task<VesselReliabilityDetailsProjection> GetVesselReliabilityDetails(VesselDetailsParameterDto parameter)
        {
            using var sqlConnection = await _fabricTokenConnection.CreateOpenConnectionAsync();

            var sql = VesselQueryBuilder.GetVesselReliabilityDetailsQuery(parameter.VesselId, parameter.Year);
            var result = await sqlConnection.QueryAsync<VesselReliabilityDetailsProjection>(sql);
            return result.FirstOrDefault();
        }

        public async Task<VesselQualityDetailsProjection> GetVesselQualityDetails(VesselDetailsParameterDto parameter)
        {
            using var sqlConnection = await _fabricTokenConnection.CreateOpenConnectionAsync();

            var sql = VesselQueryBuilder.GetVesselQualityDetailsQuery(parameter.VesselId, parameter.Year);
            var result = await sqlConnection.QueryAsync<VesselQualityDetailsProjection>(sql);
            return result.FirstOrDefault();
        }


        public async Task<List<CostOpexProjection>> GetVesselCostDetails(VesselCostDetailsParameterDto parameter)
        {
            using var sqlConnection = await _fabricTokenConnection.CreateOpenConnectionAsync();

            int fromYear = parameter.Year - parameter.RangeYear + 1;
            var yearQuery = $"AND c.posting_year BETWEEN @FromYear AND @Year";

            var param = new
            {
                VesselId = parameter.VesselId,
                Year = parameter.Year,
                FromYear = fromYear
            };

            var query = VesselQueryBuilder.GetVesselCostDetailsQuery("@VesselId", yearQuery);

            var result = await sqlConnection.QueryAsync<CostOpexProjection>(query, param);

            return result.ToList();
        }

        public async Task<List<SafetyWeightProjection>> GetVesselDetailsWeight(List<string> weightList, string vesselConfigTableKey)
        {
            var vesselTableConfig = VesselConstant.VesselTableConfig[vesselConfigTableKey];
            using var sqlConnection = await _fabricTokenConnection.CreateOpenConnectionAsync();
            var param = new
            {
                WeightList = weightList
            };
            var sql = VesselQueryBuilder.GetVesselDetailsWeight("@WeightList", vesselTableConfig);
            var result = await sqlConnection.QueryAsync<SafetyWeightProjection>(sql, param);

            return result.ToList();
        }

        // Chart data for Average Overall KPI (per KPI data)
        public async Task<VesselOverallValueProjection> GetOverallValue(VesselChartFilterDto filter)
        {            
            using var sqlConnection = await _fabricTokenConnection.CreateOpenConnectionAsync();

            DynamicParameters dynamicParameters;
            VesselSingleDataQueryParameter queryParameter = LoadVesselSingleQueryParameter(filter, out dynamicParameters);

             var sql = VesselQueryBuilder.GetAvgOverallKpi(queryParameter);

            var result = await sqlConnection.QueryAsync<VesselOverallValueProjection>(sql, dynamicParameters);

            return result.FirstOrDefault() ?? new VesselOverallValueProjection();
        }
        // Chart data for Average Chart Setting (when ChartValue = Average)
        public async Task<List<VesselAverageChartProjection>> GetAvgValue(SeriesDropdown series, VesselChartFilterDto filter)
        {
            using var sqlConnection = await _fabricTokenConnection.CreateOpenConnectionAsync();

            DynamicParameters dynamicParameters;
            VesselSingleDataQueryParameter queryParameter = LoadVesselSingleQueryParameter(filter, out dynamicParameters);
            
            var sql = VesselQueryBuilder.GetAverageValue(series, queryParameter);
            var result = await sqlConnection.QueryAsync<VesselAverageChartProjection>(sql, dynamicParameters);

            return result.ToList();
        }
        // "Other" chart data for Average Chart Setting (when ChartValue = Average)
        // Used when series chosen is less than 5 (4, if fleet group)
        public async Task<VesselAverageChartProjection> GetOtherAvgValue(SeriesDropdown series,VesselChartFilterDto filter)
        {
            using var sqlConnection = await _fabricTokenConnection.CreateOpenConnectionAsync();

            DynamicParameters dynamicParameters;
            VesselSingleDataQueryParameter queryParameter = LoadVesselSingleQueryParameter(filter, out dynamicParameters);
            
            var sql = VesselQueryBuilder.GetOtherAverageValue(series, queryParameter);
            var result = await sqlConnection.QueryAsync<VesselAverageChartProjection>(sql, dynamicParameters);

            return result.FirstOrDefault() ?? new VesselAverageChartProjection
            {
                Series = "Other",
                AverageValue = 0
            };
        }

        // Chart data for Average Vessel Scoring (per vessel)
        // For List of Vessel
        public async Task<List<AverageVesselKpiProjection>> GetAverageVesselKpiValue(VesselChartFilterDto filter)
        {
            var whereClauses = new List<string>();
            using var sqlConnection = await _fabricTokenConnection.CreateOpenConnectionAsync();

            var searchNull = false;

            var Year = filter.Year;

            var parameters = new DynamicParameters();

            // Build WHERE clause
            if (filter.VesselId?.Any() == true)
            {
                parameters.Add("@VesselId", filter.VesselId);
                whereClauses.Add("v.vessel_id IN @VesselId");
            }
            if (filter.VesselType?.Any() == true)
            {
                parameters.Add("@VesselType", filter.VesselType);
                whereClauses.Add("v.type IN @VesselType");
            }
            if (filter.VesselFleetGroup?.Any() == true)
            {
                parameters.Add("@VesselFleetGroup", filter.VesselFleetGroup);
                whereClauses.Add("v.fleet_group IN @VesselFleetGroup");
            }
            if (filter.VesselManager?.Any() == true)
            {
                parameters.Add("@VesselManager", filter.VesselManager);
                whereClauses.Add("v.manager IN @VesselManager");
            }

            if (filter.VesselSuperintendent?.Any() == true)
            {
                parameters.Add("@VesselSuperintendent", filter.VesselSuperintendent);
                whereClauses.Add("v.superintendent IN @VesselSuperintendent");
            }
            if (filter.VesselShipyard?.Any() == true)
            {
                parameters.Add("@VesselShipyard", filter.VesselShipyard);
                whereClauses.Add("v.shipyard IN @VesselShipyard");
            }

            string whereQuery = whereClauses.Count != 0 ? " WHERE " + string.Join(" AND ", whereClauses) : "";

            if (searchNull) whereQuery += " OR v.fleet_group IS NULL";

            string sql = VesselQueryBuilder.GetAvgVesselKpi(Year, whereQuery);
            var result = await sqlConnection.QueryAsync<AverageVesselKpiProjection>(sql, parameters);
            return result.ToList();

        }

        // Chart data for Average Vessel Scoring (per vessel)
        // For Chart
        public async Task<List<AverageVesselKpiChartProjection>> GetAverageVesselKpiChart(VesselChartFilterDto filter)
        {
            var whereClauses = new List<string>();
            using var sqlConnection = await _fabricTokenConnection.CreateOpenConnectionAsync();

            var searchNull = false;

            var Year = filter.Year;

            var parameters = new DynamicParameters();

            // Build WHERE clause
            if (filter.VesselId?.Any() == true)
            {
                parameters.Add("@VesselId", filter.VesselId);
                whereClauses.Add("v.vessel_id IN @VesselId");
            }
            if (filter.VesselType?.Any() == true)
            {
                parameters.Add("@VesselType", filter.VesselType);
                whereClauses.Add("v.type IN @VesselType");
            }
            if (filter.VesselFleetGroup?.Any() == true)
            {
                parameters.Add("@VesselFleetGroup", filter.VesselFleetGroup);
                whereClauses.Add("v.fleet_group IN @VesselFleetGroup");
            }
            if (filter.VesselManager?.Any() == true)
            {
                parameters.Add("@VesselManager", filter.VesselManager);
                whereClauses.Add("v.manager IN @VesselManager");
            }
            if (filter.VesselSuperintendent?.Any() == true)
            {
                parameters.Add("@VesselSuperintendent", filter.VesselSuperintendent);
                whereClauses.Add("v.superintendent IN @VesselSuperintendent");
            }
            if (filter.VesselShipyard?.Any() == true)
            {
                parameters.Add("@VesselShipyard", filter.VesselShipyard);
                whereClauses.Add("v.shipyard IN @VesselShipyard");
            }

            string whereQuery = whereClauses.Count != 0 ? " WHERE " + string.Join(" AND ", whereClauses) : "";

            if (searchNull) whereQuery += " OR v.fleet_group IS NULL";

            string sql = VesselQueryBuilder.GetAvgVesselKpiChart(Year, whereQuery);
            var result = await sqlConnection.QueryAsync<AverageVesselKpiChartProjection>(sql, parameters);
            return result.ToList();

        }


    }
}
