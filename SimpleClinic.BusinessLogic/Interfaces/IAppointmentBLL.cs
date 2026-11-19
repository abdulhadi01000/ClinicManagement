using SimpleClinic.DTO;

namespace SimpleClinic.BusinessLogic.Interfaces
{
    public interface IAppointmentBLL
    {
        Task<int?> AddAsync(AppointmentDTO appointment);
        Task<bool> UpdateAsync(AppointmentDTO appointment);

        Task<bool> UpdateStatusAsync(int appointmentID, AppointmentDTO.enStatus newStatus);
        Task<bool> ConfirmAsync(int appointmentID);
        Task<bool> CancelAsync(int appointmentID);
        Task<bool> CompleteAsync(int appointmentID);
        Task<bool> MarkAsNoShowAsync(int appointmentID);
        Task<bool> RescheduleAsync(int appointmentID, DateTime newDateTime);

        bool CanTransitionTo(AppointmentDTO appointment, AppointmentDTO.enStatus newStatus, out string? reason);
        IReadOnlyList<AppointmentDTO.enStatus> GetAllowedNextStatuses(AppointmentDTO appointment);

        Task<AppointmentDTO?> GetByIDAsync(int appointmentID);
        Task<List<AppointmentDTO>> GetAllAsync(AppointmentDTO.enStatus? status = null, int pageSize = 10, int offset = 0);
        Task<List<AppointmentDTO>> GetByDoctorIDAsync(int doctorID, AppointmentDTO.enStatus? status = null, int pageSize = 10, int offset = 0);
        Task<List<AppointmentDTO>> GetByPatientIDAsync(int patientID, AppointmentDTO.enStatus? status = null, int pageSize = 10, int offset = 0);
        Task<List<AppointmentDTO>> GetByDoctorAndPatientAsync(int doctorID, int patientID, AppointmentDTO.enStatus? status = null, int pageSize = 10, int offset = 0);

        Task<bool> ExistsByIDAsync(int appointmentID);
        Task<bool> ExistsByDoctorIDAsync(int doctorID);
        Task<bool> ExistsByPatientIDAsync(int patientID);
        Task<bool> ExistsByDoctorAndPatientAsync(int doctorID, int patientID);
    }
}
