namespace ClinicManagement.DTO
{
    public class SpecializationDTO
    {
        public int SpecializationID { get; set; }
        public string? SpecializationName { get; set; }

        public const int MaxSpecializationNameLength = 50;

    }
}