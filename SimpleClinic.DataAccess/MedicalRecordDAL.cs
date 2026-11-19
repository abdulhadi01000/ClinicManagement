using Microsoft.Data.SqlClient;
using SimpleClinic.DTO;

namespace SimpleClinic.DataAccess
{
    public static class MedicalRecordDAL
    {
        public static async Task<int> AddMedicalRecordAsync(MedicalRecordDTO record)
        {
            int newMedicalRecordID = -1;

            using (SqlConnection conn = new SqlConnection(ConnectionConfig.ConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand("usp_MedicalRecord_Add", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@AppointmentID", record.AppointmentID);
                    cmd.Parameters.AddWithValue("@Description", (object?)record.Description ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Diagnosis", (object?)record.Diagnosis ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Notes", (object?)record.Notes ?? DBNull.Value);

                    SqlParameter outID = new SqlParameter("@NewMedicalRecordID", SqlDbType.Int)
                    {
                        Direction = ParameterDirection.Output
                    };
                    cmd.Parameters.Add(outID);

                    await conn.OpenAsync();
                    await cmd.ExecuteNonQueryAsync();

                    if (outID.Value != DBNull.Value)
                    {
                        newMedicalRecordID = Convert.ToInt32(outID.Value);
                    }
                }
            }
            return newMedicalRecordID;
        }

        public static async Task<bool> UpdateMedicalRecordAsync(MedicalRecordDTO record)
        {
            int rowsAffected = 0;

            using (SqlConnection conn = new SqlConnection(ConnectionConfig.ConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand("usp_MedicalRecord_Update", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@MedicalRecordID", record.MedicalRecordID);
                    cmd.Parameters.AddWithValue("@AppointmentID", record.AppointmentID);
                    cmd.Parameters.AddWithValue("@Description", (object?)record.Description ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Diagnosis", (object?)record.Diagnosis ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Notes", (object?)record.Notes ?? DBNull.Value);

                    await conn.OpenAsync();
                    rowsAffected = await cmd.ExecuteNonQueryAsync();
                }
            }
            return rowsAffected > 0;
        }

        public static async Task<MedicalRecordDTO?> GetMedicalRecordByIDAsync(int medicalRecordID)
        {
            MedicalRecordDTO? record = null;

            using (SqlConnection conn = new SqlConnection(ConnectionConfig.ConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand("usp_MedicalRecord_GetByID", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@MedicalRecordID", SqlDbType.Int).Value = medicalRecordID;

                    await conn.OpenAsync();
                    using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            var ordinals = GetMedicalRecordOrdinals(reader);
                            record = MapReaderToMedicalRecordDTO(reader, ordinals);
                        }
                    }
                }
            }
            return record;
        }

        public static async Task<MedicalRecordDTO?> GetMedicalRecordByAppointmentIDAsync(int appointmentID)
        {
            MedicalRecordDTO? record = null;

            using (SqlConnection conn = new SqlConnection(ConnectionConfig.ConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand("usp_MedicalRecord_GetByAppointmentID", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@AppointmentID", SqlDbType.Int).Value = appointmentID;
                    await conn.OpenAsync();
                    using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            var ordinals = GetMedicalRecordOrdinals(reader);
                            record = MapReaderToMedicalRecordDTO(reader, ordinals);
                        }
                    }
                }
            }
            return record;
        }

