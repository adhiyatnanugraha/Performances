using System;
using BergeBulk.Shared.Base.DTOs;

namespace BergeBulk.Shared.Helpers;

public class ConstantValue
{

    public static readonly string SAFETY = "safety";
    public static readonly string RELIABILITY = "reliability";

    public static readonly string QUALITY = "quality";
    public static readonly string TABLE_WEIGHT = "Weight";
    public static Dictionary<SeriesDropdown, string> SeriesType { get; } = new()
    {
        { SeriesDropdown.FleetGroup, "fleet_group" },
        { SeriesDropdown.VesselName, "name" },
        { SeriesDropdown.VesselType, "type" },
        { SeriesDropdown.Manager, "full_name" },
        { SeriesDropdown.Superintendent, "full_name" },
        { SeriesDropdown.Shipyard, "shipyard" }
    };

    public static Dictionary<string, IEnumerable<string>> WeightList { get; } = new Dictionary<string, IEnumerable<string>>
    {
        { "reliability", new List<string> { "norm_tot_pms", "norm_pms_critical", "norm_offhire", "norm_vessel_age", "norm_time_since_last_dd" } },
        { "safety", new List<string> { "norm_rwc", "norm_mtc", "norm_ptd", "norm_fac", "norm_near_miss", "norm_lti" } },
        { "quality", new List<string> { "norm_high_risk", "norm_det_def", "norm_pre_psc"} }
    };

}
