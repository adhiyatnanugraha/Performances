using BergeBulk.Shared.Database;
using Dapper;
using BergeBulk.Modules.Users.Application.Projection;
using BergeBulk.Modules.User.Domain.Interfaces;
using BergeBulk.Modules.User.Infrastructur.Queries.Builders;
using BergeBulk.Modules.User.Application.DTOs;

namespace BergeBulk.Modules.User.Infrastructur.Persistence
{
    public class UserRepository : IUserRepository
    {
        private readonly IFabricTokenConnection _fabricTokenConnection;

        public UserRepository(IFabricTokenConnection fabricTokenConnection)
        {
            _fabricTokenConnection = fabricTokenConnection;
        }

        public async Task<List<ManagerDropdownProjection>> GetManagerDropdown(GlobalFilterDto managerName)
        {
            using var sqlConnection = await _fabricTokenConnection.CreateOpenConnectionAsync();

            var whereClauses = new List<string>();
            // "No Grouping" requires special WHERE query "v.fleet_group IS NULL"
            var searchNull = false;

            var dynamicParameters = new DynamicParameters();
            // Build WHERE clause
            if (managerName.VesselFleetGroup?.Any() == true)
            {
                // whereClauses.Add(BuildInClause("v.fleet_group", series.VesselFleetGroup));
                whereClauses.Add($"v.fleet_group IN @VesselFleetGroup");
                dynamicParameters.Add("VesselFleetGroup", managerName.VesselFleetGroup);

                if (managerName.VesselFleetGroup.Contains("null")) searchNull = true;
            }

            if (managerName.VesselId?.Any() == true)
            {
                // whereClauses.Add(BuildInClause("v.vessel_id", series.VesselId));
                whereClauses.Add("v.vessel_id IN @VesselId");
                dynamicParameters.Add("VesselId", managerName.VesselId);
            }

            if (managerName.VesselType?.Any() == true)
            {
                whereClauses.Add("v.type IN @VesselType");
                dynamicParameters.Add("VesselType", managerName.VesselType);
            }

            if (managerName.VesselManager?.Any() == true)
            {
                whereClauses.Add("v.manager IN @VesselManager");
                dynamicParameters.Add("VesselManager", managerName.VesselManager);
            }

            if (managerName.VesselSuperintendent?.Any() == true)
            {
                whereClauses.Add("v.superintendent IN @VesselSuperintendent");
                dynamicParameters.Add("VesselSuperintendent", managerName.VesselSuperintendent);
            }

            if (managerName.VesselShipyard?.Any() == true)
            {
                whereClauses.Add("v.shipyard IN @VesselShipyard");
                dynamicParameters.Add("VesselShipyard", managerName.VesselShipyard);
            }

            if (!string.IsNullOrEmpty(managerName.SearchString))
            {
                whereClauses.Add("LOWER(u.full_name) LIKE @SearchString");
                dynamicParameters.Add("SearchString", $"%{managerName.SearchString.ToLower()}%");
            }

            whereClauses.Add(" v.manager IS NOT NULL ");

            var parameter = new
            {
                ManagerName = "%" + managerName + "%"
            };

            string whereQuery = whereClauses.Count != 0 ? " WHERE " + string.Join(" AND ", whereClauses) : "";

            if (searchNull) whereQuery += " OR v.fleet_group IS NULL";


            string sql = UserQueryBuilder.GetManagerDropdownQuery(whereQuery);

            var result = await sqlConnection.QueryAsync<ManagerDropdownProjection>(sql, dynamicParameters);
            return result.ToList();
        }

