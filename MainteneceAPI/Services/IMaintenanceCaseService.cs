using MainteneceAPI.Models;

namespace MainteneceAPI.Services;

public interface IMaintenanceCaseService
{
    Task<IReadOnlyList<MaintenanceCaseResponse>> GetAllAsync(
        string sort,
        string order,
        CancellationToken cancellationToken);

    Task<MaintenanceCaseResponse?> GetByIdAsync(int id, CancellationToken cancellationToken);

    Task<MaintenanceCaseResponse> CreateAsync(
        CreateMaintenanceCaseRequest request,
        CancellationToken cancellationToken);

    Task<MaintenanceCaseResponse?> UpdateAsync(
        int id,
        UpdateMaintenanceCaseRequest request,
        CancellationToken cancellationToken);

    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken);
}
