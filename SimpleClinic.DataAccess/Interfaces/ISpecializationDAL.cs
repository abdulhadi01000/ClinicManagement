using SimpleClinic.DTO;

namespace SimpleClinic.DataAccess.Interfaces
{
    public interface ISpecializationDAL
    {
        Task<SpecializationDTO?> GetByIDAsync(int specializationID, CancellationToken cancellationToken = default);
        Task<List<SpecializationDTO>> GetAllAsync(CancellationToken cancellationToken = default);
    }
}