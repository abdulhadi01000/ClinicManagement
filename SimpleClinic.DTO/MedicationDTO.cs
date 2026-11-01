namespace SimpleClinic.DTO
{
    public class MedicationDTO
    {
        public int MedicationID { get; set; }
        public string? MedicationName { get; set; }
        public string? Category { get; set; }
        public string? DosageForm { get; set; }
        public string? Strength { get; set; }
        public string? Manufacturer { get; set; }
        public string? Indication { get; set; }
        public string? Classification { get; set; }
    }
}