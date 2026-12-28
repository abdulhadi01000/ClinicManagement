namespace ClinicManagement.DTO
{
    public class CountryDTO
    {
        public int CountryID { get; set; }
        public string? CountryName { get; set; }
        public const int MaxCountryNameLength = 100;
    }
}