namespace SimpleClinic.DTO
{
    public class PatientDTO : PersonDTO
    {
        public int PatientID {set; get;}
        public bool IsActive { set; get; }
    }
}