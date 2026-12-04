using SimpleClinic.BusinessLogic.Interfaces;
using SimpleClinic.DataAccess.Interfaces;
using SimpleClinic.DTO;

namespace SimpleClinic.BusinessLogic
{
    public class SpecializationBLL(ISpecializationDAL specializationDAL) : ISpecializationBLL
    {
        private readonly ISpecializationDAL _specializationDAL = specializationDAL ?? throw new ArgumentNullException(nameof(specializationDAL));

        public async Task<SpecializationDTO?> GetByIDAsync(int specializationID, CancellationToken cancellationToken = default)
        {
            if (specializationID <= 0) return null;

            return await _specializationDAL.GetByIDAsync(specializationID, cancellationToken);
        }

        public async Task<List<SpecializationDTO>> GetAllAsync(int pageSize = 10, int offset = 0, CancellationToken cancellationToken = default)
        {
            if (pageSize <= 0) pageSize = 10;
            if (offset < 0) offset = 0;

            return await _specializationDAL.GetAllAsync(pageSize, offset, cancellationToken);
        }
    }
}