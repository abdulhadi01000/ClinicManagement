namespace ClinicManagement.DTO
{
    public class PersonDTO
    {
        public int PersonID { get; set; }
        public string? FirstName { get; set; }
        public string? SecondName { get; set; }
        public string? LastName { get; set; }
        public string FullName => $"{FirstName} {SecondName} {LastName}".Trim();
        public string? NationalNo { get; set; }
        public int CountryID { get; set; }
        public CountryDTO? Country { get; set; }
        public DateTime BirthDate { get; set; }
        public enum enGender { Male = 1, Female = 2}
        public enGender Gender { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public string? Address { get; set; }

        public const int MaxFirstNameLength = 30;
        public const int MaxSecondNameLength = 30;
        public const int MaxLastNameLength = 30;
        public const int MaxNationalNoLength = 30;
        public const int MaxPhoneLength = 30;
        public const int MaxEmailLength = 50;
        public const int MaxAddressLength = 150;

    }
}