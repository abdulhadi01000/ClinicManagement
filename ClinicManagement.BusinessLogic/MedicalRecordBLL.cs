using ClinicManagement.BusinessLogic.Helpers;
using ClinicManagement.BusinessLogic.Interfaces;
using ClinicManagement.DataAccess.Interfaces;
using ClinicManagement.DTO;

namespace ClinicManagement.BusinessLogic
{
    public class MedicalRecordBLL(
        IMedicalRecordDAL medicalRecordDAL,
        IAppointmentBLL appointmentBLL) : IMedicalRecordBLL
    {
        private readonly IMedicalRecordDAL _medicalRecordDAL = medicalRecordDAL ?? throw new ArgumentNullException(nameof(medicalRecordDAL));
        private readonly IAppointmentBLL _appointmentBLL = appointmentBLL ?? throw new ArgumentNullException(nameof(appointmentBLL));

        public async Task<MedicalRecordDTO?> GetByIDAsync(int medicalRecordID, CancellationToken cancellationToken = default)
        {
            if (medicalRecordID <= 0)
                return null;

            return await _medicalRecordDAL.GetByIDAsync(medicalRecordID,cancellationToken);
        }

        public async Task<MedicalRecordDTO?> GetByAppointmentIDAsync(int appointmentID, CancellationToken cancellationToken = default)
        {
            if (appointmentID <= 0)
                return null;

            return await _medicalRecordDAL.GetByAppointmentIDAsync(appointmentID, cancellationToken);
        }

        public async Task<List<MedicalRecordDTO>> GetAllAsync(int pageSize = 10, int offset = 0, CancellationToken cancellationToken = default)
        {
            if (pageSize <= 0) pageSize = 10;
            if (offset < 0) offset = 0;

            return await _medicalRecordDAL.GetAllAsync(pageSize, offset, cancellationToken);
        }


        public async Task<int?> AddAsync(MedicalRecordDTO medicalRecord, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(medicalRecord);

            await ValidateMedicalRecordAsync(medicalRecord, cancellationToken);

            if (await _medicalRecordDAL.ExistsByAppointmentIDAsync(medicalRecord.AppointmentID, cancellationToken))
                throw new InvalidOperationException($"A medical record already exists for appointment ID {medicalRecord.AppointmentID}.");

            return await _medicalRecordDAL.AddAsync(medicalRecord, cancellationToken);
        }

        public async Task<bool> UpdateAsync(MedicalRecordDTO medicalRecord, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(medicalRecord);

            if (medicalRecord.MedicalRecordID <= 0)
                throw new ArgumentException("Invalid medical record ID for update.", nameof(medicalRecord));

            var existing = await _medicalRecordDAL.GetByIDAsync(medicalRecord.MedicalRecordID, cancellationToken)
                ?? throw new KeyNotFoundException($"Medical record with ID {medicalRecord.MedicalRecordID} was not found.");

            if (existing.AppointmentID != medicalRecord.AppointmentID)
                throw new InvalidOperationException("Cannot change the appointment associated with an existing medical record.");

            await ValidateMedicalRecordAsync(medicalRecord, cancellationToken);

            return await _medicalRecordDAL.UpdateAsync(medicalRecord, cancellationToken);
        }

        public async Task<bool> IsExistByIDAsync(int medicalRecordID, CancellationToken cancellationToken = default)
        {
            if (medicalRecordID <= 0)
                return false;

            return await _medicalRecordDAL.ExistsByIDAsync(medicalRecordID, cancellationToken);
        }

        public async Task<bool> IsExistByAppointmentIDAsync(int appointmentID, CancellationToken cancellationToken = default)
        {
            if (appointmentID <= 0)
                return false;

            return await _medicalRecordDAL.ExistsByAppointmentIDAsync(appointmentID, cancellationToken);
        }

        private async Task ValidateMedicalRecordAsync(MedicalRecordDTO medicalRecord, CancellationToken cancellationToken)
        {
            if (medicalRecord.AppointmentID <= 0)
                throw new ArgumentException("Appointment ID is required.");

            medicalRecord.Diagnosis = ValidationHelper.ValidateRequiredString(medicalRecord.Diagnosis, "Diagnosis", MedicalRecordDTO.MaxDiagnosisLength, trimOnly: false);
            medicalRecord.Description = ValidationHelper.ValidateRequiredString(medicalRecord.Description, "Description", MedicalRecordDTO.MaxDescriptionLength, trimOnly: false);
            medicalRecord.Notes = ValidationHelper.ValidateOptionalString(medicalRecord.Notes, "Notes", MedicalRecordDTO.MaxNotesLength, trimOnly: false);

            var appointment = await _appointmentBLL.GetByIDAsync(medicalRecord.AppointmentID, cancellationToken)
                ?? throw new KeyNotFoundException($"Appointment with ID {medicalRecord.AppointmentID} was not found.");

            if (appointment.Status is not (AppointmentDTO.enStatus.Completed or AppointmentDTO.enStatus.Confirmed))
                throw new InvalidOperationException($"Cannot create or update a medical record for an appointment with status '{appointment.Status}'.");
        }

    }
}