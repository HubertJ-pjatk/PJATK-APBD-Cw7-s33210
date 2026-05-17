using APBD7.DTOs;

namespace APBD7.Service;

public interface IPCService
{
    Task<IEnumerable<PCResponse>> GetAllAsync(CancellationToken cancellationToken);
    Task<PCWithComponentsResponse> GetByIdWithComponentsAsync(int id, CancellationToken cancellationToken);
    Task<PCResponse> AddAsync(CreatePCRequest request, CancellationToken cancellationToken);
    Task UpdateAsync(int id, UpdatePCRequest request, CancellationToken cancellationToken);
    Task DeleteAsync(int id, CancellationToken cancellationToken);
}