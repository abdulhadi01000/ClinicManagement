using ClinicManagement.BusinessLogic.Interfaces;
using ClinicManagement.DataAccess.Interfaces;
using ClinicManagement.DTO;

namespace ClinicManagement.BusinessLogic
{
    public class CountryBLL(ICountryDAL countryDAL) : ICountryBLL
    {
        private readonly ICountryDAL _countryDAL = countryDAL ?? throw new ArgumentNullException(nameof(countryDAL));

        public async Task<CountryDTO?> GetByIDAsync(int countryID, CancellationToken cancellationToken = default)
        {
            if (countryID <= 0) return null;

            return await _countryDAL.GetByIDAsync(countryID, cancellationToken);
        }

        public async Task<List<CountryDTO>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            return await _countryDAL.GetAllAsync(cancellationToken);
        }
    }
}