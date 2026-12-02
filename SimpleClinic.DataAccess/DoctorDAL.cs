using Microsoft.Data.SqlClient;
using SimpleClinic.DataAccess.Interfaces;
using SimpleClinic.DTO;

namespace SimpleClinic.DataAccess
{
    internal class DoctorDAL(string? connectionString = null) : IDoctorDAL
    {
        private readonly string _connectionString = connectionString ?? ConnectionConfig.ConnectionString;

        public async Task<int?> AddAsync(DoctorDTO doctor, CancellationToken cancellationToken = default)
        {
            await using SqlConnection conn = new(_connectionString);
            await using SqlCommand cmd = new("usp_Doctor_Add", conn)
            {
                CommandType = CommandType.StoredProcedure
            };

            cmd.Parameters.Add("@PersonID", SqlDbType.Int).Value = doctor.PersonID;
            cmd.Parameters.Add("@IsActive", SqlDbType.Bit).Value = doctor.IsActive;
            cmd.Parameters.Add("@SpecializationID", SqlDbType.Int).Value = doctor.SpecializationID;

            SqlParameter outID = new("@NewDoctorID", SqlDbType.Int)
            {
                Direction = ParameterDirection.Output
            };
            cmd.Parameters.Add(outID);

            await conn.OpenAsync(cancellationToken);
            await cmd.ExecuteNonQueryAsync(cancellationToken);

            return outID.Value != DBNull.Value ? Convert.ToInt32(outID.Value) : null;
        }

        public async Task<bool> UpdateAsync(DoctorDTO doctor, CancellationToken cancellationToken = default)
        {
            await using SqlConnection conn = new(_connectionString);
            await using SqlCommand cmd = new("usp_Doctor_Update", conn)
            {
                CommandType = CommandType.StoredProcedure
            };

            cmd.Parameters.Add("@DoctorID", SqlDbType.Int).Value = doctor.DoctorID;
            cmd.Parameters.Add("@IsActive", SqlDbType.Bit).Value = doctor.IsActive;
            cmd.Parameters.Add("@SpecializationID", SqlDbType.Int).Value = doctor.SpecializationID;

            await conn.OpenAsync(cancellationToken);
            int rowsAffected = await cmd.ExecuteNonQueryAsync(cancellationToken);

            return rowsAffected > 0;
        }

        public async Task<bool> DeleteAsync(int doctorID, CancellationToken cancellationToken = default)
        {
            await using SqlConnection conn = new(_connectionString);
            await using SqlCommand cmd = new("usp_Doctor_Delete", conn)
            {
                CommandType = CommandType.StoredProcedure
            };

            cmd.Parameters.Add("@DoctorID", SqlDbType.Int).Value = doctorID;

            await conn.OpenAsync(cancellationToken);
            int rowsAffected = await cmd.ExecuteNonQueryAsync(cancellationToken);

            return rowsAffected > 0;
        }

        public async Task<DoctorDTO?> GetByIDAsync(int doctorID, CancellationToken cancellationToken = default)
        {
            await using SqlConnection conn = new(_connectionString);
            await using SqlCommand cmd = new("usp_Doctor_GetByID", conn)
            {
                CommandType = CommandType.StoredProcedure
            };
            cmd.Parameters.Add("@DoctorID", SqlDbType.Int).Value = doctorID;

            await conn.OpenAsync(cancellationToken);
            await using SqlDataReader reader = await cmd.ExecuteReaderAsync(
                CommandBehavior.SingleRow | CommandBehavior.SequentialAccess,
                cancellationToken);

            if (await reader.ReadAsync(cancellationToken))
            {
                DoctorOrdinals ord = GetDoctorOrdinals(reader);
                return MapReaderToDoctorDTO(reader, ord);
            }

            return null;
        }

        public async Task<List<DoctorDTO>> GetAllAsync(bool? isActive, int pageSize = 10, int offset = 0, CancellationToken cancellationToken = default)
        {
            List<DoctorDTO> doctorList = new(pageSize > 0 ? pageSize : 10);

            await using SqlConnection conn = new(_connectionString);
            await using SqlCommand cmd = new SqlCommand("usp_Doctor_GetAll", conn)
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

            DoctorOrdinals ord = GetDoctorOrdinals(reader);
            while (await reader.ReadAsync(cancellationToken))
            {
                doctorList.Add(MapReaderToDoctorDTO(reader, ord));
            }

            return doctorList;
        }

        #region Helper Methods for Mapping & Ordinals

        private readonly record struct DoctorOrdinals(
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
            int DoctorCountryNameOrd);

        private static DoctorOrdinals GetDoctorOrdinals(SqlDataReader reader)
        {
            return new DoctorOrdinals(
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
                DoctorCountryNameOrd: reader.GetOrdinal("DoctorCountryName"));
        }

        private static DoctorDTO MapReaderToDoctorDTO(SqlDataReader reader, DoctorOrdinals ord)
        {
            int docCountryID = reader.GetInt32(ord.DoctorCountryIDOrd);
            int docSpec = reader.GetInt32(ord.SpecializationIDOrd);

            return new DoctorDTO 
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
            };
        }
        #endregion
    }
}