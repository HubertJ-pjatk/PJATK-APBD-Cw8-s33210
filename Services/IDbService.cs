using APBD8.DTOs;

namespace APBD8.Services;

public interface IDbService
{
    Task<IEnumerable<PatientResponse>> GetPatientsAsync(string? search, CancellationToken cancellationToken);
    Task AssignBedAsync(string pesel, CreateBedAssignmentRequest request, CancellationToken cancellationToken);
}