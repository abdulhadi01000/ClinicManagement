using SimpleClinic.DTO;

namespace SimpleClinic.BusinessLogic.Interfaces
{
    public interface IAppointmentBLL
    {
        Task<int?> AddAsync(AppointmentDTO appointment);
        Task<bool> UpdateAsync(AppointmentDTO appointment);
        Task<bool> CancelAsync(int appointmentID);
        Task<AppointmentDTO?> GetByIDAsync(int appointmentID);
        Task<List<AppointmentDTO>> GetAllAsync(
            AppointmentDTO.enStatus? status,
            int pageSize,
            int offset);
    }
}
