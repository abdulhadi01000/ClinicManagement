using SimpleClinic.DTO;

namespace SimpleClinic.BusinessLogic.Interfaces
{
    public interface IMedicalRecordBLL
    {
        Task<int?> AddAsync(MedicalRecordDTO medicalRecord);
        Task<bool> UpdateAsync(MedicalRecordDTO medicalRecord);
        Task<MedicalRecordDTO?> GetByIDAsync(int medicalRecordID);
        Task<List<MedicalRecordDTO>> GetAllAsync(int pageSize, int offset);
    }
}