using Microsoft.Data.SqlClient;
using SimpleClinic.DTO;
using System;
using System.Data;
using System.Diagnostics.Metrics;
using System.Net;

namespace SimpleClinic.DataAccess
{
    public static class DoctorDAL
    {
        public static async Task<int> AddDoctorAsync(DoctorDTO d)
        {
            int newDoctorID = -1;

            using (SqlConnection conn = new SqlConnection(ConnectionConfig.ConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand("usp_Doctor_Add", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@PersonID", d.PersonID);
                    cmd.Parameters.AddWithValue("@IsActive", d.IsActive);
                    cmd.Parameters.AddWithValue("@SpecializationID", d.SpecializationID);


                    SqlParameter outID = new SqlParameter("@NewDoctorID", SqlDbType.Int)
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
                            newDoctorID = Convert.ToInt32(outID.Value);
                        }
                    }
                    catch
                    {
                        throw;
                    }
                }
            }

            return newDoctorID;
        }

        public static async Task<bool> UpdateDoctorAsync(DoctorDTO d)
        {
            int rowAffected = 0;

            using (SqlConnection conn = new SqlConnection(ConnectionConfig.ConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand("usp_Doctor_Update", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@DoctorID", d.DoctorID);
                    cmd.Parameters.AddWithValue("@IsActive", d.IsActive);
                    cmd.Parameters.AddWithValue("@SpecializationID", d.SpecializationID);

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

        public static async Task<bool> DeleteDoctorAsync(int doctorID)
        {
            int rowAffected = 0;

            using (SqlConnection conn = new SqlConnection(ConnectionConfig.ConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand("usp_Doctor_Delete", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@DoctorID", doctorID);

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

        public static async Task<DoctorDTO?> GetDoctorDataByIDAsync(int doctorID)
        {
            DoctorDTO? d = null;

            using (SqlConnection conn = new SqlConnection(ConnectionConfig.ConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand("usp_Doctor_GetByID", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@DoctorID", doctorID);

                    try
                    {
                        await conn.OpenAsync();
                        using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                        {
                            var ordinals = GetDoctorOrdinals(reader);

                            if (await reader.ReadAsync())
                            {
                                MapReaderToDoctorDTO(reader, ordinals);
                            }
                        }
                    }
                    catch
                    {
                        throw;
                    }
                }
            }
            return d;
        }

        public static async Task<List<DoctorDTO>> GetAllDoctorDataAsync(bool? isActive, int pageSize = 10, int offset = 0)
        {
            List<DoctorDTO> doctorList = new List<DoctorDTO>();

            using (SqlConnection conn = new SqlConnection(ConnectionConfig.ConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand("usp_Doctor_GetAll", conn))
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
                            var ordinals = GetDoctorOrdinals(reader);

                            while (await reader.ReadAsync())
                            {
                                doctorList.Add(MapReaderToDoctorDTO(reader, ordinals));
                            }
                        }
                    }
                    catch
                    {
                        throw;
                    }
                }
            }
            return doctorList;
        }


        #region Helper Methods for Mapping & Ordinals


        private class DoctorOrdinals
        {
            public int DoctorID { get; set; }
            public int DoctorIsActive { get; set; }
            public int SpecializationID { get; set; }
            public int SpecializationName { get; set; }
            public int DoctorPersonID { get; set; }
            public int DoctorFirstName { get; set; }
            public int DoctorSecondName { get; set; }
            public int DoctorLastName { get; set; }
            public int DoctorNationalNo { get; set; }
            public int DoctorBirthDate { get; set; }
            public int DoctorGender { get; set; }
            public int DoctorPhone { get; set; }
            public int DoctorEmail { get; set; }
            public int DoctorAddress { get; set; }
            public int DoctorCountryID { get; set; }
            public int DoctorCountryName { get; set; }
        }

        private static DoctorOrdinals GetDoctorOrdinals(SqlDataReader reader)
        {
            return new DoctorOrdinals
            {
                DoctorID = reader.GetOrdinal("DoctorID"),
                DoctorIsActive = reader.GetOrdinal("DoctorIsActive"),
                SpecializationID = reader.GetOrdinal("SpecializationID"),
                SpecializationName = reader.GetOrdinal("SpecializationName"),
                DoctorPersonID = reader.GetOrdinal("DoctorPersonID"),
                DoctorFirstName = reader.GetOrdinal("DoctorFirstName"),
                DoctorSecondName = reader.GetOrdinal("DoctorSecondName"),
                DoctorLastName = reader.GetOrdinal("DoctorLastName"),
                DoctorNationalNo = reader.GetOrdinal("DoctorNationalNo"),
                DoctorBirthDate = reader.GetOrdinal("DoctorBirthDate"),
                DoctorGender = reader.GetOrdinal("DoctorGender"),
                DoctorPhone = reader.GetOrdinal("DoctorPhone"),
                DoctorEmail = reader.GetOrdinal("DoctorEmail"),
                DoctorAddress = reader.GetOrdinal("DoctorAddress"),
                DoctorCountryID = reader.GetOrdinal("DoctorCountryID"),
                DoctorCountryName = reader.GetOrdinal("DoctorCountryName"),
            };
        }

        private static DoctorDTO MapReaderToDoctorDTO(SqlDataReader reader, DoctorOrdinals ord)
        {
            int docCountryID = reader.GetInt32(ord.DoctorCountryID);
            int docSpec = reader.GetInt32(ord.SpecializationID);

            return new DoctorDTO 
            {
                DoctorID = reader.GetInt32(ord.DoctorID),
                PersonID = reader.GetInt32(ord.DoctorPersonID),
                FirstName = reader.GetString(ord.DoctorFirstName),
                SecondName = reader.GetString(ord.DoctorSecondName),
                LastName = reader.GetString(ord.DoctorLastName),
                NationalNo = reader.GetString(ord.DoctorNationalNo),
                CountryID = docCountryID,
                Country = new CountryDTO
                {
                    CountryID = docCountryID,
                    CountryName = reader.GetString(ord.DoctorCountryName)
                },
                BirthDate = reader.GetDateTime(ord.DoctorBirthDate),
                Gender = (PersonDTO.enGender)reader.GetByte(ord.DoctorGender),
                Phone = reader.GetString(ord.DoctorPhone),
                Email = reader.IsDBNull(ord.DoctorEmail) ? null : reader.GetString(ord.DoctorEmail),
                Address = reader.IsDBNull(ord.DoctorAddress) ? null : reader.GetString(ord.DoctorAddress),
                IsActive = reader.GetBoolean(ord.DoctorIsActive),
                SpecializationID = docSpec,
                Specialization = new SpecializationDTO
                {
                    SpecializationID = docSpec,
                    SpecializationName = reader.GetString(ord.SpecializationName)
                }
            };
        }
        #endregion
    }
}