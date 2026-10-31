namespace SimpleClinic.DTO
{
    public class DoctorDTO : PersonDTO
    {
        public int DoctorID {set; get;}
        public int SpecializationID { set; get; }
        public SpecializationDTO? Specialization {set; get;}
        public bool IsActive { set; get; }
    }
}