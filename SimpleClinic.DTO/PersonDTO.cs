namespace SimpleClinic.DTO
{
    public class PersonDTO
    {
        public int PersonID {set; get;}
        public string? FirstName {set; get;}
        public string? SecondName {set; get;}
        public string? LastName {set; get;}
        public string FullName => $"{FirstName} {SecondName} {LastName}".Trim();
        public string? NationalNo {set; get;}
        public int CountryID { get; set; }
        public CountryDTO? Country {set; get;}
        public DateTime BirthDate {set; get;}
        public enum enGender { Male = 1, Female = 2}
        public enGender Gender {set; get;}
        public string? Phone {set; get;}
        public string? Email {set; get;}
        public string? Address { set; get; }
    }
}