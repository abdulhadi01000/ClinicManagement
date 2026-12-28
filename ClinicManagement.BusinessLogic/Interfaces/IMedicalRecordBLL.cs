using ClinicManagement.DTO;

namespace ClinicManagement.BusinessLogic.Interfaces
{
    public interface IMedicalRecordBLL
    {
        Task<MedicalRecordDTO?> GetByIDAsync(int medicalRecordID, CancellationToken cancellationToken = default);
        Task<MedicalRecordDTO?> GetByAppointmentIDAsync(int appointmentID, CancellationToken cancellationToken = default);
        Task<List<MedicalRecordDTO>> GetAllAsync(int pageSize = 10, int offset = 0, CancellationToken cancellationToken = default);
        Task<int?> AddAsync(MedicalRecordDTO medicalRecord, CancellationToken cancellationToken = default);
        Task<bool> UpdateAsync(MedicalRecordDTO medicalRecord, CancellationToken cancellationToken = default);
        Task<bool> IsExistByIDAsync(int medicalRecordID, CancellationToken cancellationToken = default);
        Task<bool> IsExistByAppointmentIDAsync(int appointmentID, CancellationToken cancellationToken = default);
    }
}