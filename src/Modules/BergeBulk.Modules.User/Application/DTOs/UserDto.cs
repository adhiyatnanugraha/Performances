using System.ComponentModel;
using Microsoft.AspNetCore.Mvc;

namespace BergeBulk.Modules.User.Application.DTOs
{
    public class SeriesDropdownDto
    {
        [FromQuery(Name = "type")]
        public UserSeriesType Type { get; set; }

        [FromQuery]
        public List<string>? VesselFleetGroup { get; set; }

        [FromQuery]
        public List<string>? VesselId { get; set; }

        [FromQuery]
        public List<string>? VesselManager { get; set; }

        [FromQuery]
        public List<string>? VesselSuperintendent { get; set; }

        [FromQuery]
        public List<string>? VesselShipyard { get; set; }

        public SeriesDropdownDto ToDto()
        {
            return new SeriesDropdownDto
            {
                Type = this.Type,
                VesselFleetGroup = this.VesselFleetGroup,
                VesselId = this.VesselId,
                VesselManager = this.VesselManager,
                VesselSuperintendent = this.VesselSuperintendent,
                VesselShipyard = this.VesselShipyard
            };
        }

    }

    public class GlobalFilterDto
    {
        public string? SearchString { get; set; }
        [FromQuery]
        public List<string>? VesselFleetGroup { get; set; }

        [FromQuery]
        public List<string>? VesselId { get; set; }

        [FromQuery]
        public List<string>? VesselType { get; set; }

        [FromQuery]
        public List<string>? VesselManager { get; set; }

        [FromQuery]
        public List<string>? VesselSuperintendent { get; set; }

        [FromQuery]
        public List<string>? VesselShipyard { get; set; }
    }

    public enum UserSeriesType
    {
        Manager,
        Superintendent

    }

}
