using Microsoft.Data.SqlClient;
using ClinicManagement.DataAccess.Interfaces;
using ClinicManagement.DTO;

namespace ClinicManagement.DataAccess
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
            int doctorID = reader.GetInt32(ord.DoctorIDOrd);                                                // 0
            bool isActive = reader.GetBoolean(ord.DoctorIsActiveOrd);                                       // 1
            int personID = reader.GetInt32(ord.DoctorPersonIDOrd);                                          // 2
            string firstName = reader.GetString(ord.DoctorFirstNameOrd);                                    // 3
            string secondName = reader.GetString(ord.DoctorSecondNameOrd);                                  // 4
            string lastName = reader.GetString(ord.DoctorLastNameOrd);                                      // 5
            string nationalNo = reader.GetString(ord.DoctorNationalNoOrd);                                  // 6
            DateTime birthDate = reader.GetDateTime(ord.DoctorBirthDateOrd);                                // 7
            PersonDTO.enGender gender = (PersonDTO.enGender)reader.GetByte(ord.DoctorGenderOrd);            // 8
            string phone = reader.GetString(ord.DoctorPhoneOrd);                                            // 9
            string? email = reader.IsDBNull(ord.DoctorEmailOrd) ? null : reader.GetString(ord.DoctorEmailOrd);       // 10
            string? address = reader.IsDBNull(ord.DoctorAddressOrd) ? null : reader.GetString(ord.DoctorAddressOrd); // 11
            int docCountryID = reader.GetInt32(ord.DoctorCountryIDOrd);                                     // 12
            string docCountryName = reader.GetString(ord.DoctorCountryNameOrd);                             // 13
            int docSpecID = reader.GetInt32(ord.SpecializationIDOrd);                                       // 14
            string docSpecName = reader.GetString(ord.SpecializationNameOrd);                               // 15

            return new DoctorDTO
            {
                DoctorID = doctorID,
                IsActive = isActive,
                PersonID = personID,
                FirstName = firstName,
                SecondName = secondName,
                LastName = lastName,
                NationalNo = nationalNo,
                BirthDate = birthDate,
                Gender = gender,
                Phone = phone,
                Email = email,
                Address = address,
                CountryID = docCountryID,
                Country = new CountryDTO
                {
                    CountryID = docCountryID,
                    CountryName = docCountryName
                },
                SpecializationID = docSpecID,
                Specialization = new SpecializationDTO
                {
                    SpecializationID = docSpecID,
                    SpecializationName = docSpecName
                }
            };
        }        
        #endregion
    }
}