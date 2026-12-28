using ClinicManagement.DTO;

namespace ClinicManagement.DataAccess.Interfaces
{
    public interface IPatientDAL
    {
        Task<PatientDTO?> GetByIDAsync(int patientID, CancellationToken cancellationToken = default);
        Task<List<PatientDTO>> GetAllAsync(bool? isActive, int pageSize = 10, int offset = 0, CancellationToken cancellationToken = default);
        Task<int?> AddAsync(PatientDTO patient, CancellationToken cancellationToken = default);
        Task<bool> UpdateAsync(PatientDTO patient, CancellationToken cancellationToken = default);
        Task<bool> DeleteAsync(int patientID, CancellationToken cancellationToken = default);
    }
}