using System;
using BergeBulk.Modules.Users.Application.Projection;
using BergeBulk.Modules.Vessel.Application.Consstant;
using BergeBulk.Modules.Vessel.Application.DTOs;
using BergeBulk.Modules.Vessel.Domain.Interfaces;
using BergeBulk.Modules.Vessel.Infrastructur.Queries.Builders;
using BergeBulk.Shared.Base.DTOs;
using BergeBulk.Shared.Database;
using Dapper;

namespace BergeBulk.Modules.Vessel.Infrastructur.Persistence;

public class StackedRepository : IStackedRepostiory
{
    private readonly IFabricTokenConnection _fabricTokenConnection;

    public StackedRepository(IFabricTokenConnection fabricTokenConnection)
    {
        _fabricTokenConnection = fabricTokenConnection;
    }
   
    public async ValueTask<List<VesselStackedChartProjection>> GetListCostVesselAsync(VesselChartFilterDto filter)
    {
        var vesselTableConfig = VesselConstant.VesselTableConfig[filter.DashboardType.ToString()];
        string columnName = VesselConstant.VesselColumnKey[filter.KpiType.ToString()];
        string series = string.Empty;
        if (filter.Series != null && filter.Series.Count > 0)
        {
           series = string.Join(",", filter.Series.Select(x => $"'{x}'"));
        }
        var parameter = new
        {
            Year = filter.Year
        };

        using var sqlConnection = await _fabricTokenConnection.CreateOpenConnectionAsync();
        var query = StackedQueryBuilder.GetStackedCostQuery(vesselTableConfig, "@Year",filter.SeriesType.Value, columnName, series, string.Empty);
        var result = await sqlConnection.QueryAsync<VesselStackedChartProjection>(query,parameter);
        return result.ToList();
    }

}
