using Microsoft.Data.SqlClient;
using ClinicManagement.DataAccess.Interfaces;
using ClinicManagement.DTO;

namespace ClinicManagement.DataAccess
{
    internal class MedicalRecordDAL(string? connectionString = null) : IMedicalRecordDAL
    {
        private readonly string _connectionString = connectionString ?? ConnectionConfig.ConnectionString;

        public async Task<MedicalRecordDTO?> GetByIDAsync(int medicalRecordID, CancellationToken cancellationToken = default)
        {
            await using SqlConnection conn = new(_connectionString);
            await using SqlCommand cmd = new("usp_MedicalRecord_GetByID", conn)
            {
                CommandType = CommandType.StoredProcedure
            };
            cmd.Parameters.Add("@MedicalRecordID", SqlDbType.Int).Value = medicalRecordID;

            await conn.OpenAsync(cancellationToken);
            await using SqlDataReader reader = await cmd.ExecuteReaderAsync(
                CommandBehavior.SingleRow | CommandBehavior.SequentialAccess,
                cancellationToken);

            if (await reader.ReadAsync(cancellationToken))
            {
                MedicalRecordOrdinals ord = GetMedicalRecordOrdinals(reader);
                return MapReaderToMedicalRecordDTO(reader, ord);
            }

            return null;
        }
        
        public async Task<MedicalRecordDTO?> GetByAppointmentIDAsync(int appointmentID, CancellationToken cancellationToken = default)
        {
            await using SqlConnection conn = new(_connectionString);
            await using SqlCommand cmd = new("usp_MedicalRecord_GetByAppointmentID", conn)
            {
                CommandType = CommandType.StoredProcedure
            };
            cmd.Parameters.Add("@AppointmentID", SqlDbType.Int).Value = appointmentID;

            await conn.OpenAsync(cancellationToken);
            await using SqlDataReader reader = await cmd.ExecuteReaderAsync(
                CommandBehavior.SingleRow | CommandBehavior.SequentialAccess,
                cancellationToken);

            if (await reader.ReadAsync(cancellationToken))
            {
                MedicalRecordOrdinals ord = GetMedicalRecordOrdinals(reader);
                return MapReaderToMedicalRecordDTO(reader, ord);
            }

            return null;
        }

        public async Task<List<MedicalRecordDTO>> GetAllAsync(int pageSize = 10, int offset = 0, CancellationToken cancellationToken = default)
        {
            List<MedicalRecordDTO> recordList = new(pageSize > 0 ? pageSize : 10);

            await using SqlConnection conn = new(_connectionString);
            await using SqlCommand cmd = new("usp_MedicalRecord_GetAll", conn)
            {
                CommandType = CommandType.StoredProcedure
            };
            cmd.Parameters.Add("@PageSize", SqlDbType.Int).Value = pageSize;
            cmd.Parameters.Add("@Offset", SqlDbType.Int).Value = offset;

            await conn.OpenAsync(cancellationToken);
            await using SqlDataReader reader = await cmd.ExecuteReaderAsync(
                CommandBehavior.SequentialAccess,
                cancellationToken);

            MedicalRecordOrdinals ord = GetMedicalRecordOrdinals(reader);
            while (await reader.ReadAsync(cancellationToken))
            {
                recordList.Add(MapReaderToMedicalRecordDTO(reader, ord));
            }

            return recordList;
        }


        public async Task<int?> AddAsync(MedicalRecordDTO record, CancellationToken cancellationToken = default)
        {
            await using SqlConnection conn = new(_connectionString);
            await using SqlCommand cmd = new("usp_MedicalRecord_Add", conn)
            {
                CommandType = CommandType.StoredProcedure
            };

            AddMedicalRecordParameters(cmd, record);

            SqlParameter outID = new("@NewMedicalRecordID", SqlDbType.Int)
            {
                Direction = ParameterDirection.Output
            };
            cmd.Parameters.Add(outID);

            await conn.OpenAsync(cancellationToken);
            await cmd.ExecuteNonQueryAsync(cancellationToken);

            return outID.Value != DBNull.Value ? Convert.ToInt32(outID.Value) : null;
        }

