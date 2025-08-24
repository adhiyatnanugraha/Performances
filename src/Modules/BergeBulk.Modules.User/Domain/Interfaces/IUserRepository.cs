using BergeBulk.Modules.Users.Application.Projection;
using BergeBulk.Modules.User.Application.DTOs;

namespace BergeBulk.Modules.User.Domain.Interfaces
{
    public interface IUserRepository
    {
        Task<List<ManagerDropdownProjection>> GetManagerDropdown(GlobalFilterDto managerName);
        Task<List<SuperintendentDropdownProjection>> GetSuperintendentDropdown(GlobalFilterDto superintendentName);
        Task<List<UserSeriesDropdownProjection>> GetUserSeriesDropdown(SeriesDropdownDto series);
    }
}
