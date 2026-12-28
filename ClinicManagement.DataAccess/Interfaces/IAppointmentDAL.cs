using ClinicManagement.DTO;

namespace ClinicManagement.DataAccess.Interfaces
{
    public interface IAppointmentDAL
    {
        Task<AppointmentDTO?> GetByIDAsync(int appointmentID, CancellationToken cancellationToken = default);
        Task<List<AppointmentDTO>> GetFilteredAsync(
            int? doctorID = null,
            int? patientID = null,
            AppointmentDTO.enStatus? status = null,
            int pageSize = 10,
            int offset = 0,
            CancellationToken cancellationToken = default);
        Task<int?> AddAsync(AppointmentDTO appointment, CancellationToken cancellationToken = default);
        Task<bool> UpdateAsync(AppointmentDTO appointment, CancellationToken cancellationToken = default);
        Task<bool> UpdateStatusAsync(int appointmentID, AppointmentDTO.enStatus status, CancellationToken cancellationToken = default);
        Task<bool> ExistsByIDAsync(int appointmentID, CancellationToken cancellationToken = default);
        Task<bool> ExistsByFilterAsync(int? doctorID, int? patientID, CancellationToken cancellationToken = default);
    }
}