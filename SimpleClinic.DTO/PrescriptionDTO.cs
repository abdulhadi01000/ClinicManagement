namespace SimpleClinic.DTO
{
    public class PrescriptionDTO
    {
        public int PrescriptionID {set; get;}
        public int MedicalRecordID {set; get;}
        public MedicalRecordDTO? MedicalRecord {set; get;}
        public int MedicationID {set; get;}
        public MedicationDTO? Medication {set; get;}
        public string? Dosage {set; get;}
        public string? Frequency {set; get;}
        public DateTime StartDate {set; get;}
        public DateTime EndDate {set; get;}
        public string? SpecialInstructions { set; get; }
    }
}