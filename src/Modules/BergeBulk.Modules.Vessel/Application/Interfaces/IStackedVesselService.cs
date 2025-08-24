using System;
using BergeBulk.Modules.Users.Application.Projection;
using BergeBulk.Modules.Vessel.Application.DTOs;
using BergeBulk.Shared.Base.DTOs;

namespace BergeBulk.Modules.Vessel.Application.Interfaces;

public interface IStackedVesselService
{
    ValueTask<List<VesselDto>> GetListCostVesselAsync(VesselChartFilterDto filter);
}
