using ClinicManagement.BusinessLogic.Interfaces;
using ClinicManagement.DataAccess.Interfaces;
using ClinicManagement.DTO;

namespace ClinicManagement.BusinessLogic
{
    public class PatientBLL(IPatientDAL patientDAL, IPersonBLL personBLL) : IPatientBLL
    {
        private readonly IPatientDAL _patientDAL = patientDAL ?? throw new ArgumentNullException(nameof(patientDAL));
        private readonly IPersonBLL _personBLL = personBLL ?? throw new ArgumentNullException(nameof(personBLL));

        public async Task<int?> AddAsync(PatientDTO patient, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(patient);

            using var scope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            if (patient.PersonID > 0)
            {
                if (!await _personBLL.UpdateAsync(patient, cancellationToken))
                    throw new KeyNotFoundException($"Person with ID {patient.PersonID} was not found.");
            }
            else
            {
                int? newPersonID = await _personBLL.AddAsync(patient, cancellationToken);
                if (newPersonID == null || newPersonID <= 0)
                    throw new InvalidOperationException("Failed to save person details for the patient.");

                patient.PersonID = newPersonID.Value;
            }

            int? newPatientID = await _patientDAL.AddAsync(patient, cancellationToken);
            if (newPatientID == null || newPatientID <= 0)
                throw new InvalidOperationException("Failed to save patient details.");

            scope.Complete();
            return newPatientID;
        }

        public async Task<bool> UpdateAsync(PatientDTO patient, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(patient);
            if (patient.PersonID <= 0 || patient.PatientID <= 0)
                throw new ArgumentException("Invalid Patient ID or Person ID for update.");

            using var scope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            bool isPersonUpdated = await _personBLL.UpdateAsync(patient, cancellationToken);
            if (!isPersonUpdated)
                return false;

            bool isPatientUpdated = await _patientDAL.UpdateAsync(patient, cancellationToken);
            if (!isPatientUpdated)
                return false;

            scope.Complete();
            return true;
        }

        public async Task<bool> DeleteAsync(int patientID, CancellationToken cancellationToken = default)
        {
            if (patientID <= 0) return false;

            return await _patientDAL.DeleteAsync(patientID, cancellationToken);
        }

        public async Task<PatientDTO?> GetByIDAsync(int patientID, CancellationToken cancellationToken = default)
        {
            if (patientID <= 0) return null;

            return await _patientDAL.GetByIDAsync(patientID, cancellationToken);
        }

        public async Task<List<PatientDTO>> GetAllAsync(bool? isActive = null, int pageSize = 10, int offset = 0, CancellationToken cancellationToken = default)
        {
            if (pageSize <= 0) pageSize = 10;
            if (offset < 0) offset = 0;

            return await _patientDAL.GetAllAsync(isActive, pageSize, offset, cancellationToken);
        }
    }
}
