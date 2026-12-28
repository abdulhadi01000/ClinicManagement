using ClinicManagement.DTO;
using ClinicManagement.BusinessLogic.Helpers;
using ClinicManagement.BusinessLogic.Interfaces;
using ClinicManagement.DataAccess.Interfaces;

namespace ClinicManagement.BusinessLogic
{
    public class PersonBLL(IPersonDAL personDAL) : IPersonBLL
    {
        private readonly IPersonDAL _personDAL = personDAL ?? throw new ArgumentNullException(nameof(personDAL));

        public async Task<int?> AddAsync(PersonDTO personDTO, CancellationToken cancellationToken = default)
        {
            ValidatePerson(personDTO);

            if (await ExistsByNationalNoAsync(personDTO.NationalNo!, cancellationToken: cancellationToken))
                throw new InvalidOperationException($"A person with National Number '{personDTO.NationalNo}' already exists.");

            return await _personDAL.AddAsync(personDTO, cancellationToken);
        }

        public async Task<bool> UpdateAsync(PersonDTO personDTO, CancellationToken cancellationToken = default)
        {
            if (personDTO == null || personDTO.PersonID <= 0)
                throw new ArgumentException("Invalid Person ID for update.");

            ValidatePerson(personDTO);

            if (!await ExistsByIDAsync(personDTO.PersonID, cancellationToken))
                throw new KeyNotFoundException($"Person with ID {personDTO.PersonID} was not found.");

            if (await ExistsByNationalNoAsync(personDTO.NationalNo!, personDTO.PersonID, cancellationToken))
                throw new InvalidOperationException($"Another person with National Number '{personDTO.NationalNo}' already exists.");

            return await _personDAL.UpdateAsync(personDTO, cancellationToken);
        }

        public async Task<PersonDTO?> GetByIDAsync(int personID, CancellationToken cancellationToken = default)
        {
            if (personID <= 0) return null;

            return await _personDAL.GetByIDAsync(personID, cancellationToken);
        }

        public async Task<PersonDTO?> GetByNationalNoAsync(string nationalNo, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(nationalNo))
                throw new ArgumentException("National number cannot be empty.", nameof(nationalNo));

            return await _personDAL.GetByNationalNoAsync(nationalNo.Trim(), cancellationToken);
        }

        public async Task<bool> DeleteAsync(int personID, CancellationToken cancellationToken = default)
        {
            if (personID <= 0) return false;

            return await _personDAL.DeleteAsync(personID, cancellationToken);
        }

        public async Task<bool> ExistsByIDAsync(int personID, CancellationToken cancellationToken = default)
        {
            if (personID <= 0) return false;

            return await _personDAL.ExistsByIDAsync(personID, cancellationToken);
        }

        public async Task<bool> ExistsByNationalNoAsync(string nationalNo, int? excludePersonID = null, CancellationToken cancellationToken = default) 
        {
            if (string.IsNullOrWhiteSpace(nationalNo)) return false;

            return await _personDAL.ExistsByNationalNoAsync(nationalNo.Trim(), excludePersonID, cancellationToken);
        }

        private static void ValidatePerson(PersonDTO person)
        {
            if (person == null)
                throw new ArgumentNullException(nameof(person), "Person data cannot be null.");

            person.FirstName = ValidationHelper.ValidateRequiredString(person.FirstName, "First name", PersonDTO.MaxFirstNameLength);
            person.SecondName = ValidationHelper.ValidateRequiredString(person.SecondName, "Second name", PersonDTO.MaxSecondNameLength);
            person.LastName = ValidationHelper.ValidateRequiredString(person.LastName, "Last name", PersonDTO.MaxLastNameLength);
            person.NationalNo = ValidationHelper.ValidateRequiredString(person.NationalNo, "National number", PersonDTO.MaxNationalNoLength, trimOnly: true);

            if (person.CountryID <= 0)
                throw new ArgumentException("Country is required.");

            if (person.BirthDate > DateTime.Now)
                throw new ArgumentException("Birth date cannot be in the future.");

            if (!Enum.IsDefined(person.Gender))
                throw new ArgumentException("Gender is undefined.");

            person.Phone = ValidationHelper.ValidateRequiredString(person.Phone, "Phone", PersonDTO.MaxPhoneLength, trimOnly: true);
            
            person.Email = ValidationHelper.ValidateOptionalString(person.Email, "Email", PersonDTO.MaxEmailLength, trimOnly: true);
            if (person.Email != null && !MailAddress.TryCreate(person.Email, out _))
                throw new ArgumentException("Invalid email format.");

            person.Address = ValidationHelper.ValidateOptionalString(person.Address, "Address", PersonDTO.MaxAddressLength);
        }
    }
}