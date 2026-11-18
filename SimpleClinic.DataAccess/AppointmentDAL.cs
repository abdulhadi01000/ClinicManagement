using Microsoft.Data.SqlClient;
using SimpleClinic.DTO;

namespace SimpleClinic.DataAccess
{
    public static class AppointmentDAL
    {

        public static async Task<int> AddAppointmentAsync(AppointmentDTO a)
        {
            int newAppointmentID = -1;

            using (SqlConnection conn = new SqlConnection(ConnectionConfig.ConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand("usp_Appointment_Add", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@PatientID", a.PatientID);
                    cmd.Parameters.AddWithValue("@DoctorID", a.DoctorID);
                    cmd.Parameters.AddWithValue("@Status", a.Status);
                    cmd.Parameters.AddWithValue("@AppointmentDateTime", a.AppointmentDateTime);

                    SqlParameter outID = new SqlParameter("@NewAppointmentID", SqlDbType.Int)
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
                            newAppointmentID = Convert.ToInt32(outID.Value);
                        }
                    }
                    catch
                    {
                        throw;
                    }
                }
            }

            return newAppointmentID;
        }

        public static async Task<bool> UpdateAppointmentAsync(AppointmentDTO a)
        {
            int rowAffected = 0;

            using (SqlConnection conn = new SqlConnection(ConnectionConfig.ConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand("usp_Appointment_Update", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@AppointmentID", a.AppointmentID);
                    cmd.Parameters.AddWithValue("@PatientID", a.PatientID);
                    cmd.Parameters.AddWithValue("@DoctorID", a.DoctorID);
                    cmd.Parameters.AddWithValue("@Status", a.Status);
                    cmd.Parameters.AddWithValue("@AppointmentDateTime", a.AppointmentDateTime);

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

        public static async Task<bool> CancelAppointmentAsync(int appointmentID)
        {
            int rowAffected = 0;

            using (SqlConnection conn = new SqlConnection(ConnectionConfig.ConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand("usp_Appointment_Cancel", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@AppointmentID", appointmentID);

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

        public static async Task<AppointmentDTO?> GetAppointmentDataByIDAsync(int appointmentID)
        {
            AppointmentDTO? a = null;

            using (SqlConnection conn = new SqlConnection(ConnectionConfig.ConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand("usp_Appointment_GetByID", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@AppointmentID", appointmentID);

                    try
                    {
                        await conn.OpenAsync();
                        using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                        {
                            var ordinals = GetAppointmentOrdinals(reader);
                            if (await reader.ReadAsync())
                            {
                                a = MapReaderToAppointmentDTO(reader, ordinals);
                            }
                        }
                    }
                    catch
                    {
                        throw;
                    }
                }
            }
            return a;
        }

        public static async Task<List<AppointmentDTO>> GetFilteredAppointmentDataAsync(
            int? doctorID,
            int? patientID,
            int? status, 
            int pageSize = 10,
            int offset = 0)
        {
            List<AppointmentDTO> appointmentList = new List<AppointmentDTO>();

            using (SqlConnection conn = new SqlConnection(ConnectionConfig.ConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand("usp_Appointment_GetFiltered", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.Add("@DoctorID", SqlDbType.Int).Value = (object?)doctorID ?? DBNull.Value;
                    cmd.Parameters.Add("@PatientID", SqlDbType.Int).Value = (object?)patientID ?? DBNull.Value;
                    cmd.Parameters.Add("@Status", SqlDbType.Int).Value = (object?)status ?? DBNull.Value;
                    cmd.Parameters.Add("@PageSize", SqlDbType.Int).Value = pageSize;
                    cmd.Parameters.Add("@Offset", SqlDbType.Int).Value = offset;

                    try
                    {
                        await conn.OpenAsync();
                        using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                        {
                            var ordinals = GetAppointmentOrdinals(reader);
                            while (await reader.ReadAsync())
                            {
                                appointmentList.Add(MapReaderToAppointmentDTO(reader, ordinals));
                            }
                        }
                    }
                    catch
                    {
                        throw;
                    }
                }
            }
            return appointmentList;
        }

        public static async Task<bool> IsAppointmentExistByIDAsync(int appointmentID)
        {
            using(SqlConnection conn = new SqlConnection(ConnectionConfig.ConnectionString))
            using(SqlCommand cmd = new SqlCommand("usp_Appointment_ExistsByID",conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@AppointmentID", appointmentID);

                await conn.OpenAsync();
                object? result = await cmd.ExecuteScalarAsync();

                return result != null && result != DBNull.Value && Convert.ToBoolean(result);
            }
        }

        public static async Task<bool> IsAppointmentExistByFilterAsync(int? doctorID, int? patientID)
        {
            if (doctorID is null && patientID is null)
                return false;

            using (SqlConnection conn = new SqlConnection(ConnectionConfig.ConnectionString))
            using (SqlCommand cmd = new SqlCommand("usp_Appointment_ExistsByFilter", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@DoctorID", SqlDbType.Int).Value = (object?)doctorID ?? DBNull.Value;
                cmd.Parameters.Add("@PatientID", SqlDbType.Int).Value = (object?)patientID ?? DBNull.Value;

                await conn.OpenAsync();
                object? result = await cmd.ExecuteScalarAsync();

                return result != null && result != DBNull.Value && Convert.ToBoolean(result);
            }
        }

        #region Helper Methods for Mapping & Ordinals

        private class AppointmentOrdinals
        {
            public int AppointmentID { get; set; }
            public int Status { get; set; }
            public int AppointmentDateTime { get; set; }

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

        private static AppointmentOrdinals GetAppointmentOrdinals(SqlDataReader reader)
        {
            return new AppointmentOrdinals
            {
                AppointmentID = reader.GetOrdinal("AppointmentID"),
                Status = reader.GetOrdinal("Status"),
                AppointmentDateTime = reader.GetOrdinal("AppointmentDateTime"),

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

        private static AppointmentDTO MapReaderToAppointmentDTO(SqlDataReader reader, AppointmentOrdinals ord)
        {
            int docCountryID = reader.GetInt32(ord.DoctorCountryID);
            int docSpec = reader.GetInt32(ord.SpecializationID);
            int patCountryID = reader.GetInt32(ord.PatientCountryID);

            return new AppointmentDTO
            {
                AppointmentID = reader.GetInt32(ord.AppointmentID),
                DoctorID = reader.GetInt32(ord.DoctorID),
                PatientID = reader.GetInt32(ord.PatientID),
                AppointmentDateTime = reader.GetDateTime(ord.AppointmentDateTime),
                Status = (AppointmentDTO.enStatus)reader.GetInt32(ord.Status),

                Doctor = new DoctorDTO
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
                },

                Patient = new PatientDTO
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
                }
            };
        }
        #endregion
    }
}