namespace ClinicManagement.DTO
{
    public class MedicalRecordDTO
    {
        public int MedicalRecordID { get; set; }
        public int AppointmentID { get; set; }
        public AppointmentDTO? Appointment { get; set; }
        public string? Description { get; set; }
        public string? Diagnosis { get; set; }
        public string? Notes { get; set; }

        public const int MaxDescriptionLength = 500;
        public const int MaxDiagnosisLength = 500;
        public const int MaxNotesLength = 500;
    }
}