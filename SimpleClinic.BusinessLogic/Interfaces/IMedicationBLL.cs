using SimpleClinic.DTO;

namespace SimpleClinic.BusinessLogic.Interfaces
{
    public interface IMedicationBLL
    {
        Task<MedicationDTO?> GetByIDAsync(int medicationID);
        Task<List<MedicationDTO>> GetAllAsync(
            int pageSize,
            int offset
            );

        Task<List<MedicationDTO>> SearchAsync(
            MedicationDTO? medication,
            int pageSize,
            int offset
            );
    }
}