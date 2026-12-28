using ClinicManagement.DTO;

namespace ClinicManagement.DataAccess.Interfaces
{
    public interface ISpecializationDAL
    {
        Task<SpecializationDTO?> GetByIDAsync(int specializationID, CancellationToken cancellationToken = default);
        Task<List<SpecializationDTO>> GetAllAsync(CancellationToken cancellationToken = default);
    }
}