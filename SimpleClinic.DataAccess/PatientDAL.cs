using Microsoft.Data.SqlClient;
using System;
using System.Data;
using SimpleClinic.DTO;

namespace SimpleClinic.DataAccess
{
    public static class PatientDAL
    {
        public static async Task<int> AddPatientAsync(PatientDTO p)
        {
            int newPatientID = -1;

            using (SqlConnection conn = new SqlConnection(ConnectionConfig.ConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand("usp_Patient_Add", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@PersonID", p.PersonID);
                    cmd.Parameters.AddWithValue("@IsActive", p.IsActive);

                    SqlParameter outID = new SqlParameter("@NewPatientID", SqlDbType.Int)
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
                            newPatientID = Convert.ToInt32(outID.Value);
                        }
                    }
                    catch
                    {
                        throw;
                    }
                }
            }

            return newPatientID;
        }

        public static async Task<bool> UpdatePatientAsync(PatientDTO p)
        {
            int rowAffected = 0;

            using (SqlConnection conn = new SqlConnection(ConnectionConfig.ConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand("usp_Patient_Update", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@PatientID", p.PatientID);
                    cmd.Parameters.AddWithValue("@IsActive", p.IsActive);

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

        public static async Task<bool> DeletePatientAsync(int patientID)
        {
            int rowAffected = 0;

            using (SqlConnection conn = new SqlConnection(ConnectionConfig.ConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand("usp_Patient_Delete", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@patientID", patientID);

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

        public static async Task<PatientDTO?> GetPatientDataByIDAsync(int patientID)
        {
            PatientDTO? p = null;

            using (SqlConnection conn = new SqlConnection(ConnectionConfig.ConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand("usp_Patient_GetByID", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@PatientID", patientID);

                    try
                    {
                        await conn.OpenAsync();
                        using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                        {
                            //Patient Data
                            int patientIDOrd = reader.GetOrdinal("PatientID");
                            int pIsActiveOrd = reader.GetOrdinal("PatientIsActive");

                            //Person Data
                            int personIDOrd = reader.GetOrdinal("PatientPersonID");
                            int pFirstNameOrd = reader.GetOrdinal("PatientFirstName");
                            int pSecondNameOrd = reader.GetOrdinal("PatientSecondName");
                            int pLastNameOrd = reader.GetOrdinal("PatientLastName");
                            int pNationalNoOrd = reader.GetOrdinal("PatientNationalNo");
                            int pBirthDateOrd = reader.GetOrdinal("PatientBirthDate");
                            int pGenderOrd = reader.GetOrdinal("PatientGender");
                            int pPhoneOrd = reader.GetOrdinal("PatientPhone");
                            int pEmailOrd = reader.GetOrdinal("PatientEmail");
                            int pAddressOrd = reader.GetOrdinal("PatientAddress");
                            int pCountryIDOrd = reader.GetOrdinal("PatientCountryID");
                            int pCountryNameOrd = reader.GetOrdinal("PatientCountryName");

                            if (await reader.ReadAsync())
                            {
                                int countryID = reader.GetInt32(pCountryIDOrd);
                                p = new PatientDTO
                                {
                                    PatientID = reader.GetInt32(patientIDOrd),
                                    PersonID = reader.GetInt32(personIDOrd),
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
                                    IsActive = reader.GetBoolean(pIsActiveOrd)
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

        public static async Task<List<PatientDTO>> GetAllPatientDataAsync(int pageSize = 10,int offset = 0)
        {
            List<PatientDTO> patientList = new List<PatientDTO>();

            using (SqlConnection conn = new SqlConnection(ConnectionConfig.ConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand("usp_Patient_GetAll", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@PageSize", pageSize);
                    cmd.Parameters.AddWithValue("@Offset", offset);

                    try
                    {
                        await conn.OpenAsync();
                        using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                        {
                            //Patient Data
                            int patientIDOrd = reader.GetOrdinal("PatientID");
                            int pIsActiveOrd = reader.GetOrdinal("PatientIsActive");

                            //Person Data
                            int personIDOrd = reader.GetOrdinal("PatientPersonID");
                            int pFirstNameOrd = reader.GetOrdinal("PatientFirstName");
                            int pSecondNameOrd = reader.GetOrdinal("PatientSecondName");
                            int pLastNameOrd = reader.GetOrdinal("PatientLastName");
                            int pNationalNoOrd = reader.GetOrdinal("PatientNationalNo");
                            int pBirthDateOrd = reader.GetOrdinal("PatientBirthDate");
                            int pGenderOrd = reader.GetOrdinal("PatientGender");
                            int pPhoneOrd = reader.GetOrdinal("PatientPhone");
                            int pEmailOrd = reader.GetOrdinal("PatientEmail");
                            int pAddressOrd = reader.GetOrdinal("PatientAddress");
                            int pCountryIDOrd = reader.GetOrdinal("PatientCountryID");
                            int pCountryNameOrd = reader.GetOrdinal("PatientCountryName");

                            while (await reader.ReadAsync())
                            {
                                int countryID = reader.GetInt32(pCountryIDOrd);
                                patientList.Add(new PatientDTO
                                {
                                    PatientID = reader.GetInt32(patientIDOrd),
                                    PersonID = reader.GetInt32(personIDOrd),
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
                                    IsActive = reader.GetBoolean(pIsActiveOrd)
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
            return patientList;
        }
    }
}