        public async Task<bool> UpdateAsync(MedicalRecordDTO record, CancellationToken cancellationToken = default)
        {
            await using SqlConnection conn = new(_connectionString);
            await using SqlCommand cmd = new("usp_MedicalRecord_Update", conn)
            {
                CommandType = CommandType.StoredProcedure
            };

            cmd.Parameters.Add("@MedicalRecordID", SqlDbType.Int).Value = record.MedicalRecordID;
            AddMedicalRecordParameters(cmd, record);

            await conn.OpenAsync(cancellationToken);
            int rowsAffected = await cmd.ExecuteNonQueryAsync(cancellationToken);

            return rowsAffected > 0;
        }

        public async Task<bool> ExistsByIDAsync(int medicalRecordID, CancellationToken cancellationToken = default)
        {
            await using SqlConnection conn = new(_connectionString);
            await using SqlCommand cmd = new("usp_MedicalRecord_ExistsByID", conn)
            {
                CommandType = CommandType.StoredProcedure
            };
            cmd.Parameters.Add("@MedicalRecordID", SqlDbType.Int).Value = medicalRecordID;

            await conn.OpenAsync(cancellationToken);
            object? result = await cmd.ExecuteScalarAsync(cancellationToken);

            return result != null && result != DBNull.Value && Convert.ToBoolean(result);
        }

        public async Task<bool> ExistsByAppointmentIDAsync(int appointmentID, CancellationToken cancellationToken = default)
        {
            await using SqlConnection conn = new(_connectionString);
            await using SqlCommand cmd = new("usp_MedicalRecord_ExistsByAppointmentID", conn)
            {
                CommandType = CommandType.StoredProcedure
            };
            cmd.Parameters.Add("@AppointmentID", SqlDbType.Int).Value = appointmentID;

            await conn.OpenAsync(cancellationToken);
            object? result = await cmd.ExecuteScalarAsync(cancellationToken);

            return result != null && result != DBNull.Value && Convert.ToBoolean(result);
        }


        #region Helper Methods for Mapping & Ordinals

        private static void AddMedicalRecordParameters(SqlCommand cmd, MedicalRecordDTO record)
        {
            cmd.Parameters.Add("@AppointmentID", SqlDbType.Int).Value = record.AppointmentID;
            cmd.Parameters.Add("@Description", SqlDbType.NVarChar, MedicalRecordDTO.MaxDescriptionLength).Value = (object?)record.Description ?? DBNull.Value;
            cmd.Parameters.Add("@Diagnosis", SqlDbType.NVarChar, MedicalRecordDTO.MaxDiagnosisLength).Value = (object?)record.Diagnosis ?? DBNull.Value;
            cmd.Parameters.Add("@Notes", SqlDbType.NVarChar, MedicalRecordDTO.MaxNotesLength).Value = (object?)record.Notes ?? DBNull.Value;
        }

        private readonly record struct MedicalRecordOrdinals(
            int MedicalRecordIDOrd,
            int DescriptionOrd,
            int DiagnosisOrd,
            int NotesOrd,

            int AppointmentIDOrd,
            int AppointmentStatusOrd,
            int AppointmentDateTimeOrd,
            
            int DoctorIDOrd,
            int DoctorIsActiveOrd,
            int SpecializationIDOrd,
            int SpecializationNameOrd,
            int DoctorPersonIDOrd,
            int DoctorFirstNameOrd,
            int DoctorSecondNameOrd,
            int DoctorLastNameOrd,
            int DoctorNationalNoOrd,
            int DoctorBirthDateOrd,
            int DoctorGenderOrd,
            int DoctorPhoneOrd,
            int DoctorEmailOrd,
            int DoctorAddressOrd,
            int DoctorCountryIDOrd,
            int DoctorCountryNameOrd,

            int PatientIDOrd,
            int PatientIsActiveOrd,
            int PatientPersonIDOrd,
            int PatientFirstNameOrd,
            int PatientSecondNameOrd,
            int PatientLastNameOrd,
            int PatientNationalNoOrd,
            int PatientBirthDateOrd,
            int PatientGenderOrd,
            int PatientPhoneOrd,
            int PatientEmailOrd,
            int PatientAddressOrd,
            int PatientCountryIDOrd,
            int PatientCountryNameOrd);

