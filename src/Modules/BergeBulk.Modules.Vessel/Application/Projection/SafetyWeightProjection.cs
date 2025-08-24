using System;

namespace BergeBulk.Modules.Vessel.Application.Projection;

public class SafetyWeightProjection
{
    public string Metric { get; set; }
    public int Weight { get; set; }

    public SafetyWeightProjection()
    {
        
    }
}
