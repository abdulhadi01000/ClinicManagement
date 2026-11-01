namespace SimpleClinic.DTO
{
    public class PatientDTO : PersonDTO
    {
        public int PatientID { get; set; }
        public bool IsActive { get; set; }
    }
}