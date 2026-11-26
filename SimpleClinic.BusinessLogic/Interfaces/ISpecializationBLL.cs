using SimpleClinic.DTO;

namespace SimpleClinic.BusinessLogic.Interfaces
{
    public interface ISpecializationBLL
    {
        Task<SpecializationDTO?> GetByIDAsync(int specializationID, CancellationToken cancellationToken = default);
        Task<List<SpecializationDTO>> GetAllAsync(
            int pageSize = 10,
            int offset = 0,
            CancellationToken cancellationToken = default
            );
    }
}