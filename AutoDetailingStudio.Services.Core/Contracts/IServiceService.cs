using AutoDetailingStudio.Services.Data.Service.Request;
using AutoDetailingStudio.Services.Data.Service.Response;

namespace AutoDetailingStudio.Services.Core.Contracts;

public interface IServiceService
{
    Task<IEnumerable<ServiceGetAllDto>> GetAllAsync();

    Task<ServiceDetailsDto?> GetByIdAsync(Guid id);

    Task CreateAsync(ServiceCreateDto model);
    Task<bool> EditAsync(ServiceEditDto model);
    Task<bool> DeleteAsync(Guid id);
}