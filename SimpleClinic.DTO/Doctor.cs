namespace SimpleClinic.DTO
{
    public class Doctor : Person
    {
        public int DoctorID {set; get;}
        public int SpecializationID { set; get; }
        public Specialization? Specialization {set; get;}
        public bool IsActive { set; get; }
    }
}