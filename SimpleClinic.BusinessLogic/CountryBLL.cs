using SimpleClinic.BusinessLogic.Interfaces;
using SimpleClinic.DataAccess;
using SimpleClinic.DTO;

namespace SimpleClinic.BusinessLogic
{
    public class CountryBLL : ICountryBLL
    {
        public async Task<CountryDTO?> GetByIDAsync(int countryID)
        {
            if (countryID <= 0) return null;

            return await CountryDAL.GetCountryDataByIDAsync(countryID);
        }

        public async Task<List<CountryDTO>> GetAllAsync()
        {
            return await CountryDAL.GetAllCountryDataAsync();
        }
    }
}