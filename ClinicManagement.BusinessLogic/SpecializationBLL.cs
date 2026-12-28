using ClinicManagement.BusinessLogic.Interfaces;
using ClinicManagement.DataAccess.Interfaces;
using ClinicManagement.DTO;

namespace ClinicManagement.BusinessLogic
{
    public class SpecializationBLL(ISpecializationDAL specializationDAL) : ISpecializationBLL
    {
        private readonly ISpecializationDAL _specializationDAL = specializationDAL ?? throw new ArgumentNullException(nameof(specializationDAL));

        public async Task<SpecializationDTO?> GetByIDAsync(int specializationID, CancellationToken cancellationToken = default)
        {
            if (specializationID <= 0) return null;

            return await _specializationDAL.GetByIDAsync(specializationID, cancellationToken);
        }

        public async Task<List<SpecializationDTO>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            return await _specializationDAL.GetAllAsync(cancellationToken);
        }
    }
}