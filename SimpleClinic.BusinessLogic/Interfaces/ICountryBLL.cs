using SimpleClinic.DTO;

namespace SimpleClinic.BusinessLogic.Interfaces
{
    public interface ICountryBLL
    {
        Task<CountryDTO?> GetByIDAsync(int countryID);
        Task<List<CountryDTO>> GetAllAsync();
    }
}