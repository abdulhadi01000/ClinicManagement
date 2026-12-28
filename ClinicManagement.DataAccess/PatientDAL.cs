using Microsoft.Data.SqlClient;
using ClinicManagement.DataAccess.Interfaces;
using ClinicManagement.DTO;

namespace ClinicManagement.DataAccess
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
            int patientID = reader.GetInt32(ord.PatientIDOrd);                       // 0
            bool isActive = reader.GetBoolean(ord.PatientIsActiveOrd);               // 1
            int personID = reader.GetInt32(ord.PatientPersonIDOrd);                  // 2
            string firstName = reader.GetString(ord.PatientFirstNameOrd);            // 3
            string secondName = reader.GetString(ord.PatientSecondNameOrd);          // 4
            string lastName = reader.GetString(ord.PatientLastNameOrd);              // 5
            string nationalNo = reader.GetString(ord.PatientNationalNoOrd);          // 6
            DateTime birthDate = reader.GetDateTime(ord.PatientBirthDateOrd);        // 7
            PersonDTO.enGender gender = (PersonDTO.enGender)reader.GetByte(ord.PatientGenderOrd); // 8
            string phone = reader.GetString(ord.PatientPhoneOrd);                    // 9
            string? email = reader.IsDBNull(ord.PatientEmailOrd) ? null : reader.GetString(ord.PatientEmailOrd);       // 10
            string? address = reader.IsDBNull(ord.PatientAddressOrd) ? null : reader.GetString(ord.PatientAddressOrd); // 11
            int patCountryID = reader.GetInt32(ord.PatientCountryIDOrd);             // 12
            string patCountryName = reader.GetString(ord.PatientCountryNameOrd);     // 13

            return new PatientDTO
            {
                PatientID = patientID,
                PersonID = personID,
                FirstName = firstName,
                SecondName = secondName,
                LastName = lastName,
                NationalNo = nationalNo,
                CountryID = patCountryID,
                Country = new CountryDTO
                {
                    CountryID = patCountryID,
                    CountryName = patCountryName
                },
                BirthDate = birthDate,
                Gender = gender,
                Phone = phone,
                Email = email,
                Address = address,
                IsActive = isActive
            };
        }
        #endregion
    }
}