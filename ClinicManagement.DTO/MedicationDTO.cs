namespace ClinicManagement.DTO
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

        public const int MaxMedicationNameLength = 100;
        public const int MaxCategoryLength = 50;
        public const int MaxDosageFormLength = 50;
        public const int MaxStrengthLength = 50;
        public const int MaxManufacturerLength = 100;
        public const int MaxIndicationLength = 100;
        public const int MaxClassificationLength = 50;

    }
}