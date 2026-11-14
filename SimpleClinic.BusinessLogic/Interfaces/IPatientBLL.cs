using SimpleClinic.DTO;

namespace SimpleClinic.BusinessLogic.Interfaces
{
    public interface IPatientBLL
    {
        Task<int?> AddAsync(PatientDTO patient);
        Task<bool> UpdateAsync(PatientDTO patient);
        Task<bool> DeleteAsync(int patientID);
        Task<PatientDTO?> GetByIDAsync(int patientID);
        Task<List<PatientDTO>> GetAllAsync(bool? isActive, int pageSize, int offset);
    }
}