using SimpleClinic.BusinessLogic.Interfaces;
using SimpleClinic.DataAccess;
using SimpleClinic.DTO;

namespace SimpleClinic.BusinessLogic
{
    public class MedicationBLL : IMedicationBLL
    {
        public async Task<MedicationDTO?> GetByIDAsync(int medicationID)
        {
            if (medicationID <= 0) return null;

            return await MedicationDAL.GetMedicationDataByIDAsync(medicationID);
        }

        public async Task<List<MedicationDTO>> GetAllAsync(int pageSize = 10, int offset = 0)
        {
            if (pageSize <= 0) pageSize = 10;
            if (offset < 0) offset = 0;

            return await MedicationDAL.GetAllMedicationDataAsync(pageSize, offset);
        }

        public async Task<List<MedicationDTO>> SearchAsync(MedicationDTO? medication, int pageSize = 10, int offset = 0)
        {
            if (pageSize <= 0) pageSize = 10;
            if (offset < 0) offset = 0;

            return await MedicationDAL.SearchMedicationDataAsync(medication, pageSize, offset);
        }
    }
}