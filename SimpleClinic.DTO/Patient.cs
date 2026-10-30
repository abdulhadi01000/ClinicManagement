namespace SimpleClinic.DTO
{
    public class Patient : Person
    {
        public int PatientID {set; get;}
        public bool IsActive { set; get; }
    }
}