        public async Task<List<SuperintendentDropdownProjection>> GetSuperintendentDropdown(GlobalFilterDto superintendentName)
        {
            using var sqlConnection = await _fabricTokenConnection.CreateOpenConnectionAsync();

            var whereClauses = new List<string>();
            // "No Grouping" requires special WHERE query "v.fleet_group IS NULL"
            var searchNull = false;

            var dynamicParameters = new DynamicParameters();
            // Build WHERE clause
            if (superintendentName.VesselFleetGroup?.Any() == true)
            {
                // whereClauses.Add(BuildInClause("v.fleet_group", series.VesselFleetGroup));
                if (superintendentName.VesselFleetGroup.Contains("null"))
                {
                    var actualGroups = superintendentName.VesselFleetGroup.Where(g => g != "null").ToList();

                    if (actualGroups.Any())
                    {
                        whereClauses.Add("(v.fleet_group IN @VesselFleetGroup OR v.fleet_group IS NULL)");
                        dynamicParameters.Add("VesselFleetGroup", actualGroups);
                    }
                    else
                    {
                        whereClauses.Add("v.fleet_group IS NULL");
                    }
                }
                else
                {
                    whereClauses.Add("v.fleet_group IN @VesselFleetGroup");
                    dynamicParameters.Add("VesselFleetGroup", superintendentName.VesselFleetGroup);
                }
            }

            if (superintendentName.VesselId?.Any() == true)
            {
                whereClauses.Add("v.vessel_id IN @VesselId");
                dynamicParameters.Add("VesselId", superintendentName.VesselId);
            }

            if (superintendentName.VesselType?.Any() == true)
            {
                whereClauses.Add("v.type IN @VesselType");
                dynamicParameters.Add("VesselType", superintendentName.VesselType);
            }

            if (superintendentName.VesselManager?.Any() == true)
            {
                whereClauses.Add("v.manager IN @VesselManager");
                dynamicParameters.Add("VesselManager", superintendentName.VesselManager);
            }

            if (superintendentName.VesselSuperintendent?.Any() == true)
            {
                whereClauses.Add("v.superintendent IN @VesselSuperintendent");
                dynamicParameters.Add("VesselSuperintendent", superintendentName.VesselSuperintendent);
            }

            if (superintendentName.VesselShipyard?.Any() == true)
            {
                whereClauses.Add("v.shipyard IN @VesselShipyard");
                dynamicParameters.Add("VesselShipyard", superintendentName.VesselShipyard);
            }

            if (!string.IsNullOrEmpty(superintendentName.SearchString))
            {
                whereClauses.Add("LOWER(u.full_name) LIKE @SearchString");
                dynamicParameters.Add("SearchString", $"%{superintendentName.SearchString.ToLower()}%");
            }

            whereClauses.Add("v.superintendent IS NOT NULL");

            var parameter = new
            {
                SuperintendentName = "%" + superintendentName + "%"
            };

            string whereQuery = whereClauses.Count != 0 ? " WHERE " + string.Join(" AND ", whereClauses) : "";

            if (searchNull) whereQuery += " OR v.fleet_group IS NULL";


            string sql = UserQueryBuilder.GetSuperintendentDropdownQuery(whereQuery);

            var result = await sqlConnection.QueryAsync<SuperintendentDropdownProjection>(sql, dynamicParameters);
            return result.ToList();
        }

        public async Task<List<UserSeriesDropdownProjection>> GetUserSeriesDropdown(SeriesDropdownDto series)
        {
            using var sqlConnection = await _fabricTokenConnection.CreateOpenConnectionAsync();

            var searchNull = false;

            var whereClauses = new List<string>();
            string column = series?.Type switch
            {
                UserSeriesType.Manager => "full_name",
                UserSeriesType.Superintendent => "full_name",
                _ => "full_name"
            };

            var dynamicParameters = new DynamicParameters();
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

            string whereQuery = whereClauses.Count != 0 ? "WHERE " + string.Join(" AND ", whereClauses) : "";

            if (searchNull) whereQuery += "OR v.fleet_group IS NULL";


            string sql = UserQueryBuilder.GetUserSeriesDropdownQuery(column, whereQuery, series.Type);

            var result = await sqlConnection.QueryAsync<UserSeriesDropdownProjection>(sql, dynamicParameters);
            return result.ToList();
        }


    }
}
