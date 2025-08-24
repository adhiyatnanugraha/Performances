
namespace BergeBulk.Modules.Users.Application.Projection
{
    public class ManagerDropdownProjection
    {
        public string ManagerId { get; set; }
        public string ManagerName { get; set; }
    }

    public class SuperintendentDropdownProjection
    {
        public string SuperintendentId { get; set; }
        public string SuperintendentName { get; set; }
    }

    public class UserSeriesDropdownProjection
    {
        public string Identifier { get; set; }
        public string Series { get; set; }
    }
}