        private static MedicalRecordOrdinals GetMedicalRecordOrdinals(SqlDataReader reader)
        {
            return new MedicalRecordOrdinals(
                MedicalRecordIDOrd: reader.GetOrdinal("MedicalRecordID"),
                DescriptionOrd: reader.GetOrdinal("Description"),
                DiagnosisOrd: reader.GetOrdinal("Diagnosis"),
                NotesOrd: reader.GetOrdinal("Notes"),

                AppointmentIDOrd: reader.GetOrdinal("AppointmentID"),
                AppointmentStatusOrd: reader.GetOrdinal("Status"),
                AppointmentDateTimeOrd: reader.GetOrdinal("AppointmentDateTime"),

                DoctorIDOrd: reader.GetOrdinal("DoctorID"),
                DoctorIsActiveOrd: reader.GetOrdinal("DoctorIsActive"),
                SpecializationIDOrd: reader.GetOrdinal("SpecializationID"),
                SpecializationNameOrd: reader.GetOrdinal("SpecializationName"),
                DoctorPersonIDOrd: reader.GetOrdinal("DoctorPersonID"),
                DoctorFirstNameOrd: reader.GetOrdinal("DoctorFirstName"),
                DoctorSecondNameOrd: reader.GetOrdinal("DoctorSecondName"),
                DoctorLastNameOrd: reader.GetOrdinal("DoctorLastName"),
                DoctorNationalNoOrd: reader.GetOrdinal("DoctorNationalNo"),
                DoctorBirthDateOrd: reader.GetOrdinal("DoctorBirthDate"),
                DoctorGenderOrd: reader.GetOrdinal("DoctorGender"),
                DoctorPhoneOrd: reader.GetOrdinal("DoctorPhone"),
                DoctorEmailOrd: reader.GetOrdinal("DoctorEmail"),
                DoctorAddressOrd: reader.GetOrdinal("DoctorAddress"),
                DoctorCountryIDOrd: reader.GetOrdinal("DoctorCountryID"),
                DoctorCountryNameOrd: reader.GetOrdinal("DoctorCountryName"),

                PatientIDOrd: reader.GetOrdinal("PatientID"),
                PatientIsActiveOrd: reader.GetOrdinal("PatientIsActive"),
                PatientPersonIDOrd: reader.GetOrdinal("PatientPersonID"),
                PatientFirstNameOrd: reader.GetOrdinal("PatientFirstName"),
                PatientSecondNameOrd: reader.GetOrdinal("PatientSecondName"),
                PatientLastNameOrd: reader.GetOrdinal("PatientLastName"),
                PatientNationalNoOrd: reader.GetOrdinal("PatientNationalNo"),
                PatientBirthDateOrd: reader.GetOrdinal("PatientBirthDate"),
                PatientGenderOrd: reader.GetOrdinal("PatientGender"),
                PatientPhoneOrd: reader.GetOrdinal("PatientPhone"),
                PatientEmailOrd: reader.GetOrdinal("PatientEmail"),
                PatientAddressOrd: reader.GetOrdinal("PatientAddress"),
                PatientCountryIDOrd: reader.GetOrdinal("PatientCountryID"),
                PatientCountryNameOrd: reader.GetOrdinal("PatientCountryName"));
        }

