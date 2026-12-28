using ClinicManagement.BusinessLogic.Interfaces;
using ClinicManagement.DataAccess.Interfaces;
using ClinicManagement.DTO;

namespace ClinicManagement.BusinessLogic
{
    public class AppointmentBLL(
        IAppointmentDAL appointmentDAL,
        IPatientBLL patientBLL,
        IDoctorBLL doctorBLL,
        IMedicalRecordDAL medicalRecordDAL) : IAppointmentBLL
    {
        private readonly IAppointmentDAL _appointmentDAL = appointmentDAL ?? throw new ArgumentNullException(nameof(appointmentDAL));
        private readonly IPatientBLL _patientBLL = patientBLL ?? throw new ArgumentNullException(nameof(patientBLL));
        private readonly IDoctorBLL _doctorBLL = doctorBLL ?? throw new ArgumentNullException(nameof(doctorBLL));
        private readonly IMedicalRecordDAL _medicalRecordDAL = medicalRecordDAL ?? throw new ArgumentNullException(nameof(medicalRecordDAL));

        public async Task<int?> AddAsync(AppointmentDTO appointment, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(appointment);

            if (appointment.Status == 0)
                appointment.Status = AppointmentDTO.enStatus.Pending;

            if (appointment.Status is AppointmentDTO.enStatus.Completed or AppointmentDTO.enStatus.Canceled or AppointmentDTO.enStatus.NoShow)
                throw new InvalidOperationException("New appointments cannot be created with a final status.");

            await ValidateAppointmentAsync(appointment, isNew: true, cancellationToken);

            return await _appointmentDAL.AddAsync(appointment, cancellationToken);
        }
        public async Task<bool> UpdateAsync(AppointmentDTO appointment, CancellationToken cancellationToken = default)
        {
            if (appointment == null || appointment.AppointmentID <= 0)
                throw new ArgumentException("Invalid appointment data or ID for update.");

            AppointmentDTO? existing = await _appointmentDAL.GetByIDAsync(appointment.AppointmentID, cancellationToken) ??
                throw new KeyNotFoundException($"Appointment with ID {appointment.AppointmentID} was not found.");

            if (existing.Status is AppointmentDTO.enStatus.Completed or AppointmentDTO.enStatus.Canceled or AppointmentDTO.enStatus.NoShow)
                throw new InvalidOperationException($"Cannot modify an appointment that is already {existing.Status}.");

            if (appointment.Status != existing.Status)
                throw new InvalidOperationException("Use UpdateStatusAsync or RescheduleAsync to change the appointment status.");

            await ValidateAppointmentAsync(appointment, isNew: false, cancellationToken);

            return await _appointmentDAL.UpdateAsync(appointment, cancellationToken);
        }
        
        public async Task<bool> UpdateStatusAsync(int appointmentID, AppointmentDTO.enStatus newStatus, CancellationToken cancellationToken = default)
        {
            if (appointmentID <= 0)
                throw new ArgumentException("Invalid appointment ID.", nameof(appointmentID));

            if (!Enum.IsDefined(newStatus))
                throw new ArgumentException("Invalid appointment status.", nameof(newStatus));

            AppointmentDTO? existing = await _appointmentDAL.GetByIDAsync(appointmentID, cancellationToken) ??
                throw new KeyNotFoundException($"Appointment with ID {appointmentID} was not found.");

            if (existing.Status == newStatus)
                return true;

            ValidateStatusTransition(existing, newStatus);

            if (newStatus is AppointmentDTO.enStatus.Canceled or AppointmentDTO.enStatus.NoShow
                && await _medicalRecordDAL.ExistsByAppointmentIDAsync(appointmentID, cancellationToken))
                throw new InvalidOperationException($"Cannot mark appointment {appointmentID} as '{newStatus}' because it already has a medical record.");

            return await _appointmentDAL.UpdateStatusAsync(appointmentID, newStatus, cancellationToken);
        }
        public async Task<bool> ConfirmAsync(int appointmentID, CancellationToken cancellationToken = default) =>
            await UpdateStatusAsync(appointmentID, AppointmentDTO.enStatus.Confirmed, cancellationToken);

        public async Task<bool> CancelAsync(int appointmentID, CancellationToken cancellationToken = default) =>
            await UpdateStatusAsync(appointmentID, AppointmentDTO.enStatus.Canceled, cancellationToken);
        public async Task<bool> CompleteAsync(int appointmentID, CancellationToken cancellationToken = default) =>
            await UpdateStatusAsync(appointmentID, AppointmentDTO.enStatus.Completed, cancellationToken);
        public async Task<bool> MarkAsNoShowAsync(int appointmentID, CancellationToken cancellationToken = default) =>
            await UpdateStatusAsync(appointmentID, AppointmentDTO.enStatus.NoShow, cancellationToken);
        public async Task<bool> RescheduleAsync(int appointmentID, DateTime newDateTime, CancellationToken cancellationToken = default)
        {
            AppointmentDTO.enStatus newStatus = AppointmentDTO.enStatus.Rescheduled;

            if (appointmentID <= 0)
                throw new ArgumentException("Invalid appointment ID.", nameof(appointmentID));

            if (newDateTime < DateTime.Now)
                throw new ArgumentException("Appointment date and time must be in the future.");

            AppointmentDTO? existing = await _appointmentDAL.GetByIDAsync(appointmentID, cancellationToken) ??
                throw new KeyNotFoundException($"Appointment with ID {appointmentID} was not found.");

            if (newDateTime == existing.AppointmentDateTime)
                throw new ArgumentException("New appointment date and time must be different from the current schedule.", nameof(newDateTime));

            ValidateStatusTransition(existing, newStatus);

            if (await _medicalRecordDAL.ExistsByAppointmentIDAsync(appointmentID, cancellationToken))
                throw new InvalidOperationException("Cannot reschedule an appointment that already has a medical record.");

            existing.Status = newStatus;
            existing.AppointmentDateTime = newDateTime;

            return await _appointmentDAL.UpdateAsync(existing, cancellationToken);
        }

        public bool CanTransitionTo(AppointmentDTO appointment, AppointmentDTO.enStatus newStatus, out string? reason)
        {
            if (appointment == null)
            {
                reason = "Appointment data is missing.";
                return false;
            }

            if (!Enum.IsDefined(newStatus))
            {
                reason = "Invalid status.";
                return false;
            }

            return TryValidateStatusTransition(appointment, newStatus, out reason);
        }

        public IReadOnlyList<AppointmentDTO.enStatus> GetAllowedNextStatuses(AppointmentDTO appointment)
        {
            if (appointment == null)
                return [];

            return Enum.GetValues<AppointmentDTO.enStatus>()
                .Where(status => status != appointment.Status && CanTransitionTo(appointment, status, out _))
                .ToList();
        }

        public async Task<AppointmentDTO?> GetByIDAsync(int appointmentID, CancellationToken cancellationToken = default)
        {
            if (appointmentID <= 0) return null;

            return await _appointmentDAL.GetByIDAsync(appointmentID, cancellationToken);
        }

        public async Task<List<AppointmentDTO>> GetAllAsync(
            AppointmentDTO.enStatus? status = null,
            int pageSize = 10,
            int offset = 0,
            CancellationToken cancellationToken = default)
        {
            if (pageSize <= 0) pageSize = 10;
            if (offset < 0) offset = 0;

            return await _appointmentDAL.GetFilteredAsync(
                doctorID: null,
                patientID: null,
                status,
                pageSize,
                offset,
                cancellationToken);
        }

        public async Task<List<AppointmentDTO>> GetByDoctorIDAsync(
            int doctorID,
            AppointmentDTO.enStatus? status = null,
            int pageSize = 10,
            int offset = 0,
            CancellationToken cancellationToken = default)
        {
            if (doctorID <= 0) return [];
            if (pageSize <= 0) pageSize = 10;
            if (offset < 0) offset = 0;

            return await _appointmentDAL.GetFilteredAsync(
                doctorID: doctorID,
                patientID: null,
                status,
                pageSize,
                offset,
                cancellationToken);
        }

        public async Task<List<AppointmentDTO>> GetByPatientIDAsync(
            int patientID,
            AppointmentDTO.enStatus? status = null,
            int pageSize = 10,
            int offset = 0,
            CancellationToken cancellationToken = default)
        {
            if (patientID <= 0) return [];
            if (pageSize <= 0) pageSize = 10;
            if (offset < 0) offset = 0;

            return await _appointmentDAL.GetFilteredAsync(
                doctorID: null,
                patientID: patientID,
                status: status,
                pageSize: pageSize,
                offset: offset,
                cancellationToken: cancellationToken);
        }

        public async Task<List<AppointmentDTO>> GetByDoctorAndPatientAsync(
            int doctorID,
            int patientID,
            AppointmentDTO.enStatus? status = null,
            int pageSize = 10,
            int offset = 0,
            CancellationToken cancellationToken = default)
        {
            if (doctorID <= 0 || patientID <= 0) return [];
            if (pageSize <= 0) pageSize = 10;
            if (offset < 0) offset = 0;

            return await _appointmentDAL.GetFilteredAsync(
                doctorID: doctorID,
                patientID: patientID,
                status: status,
                pageSize: pageSize,
                offset: offset,
                cancellationToken: cancellationToken);
        }

        public async Task<bool> ExistsByIDAsync(int appointmentID, CancellationToken cancellationToken = default)
        {
            if (appointmentID <= 0) return false;

            return await _appointmentDAL.ExistsByIDAsync(appointmentID, cancellationToken);
        }

        public async Task<bool> ExistsByDoctorIDAsync(int doctorID, CancellationToken cancellationToken = default)
        {
            if (doctorID <= 0) return false;

            return await _appointmentDAL.ExistsByFilterAsync(doctorID, patientID: null, cancellationToken);
        }

        public async Task<bool> ExistsByPatientIDAsync(int patientID, CancellationToken cancellationToken = default)
        {
            if (patientID <= 0) return false;

            return await _appointmentDAL.ExistsByFilterAsync(doctorID: null, patientID, cancellationToken);
        }

        public async Task<bool> ExistsByDoctorAndPatientAsync(int doctorID, int patientID, CancellationToken cancellationToken = default)
        {
            if (doctorID <= 0 || patientID <= 0) return false;

            return await _appointmentDAL.ExistsByFilterAsync(doctorID, patientID, cancellationToken);
        }

        private static void ValidateStatusTransition(AppointmentDTO existing, AppointmentDTO.enStatus newStatus)
        {
            if (!TryValidateStatusTransition(existing, newStatus, out string? errorMsg))
                throw new InvalidOperationException(errorMsg);
        }
        private static bool TryValidateStatusTransition(
            AppointmentDTO existing,
            AppointmentDTO.enStatus newStatus,
            out string? errorMsg)
        {
            bool IsAllowed = (existing.Status, newStatus) switch
            {
                (AppointmentDTO.enStatus.Pending, AppointmentDTO.enStatus.Confirmed) => true,
                (AppointmentDTO.enStatus.Pending, AppointmentDTO.enStatus.Completed) => true,
                (AppointmentDTO.enStatus.Pending, AppointmentDTO.enStatus.Rescheduled) => true,
                (AppointmentDTO.enStatus.Pending, AppointmentDTO.enStatus.Canceled) => true,

                (AppointmentDTO.enStatus.Confirmed, AppointmentDTO.enStatus.NoShow) => true,
                (AppointmentDTO.enStatus.Confirmed, AppointmentDTO.enStatus.Completed) => true,
                (AppointmentDTO.enStatus.Confirmed, AppointmentDTO.enStatus.Rescheduled) => true,
                (AppointmentDTO.enStatus.Confirmed, AppointmentDTO.enStatus.Canceled) => true,

                (AppointmentDTO.enStatus.Rescheduled, AppointmentDTO.enStatus.Confirmed) => true,
                (AppointmentDTO.enStatus.Rescheduled, AppointmentDTO.enStatus.Completed) => true,
                (AppointmentDTO.enStatus.Rescheduled, AppointmentDTO.enStatus.Rescheduled) => true,
                (AppointmentDTO.enStatus.Rescheduled, AppointmentDTO.enStatus.Canceled) => true,
                _ => false
            };

            if (!IsAllowed)
            {
                errorMsg = $"Cannot transition appointment from '{existing.Status}' to '{newStatus}'.";
                return false;
            }

            if (newStatus is AppointmentDTO.enStatus.Completed or AppointmentDTO.enStatus.NoShow
                && existing.AppointmentDateTime > DateTime.Now)
            {
                errorMsg = $"Cannot mark an appointment as '{newStatus}' before its scheduled time.";
                return false;
            }

            if (newStatus is AppointmentDTO.enStatus.Confirmed or AppointmentDTO.enStatus.Canceled
                && existing.AppointmentDateTime < DateTime.Now)
            {
                errorMsg = $"Cannot mark a past appointment as {newStatus}.";
                return false;
            }

            errorMsg = null;
            return true;
        }

        private async Task ValidateAppointmentAsync(AppointmentDTO appointment, bool isNew, CancellationToken cancellationToken)
        {
            if (appointment.PatientID <= 0)
                throw new ArgumentException("Patient is required.");

            if (appointment.DoctorID <= 0)
                throw new ArgumentException("Doctor is required.");

            if (!Enum.IsDefined(appointment.Status))
                throw new ArgumentException("Invalid appointment status.");

            if (appointment.AppointmentDateTime == default)
                throw new ArgumentException("Appointment Date and Time are required.");

            if (isNew && appointment.AppointmentDateTime < DateTime.Now)
                throw new ArgumentException("Appointment Date and Time cannot be in the past.");

            if (await _patientBLL.GetByIDAsync(appointment.PatientID, cancellationToken) == null)
                throw new KeyNotFoundException($"Patient with ID {appointment.PatientID} was not found.");

            if (await _doctorBLL.GetByIDAsync(appointment.DoctorID, cancellationToken) == null)
                throw new KeyNotFoundException($"Doctor with ID {appointment.DoctorID} was not found.");
        }
    }
}