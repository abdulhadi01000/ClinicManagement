using SimpleClinic.DTO;
using SimpleClinic.DataAccess;
using SimpleClinic.BusinessLogic.Interfaces;

namespace SimpleClinic.BusinessLogic
{
    public class AppointmentBLL(IPatientBLL patientBLL, IDoctorBLL doctorBLL) : IAppointmentBLL
    {
        private readonly IPatientBLL _patientBLL = patientBLL ?? throw new ArgumentNullException(nameof(patientBLL));
        private readonly IDoctorBLL _doctorBLL = doctorBLL ?? throw new ArgumentNullException(nameof(doctorBLL));

        public async Task<int?> AddAsync(AppointmentDTO appointment) 
        {
            if (appointment == null)
                throw new ArgumentNullException(nameof(appointment), "Appointment data cannot be null.");

            if (appointment.Status == 0)
                appointment.Status = AppointmentDTO.enStatus.Pending;

            if (appointment.Status is AppointmentDTO.enStatus.Completed or AppointmentDTO.enStatus.Canceled or AppointmentDTO.enStatus.NoShow)
                throw new InvalidOperationException("New appointments cannot be created with a final status.");

            await ValidateAppointmentAsync(appointment, isNew:true);

            return await AppointmentDAL.AddAppointmentAsync(appointment);
        }
        public async Task<bool> UpdateAsync(AppointmentDTO appointment) 
        {
            if (appointment == null || appointment.AppointmentID <= 0)
                throw new ArgumentException("Invalid appointment data or ID for update.");

            AppointmentDTO? existing = await AppointmentDAL.GetAppointmentDataByIDAsync(appointment.AppointmentID) ??
                throw new KeyNotFoundException($"Appointment with ID {appointment.AppointmentID} was not found.");   

            if (existing.Status is AppointmentDTO.enStatus.Completed or AppointmentDTO.enStatus.Canceled or AppointmentDTO.enStatus.NoShow)
                throw new InvalidOperationException($"Cannot modify an appointment that is already {existing.Status}.");

            await ValidateAppointmentAsync(appointment, isNew: false);

            return await AppointmentDAL.UpdateAppointmentAsync(appointment);
        }
        public async Task<bool> CancelAsync(int appointmentID) 
        {
            if (appointmentID <= 0)
                throw new ArgumentException("Invalid appointment ID.", nameof(appointmentID));

            AppointmentDTO? existing = await AppointmentDAL.GetAppointmentDataByIDAsync(appointmentID) ??
                throw new KeyNotFoundException($"Appointment with ID {appointmentID} was not found.");

            if (existing.Status is AppointmentDTO.enStatus.Completed)
                throw new InvalidOperationException("Cannot cancel a completed appointment.");

            if (existing.Status == AppointmentDTO.enStatus.Canceled)
                return true;

            return await AppointmentDAL.CancelAppointmentAsync(appointmentID);
        }
        public async Task<AppointmentDTO?> GetByIDAsync(int appointmentID) 
        {
            if (appointmentID <= 0) return null;

            return await AppointmentDAL.GetAppointmentDataByIDAsync(appointmentID);
        }
        public async Task<List<AppointmentDTO>> GetAllAsync(
            AppointmentDTO.enStatus? status = null,
            int pageSize = 10,
            int offset = 0
            )
        {
            if (pageSize <= 0) pageSize = 10;
            if (offset < 0) offset = 0;

            return await AppointmentDAL.GetFilteredAppointmentDataAsync(
                doctorID: null,
                patientID: null,
                (int?)status,
                pageSize, 
                offset);
        }

        public async Task<List<AppointmentDTO>> GetByDoctorIDAsync(
            int doctorID,
            AppointmentDTO.enStatus? status = null,
            int pageSize = 10,
            int offset = 0
            )
        {
            if (doctorID <= 0) return new List<AppointmentDTO>();
            if (pageSize <= 0) pageSize = 10;
            if (offset < 0) offset = 0;

            return await AppointmentDAL.GetFilteredAppointmentDataAsync(
                doctorID: doctorID,
                patientID: null,
                (int?)status,
                pageSize,
                offset);
        }

        public async Task<List<AppointmentDTO>> GetByPatientIDAsync(
            int patientID,
            AppointmentDTO.enStatus? status = null,
            int pageSize = 10,
            int offset = 0
            )
        {
            if (patientID <= 0) return new List<AppointmentDTO>();
            if (pageSize <= 0) pageSize = 10;
            if (offset < 0) offset = 0;

            return await AppointmentDAL.GetFilteredAppointmentDataAsync(
                doctorID: null,
                patientID: patientID,
                status: (int?)status,
                pageSize: pageSize,
                offset: offset);
        }

        public async Task<List<AppointmentDTO>> GetByDoctorAndPatientAsync(
            int doctorID,
            int patientID,
            AppointmentDTO.enStatus? status = null,
            int pageSize = 10,
            int offset = 0
            )
        {
            if (doctorID <= 0 || patientID <= 0) return new List<AppointmentDTO>();
            if (pageSize <= 0) pageSize = 10;
            if (offset < 0) offset = 0;

            return await AppointmentDAL.GetFilteredAppointmentDataAsync(
                doctorID: doctorID,
                patientID: patientID,
                status: (int?)status,
                pageSize: pageSize,
                offset: offset);
        }

        public async Task<bool> ExistsByIDAsync(int appointmentID)
        {
            if (appointmentID <= 0) return false;

            return await AppointmentDAL.IsAppointmentExistByIDAsync(appointmentID);
        }

        public async Task<bool> ExistsByDoctorIDAsync(int doctorID)
        {
            if (doctorID <= 0) return false;

            return await AppointmentDAL.IsAppointmentExistByFilterAsync(doctorID, patientID: null);
        }

        public async Task<bool> ExistsByPatientIDAsync(int patientID)
        {
            if (patientID <= 0) return false;

            return await AppointmentDAL.IsAppointmentExistByFilterAsync(doctorID:null, patientID);
        }

        public async Task<bool> ExistsByDoctorAndPatientAsync(int doctorID, int patientID)
        {
            if (doctorID <= 0 || patientID <= 0) return false;

            return await AppointmentDAL.IsAppointmentExistByFilterAsync(doctorID, patientID);
        }

        private async Task ValidateAppointmentAsync(AppointmentDTO appointment, bool isNew)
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

            if (await _patientBLL.GetByIDAsync(appointment.PatientID) == null)
                throw new KeyNotFoundException($"Patient with ID {appointment.PatientID} was not found.");

            if (await _doctorBLL.GetByIDAsync(appointment.DoctorID) == null)
                throw new KeyNotFoundException($"Doctor with ID {appointment.DoctorID} was not found.");
        }
    }
}