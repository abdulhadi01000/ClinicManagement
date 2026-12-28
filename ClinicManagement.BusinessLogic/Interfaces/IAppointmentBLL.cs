using ClinicManagement.DTO;

namespace ClinicManagement.BusinessLogic.Interfaces
{
    public interface IAppointmentBLL
    {
        Task<int?> AddAsync(AppointmentDTO appointment, CancellationToken cancellationToken = default);
        Task<bool> UpdateAsync(AppointmentDTO appointment, CancellationToken cancellationToken = default);

        Task<bool> UpdateStatusAsync(int appointmentID, AppointmentDTO.enStatus newStatus, CancellationToken cancellationToken = default);
        Task<bool> ConfirmAsync(int appointmentID, CancellationToken cancellationToken = default);
        Task<bool> CancelAsync(int appointmentID, CancellationToken cancellationToken = default);
        Task<bool> CompleteAsync(int appointmentID, CancellationToken cancellationToken = default);
        Task<bool> MarkAsNoShowAsync(int appointmentID, CancellationToken cancellationToken = default);
        Task<bool> RescheduleAsync(int appointmentID, DateTime newDateTime, CancellationToken cancellationToken = default);

        bool CanTransitionTo(AppointmentDTO appointment, AppointmentDTO.enStatus newStatus, out string? reason);
        IReadOnlyList<AppointmentDTO.enStatus> GetAllowedNextStatuses(AppointmentDTO appointment);

        Task<AppointmentDTO?> GetByIDAsync(int appointmentID, CancellationToken cancellationToken = default);
        Task<List<AppointmentDTO>> GetAllAsync(AppointmentDTO.enStatus? status = null, int pageSize = 10, int offset = 0, CancellationToken cancellationToken = default);
        Task<List<AppointmentDTO>> GetByDoctorIDAsync(int doctorID, AppointmentDTO.enStatus? status = null, int pageSize = 10, int offset = 0, CancellationToken cancellationToken = default);
        Task<List<AppointmentDTO>> GetByPatientIDAsync(int patientID, AppointmentDTO.enStatus? status = null, int pageSize = 10, int offset = 0, CancellationToken cancellationToken = default);
        Task<List<AppointmentDTO>> GetByDoctorAndPatientAsync(int doctorID, int patientID, AppointmentDTO.enStatus? status = null, int pageSize = 10, int offset = 0, CancellationToken cancellationToken = default);

        Task<bool> ExistsByIDAsync(int appointmentID, CancellationToken cancellationToken = default);
        Task<bool> ExistsByDoctorIDAsync(int doctorID, CancellationToken cancellationToken = default);
        Task<bool> ExistsByPatientIDAsync(int patientID, CancellationToken cancellationToken = default);
        Task<bool> ExistsByDoctorAndPatientAsync(int doctorID, int patientID, CancellationToken cancellationToken = default);
    }
}