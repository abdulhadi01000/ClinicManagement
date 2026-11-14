using SimpleClinic.DTO;

namespace SimpleClinic.BusinessLogic.Interfaces
{
    public interface ISpecializationBLL
    {
        Task<SpecializationDTO?> GetByIDAsync(int specializationID);
        Task<List<SpecializationDTO>> GetAllAsync(
            int pageSize,
            int offset
            );
    }
}