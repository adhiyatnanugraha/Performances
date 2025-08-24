using System;
using BergeBulk.Modules.Users.Application.Projection;
using BergeBulk.Modules.Vessel.Application.DTOs;
using BergeBulk.Modules.Vessel.Application.Interfaces;
using BergeBulk.Modules.Vessel.Domain.Interfaces;
using BergeBulk.Shared.Base.DTOs;
using BergeBulk.Shared.Helpers;

namespace BergeBulk.Modules.Vessel.Application.Services;

public class StackedVesselService : IStackedVesselService
{
    private readonly IStackedRepostiory _stackedRepository;
    public StackedVesselService(IStackedRepostiory stackedRepository)
    {
        _stackedRepository = stackedRepository;
    }

    public async ValueTask<List<VesselDto>> GetListCostVesselAsync(VesselChartFilterDto filter)
    {
        var stackProjection = await _stackedRepository.GetListCostVesselAsync(filter);

        var result = stackProjection
                    .Select(x => x.RangeGroup)
                    .Distinct()
                    .ToList()
                    .Select(x => new VesselDto
                    {
                        Name = x,
                        LabelValue = stackProjection.Where(m => m.RangeGroup == x).Select(x => x.StackGroup).ToList(),
                        Value = stackProjection.Where(m => m.RangeGroup == x).Select(x => Convert.ToDecimal(x.CountData)).ToList(),
                        PercentageValue = stackProjection.Where(m => m.RangeGroup == x).Select(x => Convert.ToDecimal(x.Percentage)).ToList()
                    })
                    .ToList();
        

        return result;
    }


}
