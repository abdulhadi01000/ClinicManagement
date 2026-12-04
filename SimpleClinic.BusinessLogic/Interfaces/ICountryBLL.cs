using SimpleClinic.DTO;

namespace SimpleClinic.BusinessLogic.Interfaces
{
    public interface ICountryBLL
    {
        Task<CountryDTO?> GetByIDAsync(int countryID, CancellationToken cancellationToken = default);
        Task<List<CountryDTO>> GetAllAsync(CancellationToken cancellationToken = default);
    }
}