        public static async Task<bool> IsMedicalRecordExistByIDAsync(int medicalRecordID)
        {
            using (SqlConnection conn = new SqlConnection(ConnectionConfig.ConnectionString))
            using (SqlCommand cmd = new SqlCommand("usp_MedicalRecord_ExistsByID", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@MedicalRecordID", SqlDbType.Int).Value = medicalRecordID;

                await conn.OpenAsync();
                object? result = await cmd.ExecuteScalarAsync();

                return result != null && result != DBNull.Value && Convert.ToBoolean(result);
            }
        }

        public static async Task<bool> IsMedicalRecordExistByAppointmentIDAsync(int appointmentID)
        {
            using (SqlConnection conn = new SqlConnection(ConnectionConfig.ConnectionString))
            using (SqlCommand cmd = new SqlCommand("usp_MedicalRecord_ExistsByAppointmentID", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@AppointmentID", SqlDbType.Int).Value = appointmentID;

                await conn.OpenAsync();
                object? result = await cmd.ExecuteScalarAsync();

                return result != null && result != DBNull.Value && Convert.ToBoolean(result);
            }
        }

        public static async Task<List<MedicalRecordDTO>> GetAllMedicalRecordsAsync(int pageSize = 10, int offset = 0)
        {
            List<MedicalRecordDTO> recordList = new List<MedicalRecordDTO>();

            using (SqlConnection conn = new SqlConnection(ConnectionConfig.ConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand("usp_MedicalRecord_GetAll", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@PageSize", pageSize);
                    cmd.Parameters.AddWithValue("@Offset", offset);

                    await conn.OpenAsync();
                    using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                    {
                        var ordinals = GetMedicalRecordOrdinals(reader);

                        while (await reader.ReadAsync())
                        {
                            recordList.Add(MapReaderToMedicalRecordDTO(reader, ordinals));
                        }
                    }
                }
            }
            return recordList;
        }

        #region Helper Methods for Mapping & Ordinals

        private class MedicalRecordOrdinals
        {
            //MedicalRecord Data
            public int MedicalRecordID { get; set; }
            public int Description { get; set; }
            public int Diagnosis { get; set; }
            public int Notes { get; set; }

            // Appointment Data
            public int AppointmentID { get; set; }
            public int AppointmentStatus { get; set; }
            public int AppointmentDateTime { get; set; }

            // Doctor Data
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

            // Patient Data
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

        private static MedicalRecordOrdinals GetMedicalRecordOrdinals(SqlDataReader reader)
        {
            return new MedicalRecordOrdinals
            {
                MedicalRecordID = reader.GetOrdinal("MedicalRecordID"),
                Description = reader.GetOrdinal("Description"),
                Diagnosis = reader.GetOrdinal("Diagnosis"),
                Notes = reader.GetOrdinal("Notes"),

                // التعديل هنا: "Status" بدلاً من "AppointmentStatus"
                AppointmentID = reader.GetOrdinal("AppointmentID"),
                AppointmentStatus = reader.GetOrdinal("Status"),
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
        private static MedicalRecordDTO MapReaderToMedicalRecordDTO(SqlDataReader reader, MedicalRecordOrdinals ord)
        {
            int appointmentID = reader.GetInt32(ord.AppointmentID);
            int doctorID = reader.GetInt32(ord.DoctorID);
            int docCountryID = reader.GetInt32(ord.DoctorCountryID);
            int specializationID = reader.GetInt32(ord.SpecializationID);
            int patientID = reader.GetInt32(ord.PatientID);
            int patCountryID = reader.GetInt32(ord.PatientCountryID);

            return new MedicalRecordDTO
            {
                MedicalRecordID = reader.GetInt32(ord.MedicalRecordID),
                Description = reader.IsDBNull(ord.Description) ? null : reader.GetString(ord.Description),
                Diagnosis = reader.IsDBNull(ord.Diagnosis) ? null : reader.GetString(ord.Diagnosis),
                Notes = reader.IsDBNull(ord.Notes) ? null : reader.GetString(ord.Notes),

                AppointmentID = appointmentID,
                Appointment = new AppointmentDTO
                {
                    AppointmentID = appointmentID,
                    AppointmentDateTime = reader.GetDateTime(ord.AppointmentDateTime),
                    Status = (AppointmentDTO.enStatus)reader.GetInt32(ord.AppointmentStatus),
                    DoctorID = doctorID,
                    Doctor = new DoctorDTO
                    {
                        DoctorID = doctorID,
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
                        SpecializationID = specializationID,
                        Specialization = new SpecializationDTO
                        {
                            SpecializationID = specializationID,
                            SpecializationName = reader.GetString(ord.SpecializationName)
                        }
                    },


                    PatientID = patientID,
                    Patient = new PatientDTO
                    {
                        PatientID = patientID,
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
                }
            };
        }

        #endregion
    }
}