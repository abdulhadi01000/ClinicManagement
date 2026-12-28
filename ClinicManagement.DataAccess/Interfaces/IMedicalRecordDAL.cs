using ClinicManagement.DTO;

namespace ClinicManagement.DataAccess.Interfaces
{
    public interface IMedicalRecordDAL
    {
        Task<MedicalRecordDTO?> GetByIDAsync(int medicalRecordID, CancellationToken cancellationToken = default);
        Task<MedicalRecordDTO?> GetByAppointmentIDAsync(int appointmentID, CancellationToken cancellationToken = default);
        Task<List<MedicalRecordDTO>> GetAllAsync(int pageSize = 10, int offset = 0, CancellationToken cancellationToken = default);
        Task<int?> AddAsync(MedicalRecordDTO record, CancellationToken cancellationToken = default);
        Task<bool> UpdateAsync(MedicalRecordDTO record, CancellationToken cancellationToken = default);
        Task<bool> ExistsByIDAsync(int medicalRecordID, CancellationToken cancellationToken = default);
        Task<bool> ExistsByAppointmentIDAsync(int appointmentID, CancellationToken cancellationToken = default);
    }
}