using SimpleClinic.DTO;

namespace SimpleClinic.BusinessLogic.Interfaces
{
    public interface IPrescriptionBLL
    {
        Task<int?> AddAsync(PrescriptionDTO prescription);
        Task<bool> UpdateAsync(PrescriptionDTO prescription);
        Task<PrescriptionDTO?> GetByIDAsync(int prescriptionID);
        Task<List<PrescriptionDTO>> GetAllAsync(int pageSize = 10, int offset = 0);
        Task<bool> ExistsAsync(int medicalRecordID, int medicationID, int? excludePrescriptionID = null);

    }
}