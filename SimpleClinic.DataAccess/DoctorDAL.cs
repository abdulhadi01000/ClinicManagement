using Microsoft.Data.SqlClient;
using SimpleClinic.DTO;
using System;
using System.Data;
using System.Diagnostics.Metrics;
using System.Net;

namespace SimpleClinic.DataAccess
{
    internal class DoctorDAL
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
                            //Doctor Data
                            int doctorIDOrd = reader.GetOrdinal("DoctorID");
                            int dIsActiveOrd = reader.GetOrdinal("DoctorIsActive");

                            //Specialization Data
                            int dSpecializationIDOrd = reader.GetOrdinal("SpecializationID");
                            int dSpecializationNameOrd = reader.GetOrdinal("SpecializationName");

                            //Person Data
                            int personIDOrd = reader.GetOrdinal("DoctorPersonID");
                            int pFirstNameOrd = reader.GetOrdinal("DoctorFirstName");
                            int pSecondNameOrd = reader.GetOrdinal("DoctorSecondName");
                            int pLastNameOrd = reader.GetOrdinal("DoctorLastName");
                            int pNationalNoOrd = reader.GetOrdinal("DoctorNationalNo");
                            int pBirthDateOrd = reader.GetOrdinal("DoctorBirthDate");
                            int pGenderOrd = reader.GetOrdinal("DoctorGender");
                            int pPhoneOrd = reader.GetOrdinal("DoctorPhone");
                            int pEmailOrd = reader.GetOrdinal("DoctorEmail");
                            int pAddressOrd = reader.GetOrdinal("DoctorAddress");

                            //Country Data
                            int pCountryIDOrd = reader.GetOrdinal("DoctorCountryID");
                            int pCountryNameOrd = reader.GetOrdinal("DoctorCountryName");

                            if (await reader.ReadAsync())
                            {
                                int countryID = reader.GetInt32(pCountryIDOrd);
                                int specializationID = reader.GetInt32(dSpecializationIDOrd);
                                d = new DoctorDTO
                                {
                                    DoctorID = reader.GetInt32(doctorIDOrd),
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
                                    IsActive = reader.GetBoolean(dIsActiveOrd),
                                    SpecializationID = specializationID,
                                    Specialization = new SpecializationDTO
                                    {
                                        SpecializationID = specializationID,
                                        SpecializationName = reader.GetString(dSpecializationNameOrd)
                                    }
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
                    cmd.Parameters.AddWithValue("@IsActive", isActive);
                    cmd.Parameters.AddWithValue("@PageSize", pageSize);
                    cmd.Parameters.AddWithValue("@Offset", offset);

                    try
                    {
                        await conn.OpenAsync();
                        using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                        {
                            //Doctor Data
                            int doctorIDOrd = reader.GetOrdinal("DoctorID");
                            int dIsActiveOrd = reader.GetOrdinal("DoctorIsActive");

                            //Specialization Data
                            int dSpecializationIDOrd = reader.GetOrdinal("SpecializationID");
                            int dSpecializationNameOrd = reader.GetOrdinal("SpecializationName");

                            //Person Data
                            int personIDOrd = reader.GetOrdinal("DoctorPersonID");
                            int pFirstNameOrd = reader.GetOrdinal("DoctorFirstName");
                            int pSecondNameOrd = reader.GetOrdinal("DoctorSecondName");
                            int pLastNameOrd = reader.GetOrdinal("DoctorLastName");
                            int pNationalNoOrd = reader.GetOrdinal("DoctorNationalNo");
                            int pBirthDateOrd = reader.GetOrdinal("DoctorBirthDate");
                            int pGenderOrd = reader.GetOrdinal("DoctorGender");
                            int pPhoneOrd = reader.GetOrdinal("DoctorPhone");
                            int pEmailOrd = reader.GetOrdinal("DoctorEmail");
                            int pAddressOrd = reader.GetOrdinal("DoctorAddress");

                            //Country Data
                            int pCountryIDOrd = reader.GetOrdinal("DoctorCountryID");
                            int pCountryNameOrd = reader.GetOrdinal("DoctorCountryName");

                            while (await reader.ReadAsync())
                            {
                                int countryID = reader.GetInt32(pCountryIDOrd);
                                int specializationID = reader.GetInt32(dSpecializationIDOrd);

                                doctorList.Add(new DoctorDTO
                                {
                                    DoctorID = reader.GetInt32(doctorIDOrd),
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
                                    IsActive = reader.GetBoolean(dIsActiveOrd),
                                    SpecializationID = specializationID,
                                    Specialization = new SpecializationDTO
                                    {
                                        SpecializationID = specializationID,
                                        SpecializationName = reader.GetString(dSpecializationNameOrd)
                                    }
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
            return doctorList;
        }
    }
}