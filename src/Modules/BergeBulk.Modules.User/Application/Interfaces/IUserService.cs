


using BergeBulk.Shared.Base.DTOs;
using BergeBulk.Modules.User.Application.DTOs;


namespace BergeBulk.Modules.User.Application.Interfaces
{
    public interface IUserService
    {
        Task<List<DropdownDto>> GetManagerDropdown(GlobalFilterDto managerName);
        Task<List<DropdownDto>> GetSuperintendentDropdown(GlobalFilterDto superintendentName);
        Task<List<DropdownDto>> GetUserSeriesDropdown(SeriesDropdownDto seriesType);
    }
}
