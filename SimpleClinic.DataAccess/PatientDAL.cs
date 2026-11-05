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
                            var ordinals = GetPatientOrdinals(reader);

                            if (await reader.ReadAsync())
                            {
                                p = MapReaderToPatientDTO(reader, ordinals);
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

        public static async Task<List<PatientDTO>> GetAllPatientDataAsync(bool? isActive, int pageSize = 10,int offset = 0)
        {
            List<PatientDTO> patientList = new List<PatientDTO>();

            using (SqlConnection conn = new SqlConnection(ConnectionConfig.ConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand("usp_Patient_GetAll", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.Add(new SqlParameter("@IsActive", SqlDbType.Bit)
                    {
                        Value = isActive.HasValue ? isActive.Value : DBNull.Value
                    });

                    cmd.Parameters.AddWithValue("@PageSize", pageSize);
                    cmd.Parameters.AddWithValue("@Offset", offset);

                    try
                    {
                        await conn.OpenAsync();
                        using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                        {
                            var ordinals = GetPatientOrdinals(reader);

                            while (await reader.ReadAsync())
                            {
                                patientList.Add(MapReaderToPatientDTO(reader, ordinals));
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

        #region Helper Methods for Mapping & Ordinals

        private class PatientOrdinals
        {
            public int PatientID { get; set; }
            public int PatientIsActive { get; set; }
            public int PatientPersonID { get; set; }
            public int PatientFirstName { get; set; }
            public int PatientSecondName { get; set; }
            public int PatientLastName { get; set; }
            public int PatientNationalNo { get; set; }
            public int PatientBirthDate { get; set; }
            public int PatientGender { get; set; }
            public int PatientPhone { get; set; }
            public int PatientEmail { get; set; }
            public int PatientAddress { get; set; }
            public int PatientCountryID { get; set; }
            public int PatientCountryName { get; set; }
        }

        private static PatientOrdinals GetPatientOrdinals(SqlDataReader reader)
        {
            return new PatientOrdinals
            {
                PatientID = reader.GetOrdinal("PatientID"),
                PatientIsActive = reader.GetOrdinal("PatientIsActive"),
                PatientPersonID = reader.GetOrdinal("PatientPersonID"),
                PatientFirstName = reader.GetOrdinal("PatientFirstName"),
                PatientSecondName = reader.GetOrdinal("PatientSecondName"),
                PatientLastName = reader.GetOrdinal("PatientLastName"),
                PatientNationalNo = reader.GetOrdinal("PatientNationalNo"),
                PatientBirthDate = reader.GetOrdinal("PatientBirthDate"),
                PatientGender = reader.GetOrdinal("PatientGender"),
                PatientPhone = reader.GetOrdinal("PatientPhone"),
                PatientEmail = reader.GetOrdinal("PatientEmail"),
                PatientAddress = reader.GetOrdinal("PatientAddress"),
                PatientCountryID = reader.GetOrdinal("PatientCountryID"),
                PatientCountryName = reader.GetOrdinal("PatientCountryName")
            };
        }

        private static PatientDTO MapReaderToPatientDTO(SqlDataReader reader, PatientOrdinals ord)
        {
            int patCountryID = reader.GetInt32(ord.PatientCountryID);

            return new PatientDTO
            {
                PatientID = reader.GetInt32(ord.PatientID),
                PersonID = reader.GetInt32(ord.PatientPersonID),
                FirstName = reader.GetString(ord.PatientFirstName),
                SecondName = reader.GetString(ord.PatientSecondName),
                LastName = reader.GetString(ord.PatientLastName),
                NationalNo = reader.GetString(ord.PatientNationalNo),
                CountryID = patCountryID,
                Country = new CountryDTO
                {
                    CountryID = patCountryID,
                    CountryName = reader.GetString(ord.PatientCountryName)
                },
                BirthDate = reader.GetDateTime(ord.PatientBirthDate),
                Gender = (PersonDTO.enGender)reader.GetByte(ord.PatientGender),
                Phone = reader.GetString(ord.PatientPhone),
                Email = reader.IsDBNull(ord.PatientEmail) ? null : reader.GetString(ord.PatientEmail),
                Address = reader.IsDBNull(ord.PatientAddress) ? null : reader.GetString(ord.PatientAddress),
                IsActive = reader.GetBoolean(ord.PatientIsActive)
            };
        }
        #endregion
    }
}