namespace SimpleClinic.DTO
{
    public class MedicalRecordDTO
    {
        public int MedicalRecordID {set; get;}
        public int AppointmentID { set; get; }
        public AppointmentDTO? Appointment {set; get;}
        public string? Description {set; get;}
        public string? Diagnosis {set; get;}
        public string? Notes { set; get; }
    }
}