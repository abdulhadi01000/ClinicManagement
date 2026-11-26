using SimpleClinic.BusinessLogic.Helpers;
using SimpleClinic.BusinessLogic.Interfaces;
using SimpleClinic.DataAccess;
using SimpleClinic.DTO;

namespace SimpleClinic.BusinessLogic
{
    public class PrescriptionBLL(IMedicalRecordBLL medicalRecordBLL, IMedicationBLL medicationBLL) : IPrescriptionBLL
    {
        private readonly IMedicalRecordBLL _medicalRecordBLL = medicalRecordBLL ?? throw new ArgumentNullException(nameof(medicalRecordBLL));
        private readonly IMedicationBLL _medicationBLL = medicationBLL ?? throw new ArgumentNullException(nameof(medicationBLL));

        public async Task<int?> AddAsync(PrescriptionDTO prescription)
        {
            if (prescription == null)
                throw new ArgumentNullException(nameof(prescription), "Prescription data cannot be null.");

            if (prescription.StartDate == default)
                prescription.StartDate = DateTime.Today;

            await ValidatePrescriptionAsync(prescription, isNew: true);

            return await PrescriptionDAL.AddPrescriptionAsync(prescription);
        }

        public async Task<bool> UpdateAsync(PrescriptionDTO prescription)
        {
            if (prescription == null || prescription.PrescriptionID <= 0)
                throw new ArgumentException("Invalid prescription data or ID for update.", nameof(prescription));

            PrescriptionDTO existing = await PrescriptionDAL.GetPrescriptionDataByIDAsync(prescription.PrescriptionID)
                ?? throw new KeyNotFoundException($"Prescription with ID {prescription.PrescriptionID} was not found.");

            if (existing.MedicalRecordID != prescription.MedicalRecordID)
                throw new InvalidOperationException("Cannot change the medical record associated with an existing prescription.");

            await ValidatePrescriptionAsync(prescription, isNew: false);

            return await PrescriptionDAL.UpdatePrescriptionAsync(prescription);
        }

        public async Task<PrescriptionDTO?> GetByIDAsync(int prescriptionID)
        {
            if (prescriptionID <= 0)
                return null;

            return await PrescriptionDAL.GetPrescriptionDataByIDAsync(prescriptionID);
        }

        public async Task<List<PrescriptionDTO>> GetAllAsync(int pageSize = 10, int offset = 0)
        {
            if (pageSize <= 0) pageSize = 10;
            if (offset < 0) offset = 0;

            return await PrescriptionDAL.GetAllPrescriptionDataAsync(pageSize, offset);
        }

        public async Task<bool> ExistsAsync(int medicalRecordID, int medicationID, int? excludePrescriptionID = null)
        {
            if (medicalRecordID <= 0)
                throw new ArgumentException("Invalid medical record ID.", nameof(medicalRecordID));

            if (medicationID <= 0)
                throw new ArgumentException("Invalid medication ID.", nameof(medicationID));

            if (excludePrescriptionID is <= 0)
                throw new ArgumentException("Exclude prescription ID must be greater than zero.", nameof(excludePrescriptionID));

            return await PrescriptionDAL.ExistsAsync(medicalRecordID, medicationID, excludePrescriptionID);
        }

        private async Task ValidatePrescriptionAsync(PrescriptionDTO prescription, bool isNew)
        {
            if (prescription.MedicalRecordID <= 0)
                throw new ArgumentException("Medical record ID is required.");

            if (prescription.MedicationID <= 0)
                throw new ArgumentException("Medication ID is required.");

            if (prescription.StartDate == default)
                throw new ArgumentException("Start date is required.");

            if (prescription.EndDate == default)
                throw new ArgumentException("End date is required.");

            prescription.StartDate = prescription.StartDate.Date;
            prescription.EndDate = prescription.EndDate.Date;

            if (prescription.EndDate < prescription.StartDate)
                throw new ArgumentException("End date cannot be earlier than start date.");

            if (string.IsNullOrWhiteSpace(prescription.Dosage))
                throw new ArgumentException("Dosage is required.");

            string normalizedDosage = prescription.Dosage.NormalizeSpaces()!;
            if (normalizedDosage.Length > 50)
                throw new ArgumentException("Dosage cannot exceed 50 characters.");
            prescription.Dosage = normalizedDosage;

            if (string.IsNullOrWhiteSpace(prescription.Frequency))
                throw new ArgumentException("Frequency is required.");

            string normalizedFrequency = prescription.Frequency.NormalizeSpaces()!;
            if (normalizedFrequency.Length > 50)
                throw new ArgumentException("Frequency cannot exceed 50 characters.");
            prescription.Frequency = normalizedFrequency;

            prescription.SpecialInstructions = string.IsNullOrWhiteSpace(prescription.SpecialInstructions) ? null
                : prescription.SpecialInstructions.NormalizeSpaces();

            if (prescription.SpecialInstructions?.Length > 500)
                throw new ArgumentException("Special instructions cannot exceed 500 characters.");

            MedicalRecordDTO medicalRecord = await _medicalRecordBLL.GetByIDAsync(prescription.MedicalRecordID)
                ?? throw new KeyNotFoundException($"Medical record with ID {prescription.MedicalRecordID} was not found.");

            if (isNew && medicalRecord.Appointment?.Status is AppointmentDTO.enStatus.NoShow or AppointmentDTO.enStatus.Canceled)
                throw new InvalidOperationException($"Cannot add a prescription for an appointment with status '{medicalRecord.Appointment.Status}'.");

            if (await _medicationBLL.GetByIDAsync(prescription.MedicationID) == null)
                throw new KeyNotFoundException($"Medication with ID {prescription.MedicationID} was not found.");

            int? excludeID = isNew ? null : prescription.PrescriptionID;
            if (await PrescriptionDAL.ExistsAsync(prescription.MedicalRecordID, prescription.MedicationID, excludeID))
                throw new InvalidOperationException("This medication is already prescribed in this medical record.");
        }
    }
}