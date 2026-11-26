using SimpleClinic.DTO;

namespace SimpleClinic.DataAccess.Interfaces
{
    public interface ICountryDAL
    {
        Task<CountryDTO?> GetByIDAsync(int countryID, CancellationToken cancellationToken = default);
        Task<List<CountryDTO>> GetAllAsync(CancellationToken cancellationToken = default);
    }
}