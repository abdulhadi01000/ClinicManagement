using ClinicManagement.DTO;

namespace ClinicManagement.DataAccess.Interfaces
{
    public interface IDoctorDAL
    {
        Task<int?> AddAsync(DoctorDTO doctor, CancellationToken cancellationToken = default);
        Task<bool> UpdateAsync(DoctorDTO doctor, CancellationToken cancellationToken = default);
        Task<bool> DeleteAsync(int doctorID, CancellationToken cancellationToken = default);
        Task<DoctorDTO?> GetByIDAsync(int doctorID, CancellationToken cancellationToken = default);
        Task<List<DoctorDTO>> GetAllAsync(bool? isActive, int pageSize = 10, int offset = 0, CancellationToken cancellationToken = default);
    }
}