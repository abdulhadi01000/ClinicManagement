using Microsoft.Data.SqlClient;
using SimpleClinic.DataAccess.Interfaces;
using SimpleClinic.DTO;

namespace SimpleClinic.DataAccess
{
    internal class PatientDAL(string? connectionString = null) : IPatientDAL
    {
        private readonly string _connectionString = connectionString ?? ConnectionConfig.ConnectionString;
        public async Task<int?> AddAsync(PatientDTO p, CancellationToken cancellationToken = default)
        {
            await using SqlConnection conn = new(_connectionString);
            await using SqlCommand cmd = new("usp_Patient_Add", conn)
            {
                CommandType = CommandType.StoredProcedure
            };

            cmd.Parameters.Add("@PersonID", SqlDbType.Int).Value = p.PersonID;
            cmd.Parameters.Add("@IsActive", SqlDbType.Bit).Value = p.IsActive;

            SqlParameter outID = new("@NewPatientID", SqlDbType.Int)
            {
                Direction = ParameterDirection.Output
            };
            cmd.Parameters.Add(outID);

            await conn.OpenAsync(cancellationToken);
            await cmd.ExecuteNonQueryAsync(cancellationToken);

            return outID.Value != DBNull.Value ? Convert.ToInt32(outID.Value) : null;
        }

        public async Task<bool> UpdateAsync(PatientDTO p, CancellationToken cancellationToken = default)
        {
            await using SqlConnection conn = new(_connectionString);
            await using SqlCommand cmd = new("usp_Patient_Update", conn)
            {
                CommandType = CommandType.StoredProcedure
            };

            cmd.Parameters.Add("@PatientID", SqlDbType.Int).Value = p.PatientID;
            cmd.Parameters.Add("@IsActive", SqlDbType.Bit).Value = p.IsActive;

            await conn.OpenAsync(cancellationToken);
            int rowsAffected = await cmd.ExecuteNonQueryAsync(cancellationToken);

            return rowsAffected > 0;
        }

        public async Task<bool> DeleteAsync(int patientID, CancellationToken cancellationToken = default)
        {
            await using SqlConnection conn = new(_connectionString);
            await using SqlCommand cmd = new("usp_Patient_Delete", conn)
            {
                CommandType = CommandType.StoredProcedure
            };

            cmd.Parameters.Add("@PatientID", SqlDbType.Int).Value = patientID;

            await conn.OpenAsync(cancellationToken);
            int rowsAffected = await cmd.ExecuteNonQueryAsync(cancellationToken);

            return rowsAffected > 0;
        }

        public async Task<PatientDTO?> GetByIDAsync(int patientID, CancellationToken cancellationToken = default)
        {
            await using SqlConnection conn = new(_connectionString);
            await using SqlCommand cmd = new("usp_Patient_GetByID", conn)
            {
                CommandType = CommandType.StoredProcedure
            };
            cmd.Parameters.Add("@PatientID", SqlDbType.Int).Value = patientID;

            await conn.OpenAsync(cancellationToken);
            await using SqlDataReader reader = await cmd.ExecuteReaderAsync(
                CommandBehavior.SingleRow | CommandBehavior.SequentialAccess,
                cancellationToken);

            if (await reader.ReadAsync(cancellationToken))
            {
                PatientOrdinals ord = GetPatientOrdinals(reader);
                return MapReaderToPatientDTO(reader, ord);
            }

            return null;
        }

        public async Task<List<PatientDTO>> GetAllAsync(bool? isActive, int pageSize = 10, int offset = 0, CancellationToken cancellationToken = default)
        {
            List<PatientDTO> patientList = new(pageSize > 0 ? pageSize : 10);

            await using SqlConnection conn = new(_connectionString);
            await using SqlCommand cmd = new("usp_Patient_GetAll", conn)
            {
                CommandType = CommandType.StoredProcedure
            };

            cmd.Parameters.Add("@IsActive", SqlDbType.Bit).Value = isActive.HasValue ? isActive.Value : DBNull.Value;
            cmd.Parameters.Add("@PageSize", SqlDbType.Int).Value = pageSize;
            cmd.Parameters.Add("@Offset", SqlDbType.Int).Value = offset;

            await conn.OpenAsync(cancellationToken);
            await using SqlDataReader reader = await cmd.ExecuteReaderAsync(
                CommandBehavior.SequentialAccess,
                cancellationToken);

            PatientOrdinals ord = GetPatientOrdinals(reader);
            while (await reader.ReadAsync(cancellationToken))
            {
                patientList.Add(MapReaderToPatientDTO(reader, ord));
            }

            return patientList;
        }

        #region Helper Methods for Mapping & Ordinals

        private readonly record struct PatientOrdinals
        (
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
            int PatientCountryNameOrd
        );

        private static PatientOrdinals GetPatientOrdinals(SqlDataReader reader)
        {
            return new PatientOrdinals (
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

        private static PatientDTO MapReaderToPatientDTO(SqlDataReader reader, PatientOrdinals ord)
        {
            int patCountryID = reader.GetInt32(ord.PatientCountryIDOrd);

            return new PatientDTO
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
            };
        }
        #endregion
    }
}