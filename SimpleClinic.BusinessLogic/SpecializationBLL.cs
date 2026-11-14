using SimpleClinic.BusinessLogic.Interfaces;
using SimpleClinic.DataAccess;
using SimpleClinic.DTO;

namespace SimpleClinic.BusinessLogic
{
    public class SpecializationBLL : ISpecializationBLL
    {
        public async Task<SpecializationDTO?> GetByIDAsync(int specializationID)
        {
            if (specializationID <= 0) return null;

            return await SpecializationDAL.GetSpecializationDataByIDAsync(specializationID);
        }

        public async Task<List<SpecializationDTO>> GetAllAsync(int pageSize = 10, int offset = 0)
        {
            if (pageSize <= 0) pageSize = 10;
            if (offset < 0) offset = 0;

            return await SpecializationDAL.GetAllSpecializationDataAsync(pageSize,offset);
        }
    }
}