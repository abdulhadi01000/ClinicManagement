using SimpleClinic.DTO;
using SimpleClinic.DataAccess;
using SimpleClinic.BusinessLogic.Interfaces;
using SimpleClinic.BusinessLogic.Helpers;

namespace SimpleClinic.BusinessLogic
{
    public class MedicalRecordBLL(IAppointmentBLL appointmentBLL) : IMedicalRecordBLL
    {
        private readonly IAppointmentBLL _appointmentBLL = appointmentBLL ?? throw new ArgumentNullException(nameof(appointmentBLL));

        public async Task<int?> AddAsync(MedicalRecordDTO medicalRecord)
        {
            if (medicalRecord == null)
                throw new ArgumentNullException(nameof(medicalRecord), "Medical record data cannot be null.");

            await ValidateMedicalRecord(medicalRecord);
            
            if (await MedicalRecordDAL.IsMedicalRecordExistByAppointmentIDAsync(medicalRecord.AppointmentID))
                throw new InvalidOperationException($"A medical record already exists for appointment ID {medicalRecord.AppointmentID}.");
            
            return await MedicalRecordDAL.AddMedicalRecordAsync(medicalRecord);
        }

        public async Task<bool> UpdateAsync(MedicalRecordDTO medicalRecord)
        {
            if (medicalRecord == null)
                throw new ArgumentNullException(nameof(medicalRecord), "Medical record data cannot be null.");

            if (medicalRecord.MedicalRecordID <= 0)
                throw new ArgumentException("Invalid medical record ID for update.", nameof(medicalRecord));

            var existing = await MedicalRecordDAL.GetMedicalRecordByIDAsync(medicalRecord.MedicalRecordID)
                ?? throw new KeyNotFoundException($"Medical record with ID {medicalRecord.MedicalRecordID} was not found.");

            if (existing.AppointmentID != medicalRecord.AppointmentID)
                throw new InvalidOperationException("Cannot change the appointment associated with an existing medical record.");

            await ValidateMedicalRecord(medicalRecord);

            return await MedicalRecordDAL.UpdateMedicalRecordAsync(medicalRecord);
        }
        public async Task<List<MedicalRecordDTO>> GetAllAsync(int pageSize = 10, int offset = 0)
        {
            if (pageSize <= 0) pageSize = 10;
            if (offset < 0) offset = 0;

            return await MedicalRecordDAL.GetAllMedicalRecordsAsync(pageSize, offset);
        }
        
        public async Task<MedicalRecordDTO?> GetByIDAsync(int medicalRecordID)
        {
            if (medicalRecordID <= 0)
                return null;

            return await MedicalRecordDAL.GetMedicalRecordByIDAsync(medicalRecordID);
        }

        public async Task<MedicalRecordDTO?> GetByAppointmentIDAsync(int appointmentID)
        {
            if (appointmentID <= 0)
                return null;

            return await MedicalRecordDAL.GetMedicalRecordByAppointmentIDAsync(appointmentID);
        }

        public async Task<bool> IsExistByIDAsync(int medicalRecordID)
        {
            if (medicalRecordID <= 0)
                return false;

            return await MedicalRecordDAL.IsMedicalRecordExistByIDAsync(medicalRecordID);
        }
        
        public async Task<bool> IsExistByAppointmentIDAsync(int appointmentID)
        {
            if (appointmentID <= 0)
                return false;

            return await MedicalRecordDAL.IsMedicalRecordExistByAppointmentIDAsync(appointmentID);
        }

        private async Task ValidateMedicalRecord(MedicalRecordDTO medicalRecord)
        {
            if (medicalRecord.AppointmentID <= 0)
                throw new ArgumentException("Appointment ID is required.");

            if (string.IsNullOrWhiteSpace(medicalRecord.Diagnosis))
                throw new ArgumentException("Diagnosis is required.");
            medicalRecord.Diagnosis = medicalRecord.Diagnosis.NormalizeSpaces();

            if (string.IsNullOrWhiteSpace(medicalRecord.Description))
                throw new ArgumentException("Description is required.");
            medicalRecord.Description = medicalRecord.Description.NormalizeSpaces();

            medicalRecord.Notes = string.IsNullOrWhiteSpace(medicalRecord.Notes) ?
            null :
            medicalRecord.Notes.NormalizeSpaces();

            var appointment = await _appointmentBLL.GetByIDAsync(medicalRecord.AppointmentID)
                ?? throw new KeyNotFoundException($"Appointment with ID {medicalRecord.AppointmentID} was not found.");

            if (appointment.Status is not (AppointmentDTO.enStatus.Completed or AppointmentDTO.enStatus.Confirmed))
                throw new InvalidOperationException($"Cannot create or update a medical record for an appointment with status '{appointment.Status}'.");
        }
    }
}