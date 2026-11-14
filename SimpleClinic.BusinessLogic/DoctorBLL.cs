using SimpleClinic.DTO;
using SimpleClinic.DataAccess;
using SimpleClinic.BusinessLogic.Helpers;
using SimpleClinic.BusinessLogic.Interfaces;
using System.Transactions;

namespace SimpleClinic.BusinessLogic
{
    public class DoctorBLL : IDoctorBLL
    {
        private readonly IPersonBLL _personBLL;

        public DoctorBLL(IPersonBLL personBLL)
        {
            _personBLL = personBLL ?? throw new ArgumentNullException(nameof(personBLL));
        }

        public async Task<int?> AddAsync(DoctorDTO doctor)
        {
            ValidateDoctor(doctor);

            using (var scope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
            {
                if (doctor.PersonID > 0)
                {
                    if (!await _personBLL.UpdateAsync(doctor))
                        throw new KeyNotFoundException($"Person with ID {doctor.PersonID} was not found.");
                }
                else
                {
                    int? newPersonID = await _personBLL.AddAsync(doctor);

                    if (newPersonID == null || newPersonID <= 0)
                        throw new InvalidOperationException("Failed to save person details for the doctor.");
                    
                    doctor.PersonID = newPersonID.Value;
                }
                int? newDoctorID = await DoctorDAL.AddDoctorAsync(doctor);
                if (newDoctorID == null || newDoctorID <= 0)
                    throw new InvalidOperationException("Failed to save doctor details.");

                scope.Complete();
                return newDoctorID;
            }

        }

        public async Task<bool> UpdateAsync(DoctorDTO doctor)
        {
            if (doctor == null || doctor.DoctorID <= 0 || doctor.PersonID <= 0)
                throw new ArgumentException("Invalid Doctor ID or Person ID for update.");

            ValidateDoctor(doctor);

            using (var scope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
            {
                bool isPersonUpdated = await _personBLL.UpdateAsync(doctor);
                if (!isPersonUpdated)
                    return false;

                bool isDoctorUpdated = await DoctorDAL.UpdateDoctorAsync(doctor);
                if (!isDoctorUpdated)
                    return false;

                scope.Complete();
                return true;
            }
        }

        public async Task<DoctorDTO?> GetByIDAsync(int doctorID)
        {
            if (doctorID <= 0) return null;

            return await DoctorDAL.GetDoctorDataByIDAsync(doctorID);
        }

        public async Task<List<DoctorDTO>> GetAllAsync(bool? isActive, int pageSize = 10, int offset = 0)
        {
            if (pageSize <= 0) pageSize = 10;
            if (offset < 0) offset = 0;

            return await DoctorDAL.GetAllDoctorDataAsync(isActive, pageSize, offset);
        }

        public async Task<bool> DeleteAsync(int doctorID)
        {
            if (doctorID <= 0) return false;

            return await DoctorDAL.DeleteDoctorAsync(doctorID);
        }

        private static void ValidateDoctor(DoctorDTO doctor)
        {
            if (doctor == null)
                throw new ArgumentNullException(nameof(doctor), "Doctor data cannot be null.");

            if (doctor.SpecializationID <= 0)
                throw new ArgumentException("Specialization is required.");
        }
    }
}