        private static MedicalRecordDTO MapReaderToMedicalRecordDTO(SqlDataReader reader, MedicalRecordOrdinals ord)
        {
            int appointmentID = reader.GetInt32(ord.AppointmentIDOrd);
            int doctorID = reader.GetInt32(ord.DoctorIDOrd);
            int docCountryID = reader.GetInt32(ord.DoctorCountryIDOrd);
            int specializationID = reader.GetInt32(ord.SpecializationIDOrd);
            int patientID = reader.GetInt32(ord.PatientIDOrd);
            int patCountryID = reader.GetInt32(ord.PatientCountryIDOrd);

            return new MedicalRecordDTO
            {
                MedicalRecordID = reader.GetInt32(ord.MedicalRecordIDOrd),
                Description = reader.IsDBNull(ord.DescriptionOrd) ? null : reader.GetString(ord.DescriptionOrd),
                Diagnosis = reader.IsDBNull(ord.DiagnosisOrd) ? null : reader.GetString(ord.DiagnosisOrd),
                Notes = reader.IsDBNull(ord.NotesOrd) ? null : reader.GetString(ord.NotesOrd),

                AppointmentID = appointmentID,
                Appointment = new AppointmentDTO
                {
                    AppointmentID = appointmentID,
                    AppointmentDateTime = reader.GetDateTime(ord.AppointmentDateTimeOrd),
                    Status = (AppointmentDTO.enStatus)reader.GetInt32(ord.AppointmentStatusOrd),
                    DoctorID = doctorID,
                    Doctor = new DoctorDTO
                    {
                        DoctorID = doctorID,
                        PersonID = reader.GetInt32(ord.DoctorPersonIDOrd),
                        FirstName = reader.GetString(ord.DoctorFirstNameOrd),
                        SecondName = reader.GetString(ord.DoctorSecondNameOrd),
                        LastName = reader.GetString(ord.DoctorLastNameOrd),
                        NationalNo = reader.GetString(ord.DoctorNationalNoOrd),
                        CountryID = docCountryID,
                        Country = new CountryDTO
                        {
                            CountryID = docCountryID,
                            CountryName = reader.GetString(ord.DoctorCountryNameOrd)
                        },
                        BirthDate = reader.GetDateTime(ord.DoctorBirthDateOrd),
                        Gender = (PersonDTO.enGender)reader.GetByte(ord.DoctorGenderOrd),
                        Phone = reader.GetString(ord.DoctorPhoneOrd),
                        Email = reader.IsDBNull(ord.DoctorEmailOrd) ? null : reader.GetString(ord.DoctorEmailOrd),
                        Address = reader.IsDBNull(ord.DoctorAddressOrd) ? null : reader.GetString(ord.DoctorAddressOrd),
                        IsActive = reader.GetBoolean(ord.DoctorIsActiveOrd),
                        SpecializationID = specializationID,
                        Specialization = new SpecializationDTO
                        {
                            SpecializationID = specializationID,
                            SpecializationName = reader.GetString(ord.SpecializationNameOrd)
                        }
                    },


                    PatientID = patientID,
                    Patient = new PatientDTO
                    {
                        PatientID = patientID,
                        PersonID = reader.GetInt32(ord.PatientPersonIDOrd),
                        FirstName = reader.GetString(ord.PatientFirstNameOrd),
                        SecondName = reader.GetString(ord.PatientSecondNameOrd),
                        LastName = reader.GetString(ord.PatientLastNameOrd),
                        NationalNo = reader.GetString(ord.PatientNationalNoOrd),
                        CountryID = patCountryID,
                        Country = new CountryDTO
                        {
                            CountryID = patCountryID,
                            CountryName = reader.GetString(ord.PatientCountryNameOrd)
                        },
                        BirthDate = reader.GetDateTime(ord.PatientBirthDateOrd),
                        Gender = (PersonDTO.enGender)reader.GetByte(ord.PatientGenderOrd),
                        Phone = reader.GetString(ord.PatientPhoneOrd),
                        Email = reader.IsDBNull(ord.PatientEmailOrd) ? null : reader.GetString(ord.PatientEmailOrd),
                        Address = reader.IsDBNull(ord.PatientAddressOrd) ? null : reader.GetString(ord.PatientAddressOrd),
                        IsActive = reader.GetBoolean(ord.PatientIsActiveOrd)
                    }
                }
            };
        }

        #endregion
    }
}