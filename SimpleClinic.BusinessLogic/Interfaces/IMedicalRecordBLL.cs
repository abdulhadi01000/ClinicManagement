using SimpleClinic.DTO;

namespace SimpleClinic.BusinessLogic.Interfaces
{
    public interface IMedicalRecordBLL
    {
        Task<int?> AddAsync(MedicalRecordDTO medicalRecord);
        Task<bool> UpdateAsync(MedicalRecordDTO medicalRecord);
        Task<List<MedicalRecordDTO>> GetAllAsync(int pageSize = 10, int offset = 0);
        Task<MedicalRecordDTO?> GetByIDAsync(int medicalRecordID);
        Task<MedicalRecordDTO?> GetByAppointmentIDAsync(int appointmentID);
        Task<bool> IsExistByIDAsync(int medicalRecordID);
        Task<bool> IsExistByAppointmentIDAsync(int appointmentID);
    }
}