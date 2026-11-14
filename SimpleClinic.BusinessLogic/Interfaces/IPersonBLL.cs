using SimpleClinic.DTO;

namespace SimpleClinic.BusinessLogic.Interfaces
{
    public interface IPersonBLL
    {
        Task<PersonDTO?> GetByIDAsync(int personID);
        Task<int?> AddAsync(PersonDTO personDTO);
        Task<bool> UpdateAsync(PersonDTO personDTO);
        Task<bool> DeleteAsync(int personID);
    }
}