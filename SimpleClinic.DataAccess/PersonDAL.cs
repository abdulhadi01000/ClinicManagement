using System;
using System.Data;
using Microsoft.Data.SqlClient;
using SimpleClinic.DTO;

namespace SimpleClinic.DataAccess
{
    public static class PersonDAL
    {
        public static async Task<int> AddPersonAsync(PersonDTO p)
        {
            int newPersonID = -1;

            using (SqlConnection conn = new SqlConnection(ConnectionConfig.ConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand("usp_Person_Add", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@FirstName", p.FirstName);
                    cmd.Parameters.AddWithValue("@SecondName", p.SecondName);
                    cmd.Parameters.AddWithValue("@LastName", p.LastName);
                    cmd.Parameters.AddWithValue("@NationalNo", p.NationalNo);
                    cmd.Parameters.AddWithValue("@CountryID", p.CountryID);
                    cmd.Parameters.AddWithValue("@BirthDate", p.BirthDate);
                    cmd.Parameters.AddWithValue("@Gender", (byte)p.Gender);
                    cmd.Parameters.AddWithValue("@Phone", p.Phone);
                    cmd.Parameters.AddWithValue("@Email", (object?)p.Email ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Address", (object?)p.Address ?? DBNull.Value);

                    SqlParameter outID = new SqlParameter("@NewPersonID", SqlDbType.Int)
                    {
                        Direction = ParameterDirection.Output
                    };
                    cmd.Parameters.Add(outID);

                    try
                    {
                        await conn.OpenAsync();
                        await cmd.ExecuteNonQueryAsync();
                        if (outID.Value != DBNull.Value)
                        {
                            newPersonID = Convert.ToInt32(outID.Value);
                        }
                    }
                    catch
                    {
                        throw;
                    }
                }
            }

            return newPersonID;
        }

        public static async Task<bool> UpdatePersonAsync(PersonDTO p)
        {
            int rowAffected= 0;

            using (SqlConnection conn = new SqlConnection(ConnectionConfig.ConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand("usp_Person_Update", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@PersonID", p.PersonID);
                    cmd.Parameters.AddWithValue("@FirstName", p.FirstName);
                    cmd.Parameters.AddWithValue("@SecondName", p.SecondName);
                    cmd.Parameters.AddWithValue("@LastName", p.LastName);
                    cmd.Parameters.AddWithValue("@NationalNo", p.NationalNo);
                    cmd.Parameters.AddWithValue("@CountryID", p.CountryID);
                    cmd.Parameters.AddWithValue("@BirthDate", p.BirthDate);
                    cmd.Parameters.AddWithValue("@Gender", (byte)p.Gender);
                    cmd.Parameters.AddWithValue("@Phone", p.Phone);
                    cmd.Parameters.AddWithValue("@Email", (object?)p.Email ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Address", (object?)p.Address ?? DBNull.Value);

                    try
                    {
                        await conn.OpenAsync();
                        rowAffected = await cmd.ExecuteNonQueryAsync();
                    }
                    catch
                    {
                        throw;
                    }
                }
            }
            return rowAffected > 0;
        }

        public static async Task<bool> DeletePersonAsync(int personID)
        {
            int rowAffected = 0;

            using (SqlConnection conn = new SqlConnection(ConnectionConfig.ConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand("usp_Person_Delete", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@PersonID", personID);

                    try
                    {
                        await conn.OpenAsync();
                        rowAffected = await cmd.ExecuteNonQueryAsync();
                    }
                    catch
                    {
                        throw;
                    }
                }
            }
            return rowAffected > 0;
        }

        public static async Task<bool> IsPersonExistByIDAsync(int personID)
        {
            using (SqlConnection conn = new SqlConnection(ConnectionConfig.ConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand("usp_Person_ExistsByID", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@PersonID", personID);

                    await conn.OpenAsync();
                    object? result = await cmd.ExecuteScalarAsync();

                    return result != null && Convert.ToBoolean(result);
                }
            }
        }

        public static async Task<bool> IsPersonExistByNationalNoAsync(string nationalNo, int? excludePersonID = null)
        {
            using (SqlConnection conn = new SqlConnection(ConnectionConfig.ConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand("usp_Person_ExistsByNationalNo", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@NationalNo", nationalNo);
                    cmd.Parameters.AddWithValue("@ExcludePersonID", (object?)excludePersonID ?? DBNull.Value);

                    await conn.OpenAsync();
                    object? result = await cmd.ExecuteScalarAsync();

                    return result != null && Convert.ToBoolean(result);
                }
            }
        }

        public static async Task<PersonDTO?> GetPersonDataByIDAsync(int personID)
        {
            PersonDTO? p = null;

            using (SqlConnection conn = new SqlConnection(ConnectionConfig.ConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand("usp_Person_GetByID", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@PersonID", personID);

                    try
                    {
                        await conn.OpenAsync();
                        using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                        {
                            int pIDOrd = reader.GetOrdinal("PersonID");
                            int pFirstNameOrd = reader.GetOrdinal("FirstName");
                            int pSecondNameOrd = reader.GetOrdinal("SecondName");
                            int pLastNameOrd = reader.GetOrdinal("LastName");
                            int pNationalNoOrd = reader.GetOrdinal("NationalNo");
                            int pCountryIDOrd = reader.GetOrdinal("CountryID");
                            int pCountryNameOrd = reader.GetOrdinal("CountryName");
                            int pBirthDateOrd = reader.GetOrdinal("BirthDate");
                            int pGenderOrd = reader.GetOrdinal("Gender");
                            int pPhoneOrd = reader.GetOrdinal("Phone");
                            int pEmailOrd = reader.GetOrdinal("Email");
                            int pAddressOrd = reader.GetOrdinal("Address");
                                
                            if (await reader.ReadAsync())
                            {
                                int countryID = reader.GetInt32(pCountryIDOrd);
                                p = new PersonDTO
                                {
                                    PersonID = reader.GetInt32(pIDOrd),
                                    FirstName = reader.GetString(pFirstNameOrd),
                                    SecondName = reader.GetString(pSecondNameOrd),
                                    LastName = reader.GetString(pLastNameOrd),
                                    NationalNo = reader.GetString(pNationalNoOrd),
                                    CountryID = countryID,
                                    Country = new CountryDTO
                                    {
                                        CountryID = countryID,
                                        CountryName = reader.GetString(pCountryNameOrd),
                                    },
                                    BirthDate = reader.GetDateTime(pBirthDateOrd),
                                    Gender = (PersonDTO.enGender)reader.GetByte(pGenderOrd),
                                    Phone = reader.GetString(pPhoneOrd),
                                    Email = reader.IsDBNull(pEmailOrd) ? null : reader.GetString(pEmailOrd),
                                    Address = reader.IsDBNull(pAddressOrd) ? null : reader.GetString(pAddressOrd),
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
            return p;
        }
    }
}