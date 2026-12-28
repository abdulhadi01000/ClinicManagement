using Microsoft.Data.SqlClient;
using ClinicManagement.DataAccess.Interfaces;
using ClinicManagement.DTO;

namespace ClinicManagement.DataAccess
{
    internal class CountryDAL(string? connectionString = null) : ICountryDAL
    {
        private readonly string _connectionString = connectionString ?? ConnectionConfig.ConnectionString;

        public async Task<CountryDTO?> GetByIDAsync(int countryID, CancellationToken cancellationToken = default)
        {
            await using SqlConnection conn = new(_connectionString);
            await using SqlCommand cmd = new("usp_Country_GetByID", conn)
            {
                CommandType = CommandType.StoredProcedure
            };
            cmd.Parameters.Add("@CountryID", SqlDbType.Int).Value = countryID;

            await conn.OpenAsync(cancellationToken);
            await using SqlDataReader reader = await cmd.ExecuteReaderAsync(
                CommandBehavior.SingleRow | CommandBehavior.SequentialAccess,
                cancellationToken);

            if (await reader.ReadAsync(cancellationToken))
            {
                CountryOrdinals ord = GetCountryOrdinals(reader);
                return MapReaderToCountryDTO(reader, ord);
            }

            return null;
        }

        public async Task<List<CountryDTO>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            List<CountryDTO> countriesList = new(200);

            await using SqlConnection conn = new(_connectionString);
            await using SqlCommand cmd = new("usp_Country_GetAll", conn)
            {
                CommandType = CommandType.StoredProcedure
            };

            await conn.OpenAsync(cancellationToken);
            await using SqlDataReader reader = await cmd.ExecuteReaderAsync(
                CommandBehavior.SequentialAccess,
                cancellationToken);

            CountryOrdinals ord = GetCountryOrdinals(reader);
            while (await reader.ReadAsync(cancellationToken))
            {
                countriesList.Add(MapReaderToCountryDTO(reader, ord));
            }

            return countriesList;
        }

        #region Helper Methods for Mapping & Ordinals

        private readonly record struct CountryOrdinals(int CountryIDOrd, int CountryNameOrd);
        private static CountryOrdinals GetCountryOrdinals(SqlDataReader reader)
        {
            return new CountryOrdinals
            {
                CountryIDOrd = reader.GetOrdinal("CountryID"),
                CountryNameOrd = reader.GetOrdinal("CountryName")
            };
        }

        private static CountryDTO MapReaderToCountryDTO(SqlDataReader reader, CountryOrdinals ord)
        {
            int countryID = reader.GetInt32(ord.CountryIDOrd);
            string countryName = reader.GetString(ord.CountryNameOrd);

            return new CountryDTO
            {
                CountryID = countryID,
                CountryName = countryName
            };
        }

        #endregion
    }
}