namespace SimpleClinic.DTO
{
    public class MedicalRecord
    {
        public int MedicalRecordID {set; get;}
        public int AppointmentID { set; get; }
        public Appointment? Appointment {set; get;}
        public string? Description {set; get;}
        public string? Diagnosis {set; get;}
        public string? Notes { set; get; }
    }
}