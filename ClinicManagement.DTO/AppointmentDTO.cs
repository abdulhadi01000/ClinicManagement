namespace ClinicManagement.DTO
{
    public class AppointmentDTO
    {
        public int AppointmentID { get; set; }
        public int PatientID { get; set; }
        public PatientDTO? Patient { get; set; }
        public int DoctorID { get; set; }
        public DoctorDTO? Doctor { get; set; }
        public DateTime AppointmentDateTime { get; set; }
        public enum enStatus { Pending = 1, Confirmed = 2, Completed = 3, Canceled = 4, Rescheduled = 5, NoShow = 6}
        public enStatus Status { get; set; }
    }
}