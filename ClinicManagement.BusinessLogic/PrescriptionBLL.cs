using ClinicManagement.BusinessLogic.Helpers;
using ClinicManagement.BusinessLogic.Interfaces;
using ClinicManagement.DataAccess.Interfaces;
using ClinicManagement.DTO;

namespace ClinicManagement.BusinessLogic
{
    public class PrescriptionBLL(
        IPrescriptionDAL prescriptionDAL,
        IMedicalRecordBLL medicalRecordBLL,
        IMedicationBLL medicationBLL) : IPrescriptionBLL
    {
        private readonly IPrescriptionDAL _prescriptionDAL = prescriptionDAL ?? throw new ArgumentNullException(nameof(prescriptionDAL));
        private readonly IMedicalRecordBLL _medicalRecordBLL = medicalRecordBLL ?? throw new ArgumentNullException(nameof(medicalRecordBLL));
        private readonly IMedicationBLL _medicationBLL = medicationBLL ?? throw new ArgumentNullException(nameof(medicationBLL));

        public async Task<int?> AddAsync(PrescriptionDTO prescription, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(prescription);

            if (prescription.StartDate == default)
                prescription.StartDate = DateTime.Today;

            await ValidatePrescriptionAsync(prescription, isNew: true, cancellationToken);

            return await _prescriptionDAL.AddAsync(prescription, cancellationToken);
        }

        public async Task<bool> UpdateAsync(PrescriptionDTO prescription, CancellationToken cancellationToken = default)
        {
            if (prescription == null || prescription.PrescriptionID <= 0)
                throw new ArgumentException("Invalid prescription data or ID for update.", nameof(prescription));

            PrescriptionDTO existing = await _prescriptionDAL.GetByIDAsync(prescription.PrescriptionID, cancellationToken)
                ?? throw new KeyNotFoundException($"Prescription with ID {prescription.PrescriptionID} was not found.");

            if (existing.MedicalRecordID != prescription.MedicalRecordID)
                throw new InvalidOperationException("Cannot change the medical record associated with an existing prescription.");

            await ValidatePrescriptionAsync(prescription, isNew: false, cancellationToken);

            return await _prescriptionDAL.UpdateAsync(prescription, cancellationToken);
        }

        public async Task<PrescriptionDTO?> GetByIDAsync(int prescriptionID, CancellationToken cancellationToken = default)
        {
            if (prescriptionID <= 0)
                return null;

            return await _prescriptionDAL.GetByIDAsync(prescriptionID, cancellationToken);
        }

        public async Task<List<PrescriptionDTO>> GetAllAsync(int pageSize = 10, int offset = 0, CancellationToken cancellationToken = default)
        {
            if (pageSize <= 0) pageSize = 10;
            if (offset < 0) offset = 0;

            return await _prescriptionDAL.GetAllAsync(pageSize, offset, cancellationToken);
        }

        public async Task<bool> ExistsAsync(int medicalRecordID, int medicationID, int? excludePrescriptionID = null, CancellationToken cancellationToken = default)
        {
            if (medicalRecordID <= 0)
                throw new ArgumentException("Invalid medical record ID.", nameof(medicalRecordID));

            if (medicationID <= 0)
                throw new ArgumentException("Invalid medication ID.", nameof(medicationID));

            if (excludePrescriptionID is <= 0)
                throw new ArgumentException("Exclude prescription ID must be greater than zero.", nameof(excludePrescriptionID));

            return await _prescriptionDAL.ExistsAsync(medicalRecordID, medicationID, excludePrescriptionID, cancellationToken);
        }

        private async Task ValidatePrescriptionAsync(PrescriptionDTO prescription, bool isNew, CancellationToken cancellationToken)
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

            prescription.Dosage = ValidationHelper.ValidateRequiredString(prescription.Dosage, "Dosage", PrescriptionDTO.MaxDosageLength, trimOnly: false);
            prescription.Frequency = ValidationHelper.ValidateRequiredString(prescription.Frequency, "Frequency", PrescriptionDTO.MaxFrequencyLength, trimOnly: false);
            prescription.SpecialInstructions = ValidationHelper.ValidateOptionalString(prescription.SpecialInstructions, "Special instructions", PrescriptionDTO.MaxSpecialInstructionsLength, trimOnly: false);

            MedicalRecordDTO medicalRecord = await _medicalRecordBLL.GetByIDAsync(prescription.MedicalRecordID, cancellationToken)
                ?? throw new KeyNotFoundException($"Medical record with ID {prescription.MedicalRecordID} was not found.");

            if (isNew && medicalRecord.Appointment?.Status is AppointmentDTO.enStatus.NoShow or AppointmentDTO.enStatus.Canceled)
                throw new InvalidOperationException($"Cannot add a prescription for an appointment with status '{medicalRecord.Appointment.Status}'.");

            if (await _medicationBLL.GetByIDAsync(prescription.MedicationID, cancellationToken) == null)
                throw new KeyNotFoundException($"Medication with ID {prescription.MedicationID} was not found.");

            int? excludeID = isNew ? null : prescription.PrescriptionID;
            if (await _prescriptionDAL.ExistsAsync(prescription.MedicalRecordID, prescription.MedicationID, excludeID, cancellationToken))
                throw new InvalidOperationException("This medication is already prescribed in this medical record.");
        }
    }
}