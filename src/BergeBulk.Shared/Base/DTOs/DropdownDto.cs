using Microsoft.AspNetCore.Mvc;

namespace BergeBulk.Shared.Base.DTOs
{
    public class DropdownDto
    {
        public string Value { get; set; }
        public string Label { get; set; }
    }

    public enum SeriesDropdown
    {
        VesselName,
        VesselType,
        FleetGroup,
        Shipyard,
        Manager,
        Superintendent
    }
}
