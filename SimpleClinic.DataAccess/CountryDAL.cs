using System;
using System.Data;
using Microsoft.Data.SqlClient;
using SimpleClinic.DTO;

namespace SimpleClinic.DataAccess
{
    public static class CountryDAL
    {
        public static async Task<CountryDTO?> GetCountryDataByIDAsync(int countryID)
        {
            CountryDTO? c = null;

            using (SqlConnection conn = new SqlConnection(ConnectionConfig.ConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand("usp_Country_GetByID", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@CountryID", countryID);

                    try
                    {
                        await conn.OpenAsync();
                        using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                c = new CountryDTO
                                {
                                    CountryID = Convert.ToInt32(reader["CountryID"]),
                                    CountryName = reader["CountryName"].ToString(),
                                };
                            }
                        }

                    }
                    catch
                    {
                        throw;
                    }
                }
            }
            return c;
        }

        public static async Task<List<CountryDTO>> GetAllCountryDataAsync()
        {
            List<CountryDTO> countriesList = new List<CountryDTO>();

            using (SqlConnection conn = new SqlConnection(ConnectionConfig.ConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand("usp_Country_GetAll", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    try
                    {
                        await conn.OpenAsync();
                        using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                        {
                            int cIDOrdinal = reader.GetOrdinal("CountryID");
                            int cNameOrdinal = reader.GetOrdinal("CountryName");

                            while (await reader.ReadAsync())
                            {
                                countriesList.Add(new CountryDTO
                                {
                                    CountryID = reader.GetInt32(cIDOrdinal),
                                    CountryName = reader.GetString(cNameOrdinal),
                                });
                            }
                        }
                    }
                    catch
                    {
                        throw;
                    }

                }
            }
            return countriesList;
        }
    }
}