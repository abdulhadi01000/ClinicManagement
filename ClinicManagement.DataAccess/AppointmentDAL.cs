using Microsoft.Data.SqlClient;
using ClinicManagement.DataAccess.Interfaces;
using ClinicManagement.DTO;

namespace ClinicManagement.DataAccess
{
    internal class AppointmentDAL(string? connectionString = null) : IAppointmentDAL
    {
        private readonly string _connectionString = connectionString ?? ConnectionConfig.ConnectionString;

        public async Task<AppointmentDTO?> GetByIDAsync(int appointmentID, CancellationToken cancellationToken = default)
        {
            await using SqlConnection conn = new(_connectionString);
            await using SqlCommand cmd = new("usp_Appointment_GetByID", conn)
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
                AppointmentOrdinals ord = GetAppointmentOrdinals(reader);
                return MapReaderToAppointmentDTO(reader, ord);
            }

            return null;
        }
        
        public async Task<List<AppointmentDTO>> GetFilteredAsync(
            int? doctorID = null,
            int? patientID = null,
            AppointmentDTO.enStatus? status = null,
            int pageSize = 10,
            int offset = 0,
            CancellationToken cancellationToken = default)
        {
            List<AppointmentDTO> appointmentList = new(pageSize > 0 ? pageSize : 10);

            await using SqlConnection conn = new(_connectionString);
            await using SqlCommand cmd = new("usp_Appointment_GetFiltered", conn)
            {
                CommandType = CommandType.StoredProcedure
            };

            cmd.Parameters.Add("@DoctorID", SqlDbType.Int).Value = (object?)doctorID ?? DBNull.Value;
            cmd.Parameters.Add("@PatientID", SqlDbType.Int).Value = (object?)patientID ?? DBNull.Value;
            cmd.Parameters.Add("@Status", SqlDbType.Int).Value = status.HasValue ? (int)status.Value : DBNull.Value;
            cmd.Parameters.Add("@PageSize", SqlDbType.Int).Value = pageSize;
            cmd.Parameters.Add("@Offset", SqlDbType.Int).Value = offset;

            await conn.OpenAsync(cancellationToken);
            await using SqlDataReader reader = await cmd.ExecuteReaderAsync(
                CommandBehavior.SequentialAccess,
                cancellationToken);

            AppointmentOrdinals ord = GetAppointmentOrdinals(reader);
            while (await reader.ReadAsync(cancellationToken))
            {
                appointmentList.Add(MapReaderToAppointmentDTO(reader, ord));
            }

            return appointmentList;
        }

        public async Task<int?> AddAsync(AppointmentDTO appointment, CancellationToken cancellationToken = default)
        {
            await using SqlConnection conn = new(_connectionString);
            await using SqlCommand cmd = new("usp_Appointment_Add", conn)
            {
                CommandType = CommandType.StoredProcedure
            };

            AddAppointmentParameters(cmd, appointment);
            SqlParameter outID = new("@NewAppointmentID", SqlDbType.Int)
            {
                Direction = ParameterDirection.Output
            };
            cmd.Parameters.Add(outID);

            await conn.OpenAsync(cancellationToken);
            await cmd.ExecuteNonQueryAsync(cancellationToken);

            return outID.Value != DBNull.Value ? Convert.ToInt32(outID.Value) : null;
        }
        
        public async Task<bool> UpdateAsync(AppointmentDTO appointment, CancellationToken cancellationToken = default)
        {
            await using SqlConnection conn = new(_connectionString);
            await using SqlCommand cmd = new("usp_Appointment_Update", conn)
            {
                CommandType = CommandType.StoredProcedure
            };

            cmd.Parameters.Add("@AppointmentID", SqlDbType.Int).Value = appointment.AppointmentID;
            AddAppointmentParameters(cmd, appointment);

            await conn.OpenAsync(cancellationToken);
            int rowAffected = await cmd.ExecuteNonQueryAsync(cancellationToken);

            return rowAffected > 0;
        }
        
