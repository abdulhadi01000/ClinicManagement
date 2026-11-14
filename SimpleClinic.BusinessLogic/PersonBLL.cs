using SimpleClinic.DTO;
using SimpleClinic.DataAccess;
using SimpleClinic.BusinessLogic.Helpers;
using SimpleClinic.BusinessLogic.Interfaces;
using System.Net.Mail;

namespace SimpleClinic.BusinessLogic
{
    public class PersonBLL : IPersonBLL
    {
        public async Task<int?> AddAsync(PersonDTO personDTO)
        {
            ValidatePerson(personDTO);

            if (await ExistsByNationalNoAsync(personDTO.NationalNo!))
                throw new InvalidOperationException($"A person with National Number '{personDTO.NationalNo}' already exists.");

            return await PersonDAL.AddPersonAsync(personDTO);
        }

        public async Task<bool> UpdateAsync(PersonDTO personDTO)
        {
            if (personDTO == null || personDTO.PersonID <= 0)
                throw new ArgumentException("Invalid Person ID for update.");

            ValidatePerson(personDTO);

            if (!await ExistsByIDAsync(personDTO.PersonID))
                throw new KeyNotFoundException($"Person with ID {personDTO.PersonID} was not found.");

            if (await ExistsByNationalNoAsync(personDTO.NationalNo!, personDTO.PersonID))
                throw new InvalidOperationException($"Another person with National Number '{personDTO.NationalNo}' already exists.");

            return await PersonDAL.UpdatePersonAsync(personDTO);
        }

        public async Task<PersonDTO?> GetByIDAsync(int personID)
        {
            if (personID <= 0) return null;

            return await PersonDAL.GetPersonDataByIDAsync(personID);
        }

        public async Task<bool> DeleteAsync(int personID)
        {
            if (personID <= 0) return false;

            return await PersonDAL.DeletePersonAsync(personID);
        }

        public async Task<bool> ExistsByIDAsync(int personID)
        {
            if (personID <= 0) return false;

            return await PersonDAL.IsPersonExistByIDAsync(personID);
        }

        public async Task<bool> ExistsByNationalNoAsync(string nationalNo, int? excludePersonID = null) 
        {
            if (string.IsNullOrWhiteSpace(nationalNo)) return false;

            return await PersonDAL.IsPersonExistByNationalNoAsync(nationalNo.Trim(), excludePersonID);
        }

        private static void ValidatePerson(PersonDTO person)
        {
            if (person == null)
                throw new ArgumentNullException(nameof(person), "Person data cannot be null.");

            if (string.IsNullOrWhiteSpace(person.FirstName))
                throw new ArgumentException("First name is required.");
            person.FirstName = person.FirstName.NormalizeSpaces();

            if (string.IsNullOrWhiteSpace(person.SecondName))
                throw new ArgumentException("Second name is required.");
            person.SecondName= person.SecondName.NormalizeSpaces();

            if (string.IsNullOrWhiteSpace(person.LastName))
                throw new ArgumentException("Last name is required.");
            person.LastName = person.LastName.NormalizeSpaces();

            if (string.IsNullOrWhiteSpace(person.NationalNo))
                throw new ArgumentException("National number is required.");
            person.NationalNo = person.NationalNo.Trim();

            if (person.CountryID <= 0)
                throw new ArgumentException("Country is required.");

            if (person.BirthDate > DateTime.Now)
                throw new ArgumentException("Birth date cannot be in the future.");

            if (!Enum.IsDefined(typeof(PersonDTO.enGender),person.Gender))
                throw new ArgumentException("Gender is undefined.");

            if (string.IsNullOrWhiteSpace(person.Phone))
                throw new ArgumentException("Phone is required.");
            person.Phone = person.Phone.Trim();

            if (string.IsNullOrWhiteSpace(person.Email))
            {
                person.Email = null;
            }
            else
            {
                person.Email = person.Email.Trim();
                if (!MailAddress.TryCreate(person.Email, out _))
                    throw new ArgumentException("Invalid email format.");
            }

            person.Address = string.IsNullOrWhiteSpace(person.Address) ? null : person.Address.NormalizeSpaces();
        }
    }
}