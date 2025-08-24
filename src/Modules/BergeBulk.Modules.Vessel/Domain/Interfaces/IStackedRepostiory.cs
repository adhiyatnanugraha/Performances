using System;
using BergeBulk.Modules.Users.Application.Projection;
using BergeBulk.Modules.Vessel.Application.DTOs;

namespace BergeBulk.Modules.Vessel.Domain.Interfaces;

public interface IStackedRepostiory
{
    ValueTask<List<VesselStackedChartProjection>> GetListCostVesselAsync(VesselChartFilterDto filter);
}
