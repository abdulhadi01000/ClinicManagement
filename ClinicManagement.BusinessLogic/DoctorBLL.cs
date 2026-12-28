using ClinicManagement.BusinessLogic.Interfaces;
using ClinicManagement.DataAccess.Interfaces;
using ClinicManagement.DTO;

namespace ClinicManagement.BusinessLogic
{
    public class DoctorBLL(IDoctorDAL doctorDAL, IPersonBLL personBLL) : IDoctorBLL
    {
        private readonly IDoctorDAL _doctorDAL = doctorDAL ?? throw new ArgumentNullException(nameof(doctorDAL));
        private readonly IPersonBLL _personBLL = personBLL ?? throw new ArgumentNullException(nameof(personBLL));


        public async Task<int?> AddAsync(DoctorDTO doctor, CancellationToken cancellationToken = default)
        {
            ValidateDoctor(doctor);

            using var scope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);
            if (doctor.PersonID > 0)
            {
                if (!await _personBLL.UpdateAsync(doctor, cancellationToken))
                    throw new KeyNotFoundException($"Person with ID {doctor.PersonID} was not found.");
            }
            else
            {
                int? newPersonID = await _personBLL.AddAsync(doctor, cancellationToken);
                if (newPersonID == null || newPersonID <= 0)
                    throw new InvalidOperationException("Failed to save person details for the doctor.");

                doctor.PersonID = newPersonID.Value;
            }

            int? newDoctorID = await _doctorDAL.AddAsync(doctor, cancellationToken);
            if (newDoctorID == null || newDoctorID <= 0)
                throw new InvalidOperationException("Failed to save doctor details.");

            scope.Complete();
            return newDoctorID;
        }

        public async Task<bool> UpdateAsync(DoctorDTO doctor, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(doctor);
            if (doctor.DoctorID <= 0 || doctor.PersonID <= 0)
                throw new ArgumentException("Invalid Doctor ID or Person ID for update.");

            ValidateDoctor(doctor);

            using TransactionScope scope = new(TransactionScopeAsyncFlowOption.Enabled);

            bool isPersonUpdated = await _personBLL.UpdateAsync(doctor, cancellationToken);
            if (!isPersonUpdated)
                return false;

            bool isDoctorUpdated = await _doctorDAL.UpdateAsync(doctor, cancellationToken);
            if (!isDoctorUpdated)
                return false;

            scope.Complete();
            return true;
        }

        public async Task<bool> DeleteAsync(int doctorID, CancellationToken cancellationToken = default)
        {
            if (doctorID <= 0) return false;

            return await _doctorDAL.DeleteAsync(doctorID, cancellationToken);
        }

        public async Task<DoctorDTO?> GetByIDAsync(int doctorID, CancellationToken cancellationToken = default)
        {
            if (doctorID <= 0) return null;

            return await _doctorDAL.GetByIDAsync(doctorID, cancellationToken);
        }

        public async Task<List<DoctorDTO>> GetAllAsync(bool? isActive = null, int pageSize = 10, int offset = 0, CancellationToken cancellationToken = default)
        {
            if (pageSize <= 0) pageSize = 10;
            if (offset < 0) offset = 0;

            return await _doctorDAL.GetAllAsync(isActive, pageSize, offset, cancellationToken);
        }

        private static void ValidateDoctor(DoctorDTO doctor)
        {
            ArgumentNullException.ThrowIfNull(doctor);

            if (doctor.SpecializationID <= 0)
                throw new ArgumentException("Specialization is required.");
        }
    }
}