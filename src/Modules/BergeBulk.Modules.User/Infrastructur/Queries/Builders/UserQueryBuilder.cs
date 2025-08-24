using BergeBulk.Modules.User.Application.DTOs;

namespace BergeBulk.Modules.User.Infrastructur.Queries.Builders
{
    public class UserQueryBuilder
    {
        public static string GetManagerDropdownQuery(string searchQuery)
        {

            string query = $@"
                    SELECT DISTINCT
                        v.manager AS ManagerId,
                        u.full_name AS ManagerName
                    FROM vessel_performance_gold.dbo.vessel v
                    JOIN vessel_performance_gold.dbo.[user] u ON v.manager = u.user_id
                    {searchQuery}
                    ORDER BY u.full_name;
            ";

            return query;
        }

        public static string GetSuperintendentDropdownQuery(string searchQuery)
        {

            string query = $@"
                SELECT DISTINCT
                    v.superintendent AS SuperintendentId,
                    u.full_name AS SuperintendentName
                FROM vessel_performance_gold.dbo.vessel v
                JOIN vessel_performance_gold.dbo.[user] u ON v.superintendent = u.user_id
                {searchQuery}
                ORDER BY u.full_name;
            ";

            return query;
        }

        public static string GetUserSeriesDropdownQuery(string column, string whereQuery, UserSeriesType type)
        {

            string query = type switch
            {
                UserSeriesType.Manager => $@"
                SELECT DISTINCT 
                user_id AS Identifier,
                {column} AS Series
                    FROM vessel_performance_gold.dbo.vessel v
                JOIN vessel_performance_gold.dbo.[user] u ON v.manager = u.user_id
                {whereQuery}
                ORDER BY Series;
                ",

                UserSeriesType.Superintendent => $@"
                SELECT DISTINCT 
                user_id AS Identifier,
                {column} AS Series
                    FROM vessel_performance_gold.dbo.vessel v
                JOIN vessel_performance_gold.dbo.[user] u ON v.superintendent = u.user_id
                {whereQuery}
                ORDER BY Series;
                ",
            };
            return query;
        }

    }
}
