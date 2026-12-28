namespace ClinicManagement.DTO
{
    public class DoctorDTO : PersonDTO
    {
        public int DoctorID { get; set; }
        public int SpecializationID { get; set; }
        public SpecializationDTO? Specialization { get; set; }
        public bool IsActive { get; set; }
    }
}