        public async Task<bool> UpdateStatusAsync(int appointmentID, AppointmentDTO.enStatus status, CancellationToken cancellationToken = default)
        {
            await using SqlConnection conn = new(_connectionString);
            await using SqlCommand cmd = new("usp_Appointment_UpdateStatus", conn)
            {
                CommandType = CommandType.StoredProcedure
            };

            cmd.Parameters.Add("@AppointmentID", SqlDbType.Int).Value = appointmentID;
            cmd.Parameters.Add("@Status", SqlDbType.Int).Value = (int)status;

            await conn.OpenAsync(cancellationToken);
            int rowAffected = await cmd.ExecuteNonQueryAsync(cancellationToken);

            return rowAffected > 0;
        }
        
        public async Task<bool> ExistsByIDAsync(int appointmentID, CancellationToken cancellationToken = default)
        {
            await using SqlConnection conn = new(_connectionString);
            await using SqlCommand cmd = new("usp_Appointment_ExistsByID", conn)
            {
                CommandType = CommandType.StoredProcedure
            };
            cmd.Parameters.Add("@AppointmentID", SqlDbType.Int).Value = appointmentID;

            await conn.OpenAsync(cancellationToken);
            object? result = await cmd.ExecuteScalarAsync(cancellationToken);

            return result != null && result != DBNull.Value && Convert.ToBoolean(result);
        }

        public async Task<bool> ExistsByFilterAsync(int? doctorID, int? patientID, CancellationToken cancellationToken = default)
        {
            if (doctorID is null && patientID is null)
                return false;

            await using SqlConnection conn = new(_connectionString);
            await using SqlCommand cmd = new("usp_Appointment_ExistsByFilter", conn)
            {
                CommandType = CommandType.StoredProcedure
            };
            cmd.Parameters.Add("@DoctorID", SqlDbType.Int).Value = (object?)doctorID ?? DBNull.Value;
            cmd.Parameters.Add("@PatientID", SqlDbType.Int).Value = (object?)patientID ?? DBNull.Value;

            await conn.OpenAsync(cancellationToken);
            object? result = await cmd.ExecuteScalarAsync(cancellationToken);

            return result != null && result != DBNull.Value && Convert.ToBoolean(result);
        }

        #region Helper Methods for Mapping & Ordinals

        private static void AddAppointmentParameters(SqlCommand cmd, AppointmentDTO appointment)
        {
            cmd.Parameters.Add("@PatientID", SqlDbType.Int).Value = appointment.PatientID;
            cmd.Parameters.Add("@DoctorID", SqlDbType.Int).Value = appointment.DoctorID;
            cmd.Parameters.Add("@Status", SqlDbType.Int).Value = (int)appointment.Status;
            cmd.Parameters.Add("@AppointmentDateTime", SqlDbType.DateTime).Value = appointment.AppointmentDateTime;
        }

        private readonly record struct AppointmentOrdinals(
            int AppointmentIDOrd,
            int StatusOrd,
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

        private static AppointmentOrdinals GetAppointmentOrdinals(SqlDataReader reader)
        {
            return new AppointmentOrdinals(
                AppointmentIDOrd: reader.GetOrdinal("AppointmentID"),
                StatusOrd: reader.GetOrdinal("Status"),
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

        private static AppointmentDTO MapReaderToAppointmentDTO(SqlDataReader reader, AppointmentOrdinals ord)
        {
            int docCountryID = reader.GetInt32(ord.DoctorCountryIDOrd);
            int docSpec = reader.GetInt32(ord.SpecializationIDOrd);
            int patCountryID = reader.GetInt32(ord.PatientCountryIDOrd);

            return new AppointmentDTO
            {
                AppointmentID = reader.GetInt32(ord.AppointmentIDOrd),
                DoctorID = reader.GetInt32(ord.DoctorIDOrd),
                PatientID = reader.GetInt32(ord.PatientIDOrd),
                AppointmentDateTime = reader.GetDateTime(ord.AppointmentDateTimeOrd),
                Status = (AppointmentDTO.enStatus)reader.GetInt32(ord.StatusOrd),

                Doctor = new DoctorDTO
                {
                    DoctorID = reader.GetInt32(ord.DoctorIDOrd),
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
                    SpecializationID = docSpec,
                    Specialization = new SpecializationDTO
                    {
                        SpecializationID = docSpec,
                        SpecializationName = reader.GetString(ord.SpecializationNameOrd)
                    }
                },

                Patient = new PatientDTO
                {
                    PatientID = reader.GetInt32(ord.PatientIDOrd),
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
            };
        }
        
        #endregion
    }
}