namespace SimpleClinic.DTO
{
    public class Appointment
    {
        public int AppointmentID {set; get;}
        public int PatientID { set; get; }
        public Patient? Patient {set; get;}
        public int DoctorID { set; get; }
        public Doctor? Doctor {set; get;}
        public DateTime AppointmentDateTime {set; get;}
        public enum enStatus { Pending = 1, Confirmed = 2, Completed = 3, Canceled = 4, Rescheduled = 5, NoShow = 6}
        public enStatus Status { set; get; }
    }
}