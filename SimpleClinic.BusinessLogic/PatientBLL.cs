using SimpleClinic.BusinessLogic.Interfaces;
using SimpleClinic.DataAccess;
using SimpleClinic.DTO;
using System.Transactions;

namespace SimpleClinic.BusinessLogic
{
    public class PatientBLL : IPatientBLL
    {
        private readonly IPersonBLL _personBLL;

        public PatientBLL(IPersonBLL personBLL)
        {
            _personBLL = personBLL ?? throw new ArgumentNullException(nameof(personBLL));
        }

        public async Task<int?> AddAsync(PatientDTO patient)
        {
            if (patient == null) throw new ArgumentNullException(nameof(patient));

            using (var scope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
            {
                if (patient.PersonID > 0)
                {
                    if (!await _personBLL.UpdateAsync(patient))
                        throw new KeyNotFoundException($"Person with ID {patient.PersonID} was not found.");
                }
                else
                {
                    int? newPersonID = await _personBLL.AddAsync(patient);
                    if (newPersonID == null || newPersonID <= 0)
                        throw new InvalidOperationException("Failed to save person details for the patient.");

                    patient.PersonID = newPersonID.Value;
                }

                int? newPatientID = await PatientDAL.AddPatientAsync(patient);
                if (newPatientID == null || newPatientID <= 0)
                    throw new InvalidOperationException("Failed to save patient details.");

                scope.Complete();
                return newPatientID;
            }
        }

        public async Task<bool> UpdateAsync(PatientDTO patient)
        {
            if (patient == null || patient.PersonID <= 0 || patient.PatientID <= 0)
                throw new ArgumentException("Invalid Patient ID or Person ID for update.");

            using (var scope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
            {
                bool isPersonUpdated = await _personBLL.UpdateAsync(patient);
                if (!isPersonUpdated)
                    return false;

                bool isPatientUpdated = await PatientDAL.UpdatePatientAsync(patient);
                if (!isPatientUpdated)
                    return false;

                scope.Complete();
                return true;
            }
        }
        
        public async Task<bool> DeleteAsync(int patientID)
        {
            if (patientID <= 0) return false;

            return await PatientDAL.DeletePatientAsync(patientID);
        }
        
        public async Task<PatientDTO?> GetByIDAsync(int patientID)
        {
            if (patientID <= 0) return null;

            return await PatientDAL.GetPatientDataByIDAsync(patientID);
        }

        public async Task<List<PatientDTO>> GetAllAsync(bool? isActive, int pageSize = 10, int offset = 0)
        {
            if (pageSize <= 0) pageSize = 10;
            if (offset < 0) offset = 0;

            return await PatientDAL.GetAllPatientDataAsync(isActive,pageSize,offset);
        }
    }
}
