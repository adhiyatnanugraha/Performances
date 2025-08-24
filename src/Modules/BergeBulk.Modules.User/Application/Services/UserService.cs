using BergeBulk.Modules.User.Application.Interfaces;
using BergeBulk.Modules.User.Domain.Interfaces;
using BergeBulk.Modules.Users.Application.Projection;
using BergeBulk.Shared.Base.DTOs;
using BergeBulk.Modules.User.Application.DTOs;
using Microsoft.Extensions.Logging;

namespace BergeBulk.Modules.User.Application.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;
        private readonly ILogger<UserService> _logger;

        public UserService(IUserRepository userKpiRepository, ILogger<UserService> logger)
        {
            _userRepository = userKpiRepository;
            _logger = logger;
        }

        public async Task<List<DropdownDto>> GetManagerDropdown(GlobalFilterDto managerName)
        {
            try
            {
                List<ManagerDropdownProjection> repository = await _userRepository.GetManagerDropdown(managerName);
                List<DropdownDto> result = repository.Select(r => new DropdownDto
                {
                    Value = r.ManagerId,
                    Label = r.ManagerName,
                }).ToList();

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to retrieve manager dropdown data.");
                throw new ApplicationException("Failed to retrieve manager dropdown data.", ex);
            }
        }

        public async Task<List<DropdownDto>> GetSuperintendentDropdown(GlobalFilterDto superintendentName)
        {
            try
            {
                List<SuperintendentDropdownProjection> repository = await _userRepository.GetSuperintendentDropdown(superintendentName);
                List<DropdownDto> result = repository.Select(r => new DropdownDto
                {
                    Value = r.SuperintendentId,
                    Label = r.SuperintendentName,
                }).ToList();

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to retrieve superintendent dropdown data.");
                throw new ApplicationException("Failed to retrieve superintendent dropdown data.", ex);
            }
        }

        public async Task<List<DropdownDto>> GetUserSeriesDropdown(SeriesDropdownDto series)
        {
            try
            {

                List<UserSeriesDropdownProjection> repository = await _userRepository.GetUserSeriesDropdown(series);
                List<DropdownDto> result = repository.Select(r => new DropdownDto
                {
                    Label = r.Series,
                    Value = r.Identifier
                }).ToList();

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to retrieve dropdown data");
                throw new ApplicationException("Failed to retrieve dropdown data.", ex);
            }
        }

    }
}
