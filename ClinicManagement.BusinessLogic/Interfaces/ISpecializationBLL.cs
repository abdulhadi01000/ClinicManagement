using ClinicManagement.DTO;

namespace ClinicManagement.BusinessLogic.Interfaces
{
    public interface ISpecializationBLL
    {
        Task<SpecializationDTO?> GetByIDAsync(int specializationID, CancellationToken cancellationToken = default);
        Task<List<SpecializationDTO>> GetAllAsync(CancellationToken cancellationToken = default);
    }
}