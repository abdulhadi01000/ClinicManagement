using ClinicManagement.BusinessLogic.Interfaces;
using ClinicManagement.DataAccess.Interfaces;
using ClinicManagement.DTO;

namespace ClinicManagement.BusinessLogic
{
    public class MedicationBLL(IMedicationDAL medicationDAL) : IMedicationBLL
    {
        private readonly IMedicationDAL _medicationDAL = medicationDAL ?? throw new ArgumentNullException(nameof(medicationDAL));
        public async Task<MedicationDTO?> GetByIDAsync(int medicationID, CancellationToken cancellationToken = default)
        {
            if (medicationID <= 0) return null;

            return await _medicationDAL.GetByIDAsync(medicationID, cancellationToken);
        }

        public async Task<List<MedicationDTO>> GetAllAsync(int pageSize = 10, int offset = 0, CancellationToken cancellationToken = default)
        {
            if (pageSize <= 0) pageSize = 10;
            if (offset < 0) offset = 0;

            return await _medicationDAL.GetAllAsync(pageSize, offset, cancellationToken);
        }

        public async Task<List<MedicationDTO>> SearchAsync(MedicationDTO? medication, int pageSize = 10, int offset = 0, CancellationToken cancellationToken = default)
        {
            if (pageSize <= 0) pageSize = 10;
            if (offset < 0) offset = 0;

            return await _medicationDAL.SearchAsync(medication, pageSize, offset, cancellationToken);
        }
    }
}