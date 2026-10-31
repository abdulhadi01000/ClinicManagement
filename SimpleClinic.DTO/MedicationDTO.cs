namespace SimpleClinic.DTO
{
    public class MedicationDTO
    {
        public int MedicationID {set; get;}
        public string? MedicationName {set; get;}
        public string? Category {set; get;}
        public string? DosageForm {set; get;}
        public string? Strength {set; get;}
        public string? Manufacturer {set; get;}
        public string? Indication {set; get;}
        public string? Classification { set; get; }
    }
}