using ClinicManagement.DTO;

namespace ClinicManagement.BusinessLogic.Interfaces
{
    public interface IPrescriptionBLL
    {
        Task<int?> AddAsync(PrescriptionDTO prescription, CancellationToken cancellationToken = default);
        Task<bool> UpdateAsync(PrescriptionDTO prescription, CancellationToken cancellationToken = default);
        Task<PrescriptionDTO?> GetByIDAsync(int prescriptionID, CancellationToken cancellationToken = default);
        Task<List<PrescriptionDTO>> GetAllAsync(int pageSize = 10, int offset = 0, CancellationToken cancellationToken = default);
        Task<bool> ExistsAsync(int medicalRecordID, int medicationID, int? excludePrescriptionID = null, CancellationToken cancellationToken = default);
    }
}