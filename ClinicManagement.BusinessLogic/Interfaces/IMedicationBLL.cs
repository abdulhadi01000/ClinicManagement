using ClinicManagement.DTO;

namespace ClinicManagement.BusinessLogic.Interfaces
{
    public interface IMedicationBLL
    {
        Task<MedicationDTO?> GetByIDAsync(int medicationID, CancellationToken cancellationToken = default);
        Task<List<MedicationDTO>> GetAllAsync(
            int pageSize = 10,
            int offset = 0,
            CancellationToken cancellationToken = default
            );

        Task<List<MedicationDTO>> SearchAsync(
            MedicationDTO? medication,
            int pageSize = 10,
            int offset = 0,
            CancellationToken cancellationToken = default
            );
    }
}