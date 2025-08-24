namespace BergeBulk.Modules.Vessel.Infrastructur.Queries.Parameters
{
    public class VesselQueryParameter
    {
        public class VesselSingleDataQueryParameter
        {
            public string ColumnName { get; set; }
            public string TableName { get; set; }
            public string YearQuery { get; set; }
            public string AliasTableName { get; set; }
            public string VesselNames { get; set; } 
            public string VesselTypeQuery { get; set; }
            public string VesselManagerQuery { get; set; }
            public string VesselSuperintendentQuery { get; set; }
            public string VesselShipyardQuery { get; set; }
            public string VesselFleetGroupQuery { get; set; }
            public string VesselIdQuery { get; set; }
        }
    }
}
