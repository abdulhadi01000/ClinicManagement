using SimpleClinic.DTO;

namespace SimpleClinic.BusinessLogic.Interfaces
{
    public interface IAppointmentBLL
    {
        Task<int?> AddAsync(AppointmentDTO appointment);
        Task<bool> UpdateAsync(AppointmentDTO appointment);
        Task<bool> CancelAsync(int appointmentID);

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
