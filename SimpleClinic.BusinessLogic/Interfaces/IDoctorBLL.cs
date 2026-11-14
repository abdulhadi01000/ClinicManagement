using SimpleClinic.DTO;

namespace SimpleClinic.BusinessLogic.Interfaces
{
    public interface IDoctorBLL
    {
        Task<int?> AddAsync(DoctorDTO doctor);
        Task<bool> UpdateAsync(DoctorDTO doctor);
        Task<bool> DeleteAsync(int doctorID);
        Task<DoctorDTO?> GetByIDAsync(int doctorID);
        Task<List<DoctorDTO>> GetAllAsync(bool? isActive, int pageSize, int offset);
    }
}