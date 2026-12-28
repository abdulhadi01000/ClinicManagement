namespace ClinicManagement.DTO
{
    public class PrescriptionDTO
    {
        public int PrescriptionID { get; set; }
        public int MedicalRecordID { get; set; }
        public MedicalRecordDTO? MedicalRecord { get; set; }
        public int MedicationID { get; set; }
        public MedicationDTO? Medication { get; set; }
        public string? Dosage { get; set; }
        public string? Frequency { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string? SpecialInstructions { get; set; }

        public const int MaxDosageLength = 50;
        public const int MaxFrequencyLength = 50;
        public const int MaxSpecialInstructionsLength = 500;

    }
}