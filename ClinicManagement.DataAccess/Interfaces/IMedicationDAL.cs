using ClinicManagement.DTO;

namespace ClinicManagement.DataAccess.Interfaces
{
    public interface IMedicationDAL
    {
        Task<MedicationDTO?> GetByIDAsync(int medicationID, CancellationToken cancellationToken = default);
        Task<List<MedicationDTO>> SearchAsync(MedicationDTO? filter, int pageSize = 10, int offset = 0, CancellationToken cancellationToken = default);
        Task<List<MedicationDTO>> GetAllAsync(int pageSize = 10, int offset = 0, CancellationToken cancellationToken = default);
    }
}