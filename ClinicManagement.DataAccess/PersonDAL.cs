using Microsoft.Data.SqlClient;
using ClinicManagement.DataAccess.Interfaces;
using ClinicManagement.DTO;

namespace ClinicManagement.DataAccess
{
    internal class PersonDAL(string? connectionString = null) : IPersonDAL
    {
        private readonly string _connectionString = connectionString ?? ConnectionConfig.ConnectionString;

        public async Task<PersonDTO?> GetByIDAsync(int personID, CancellationToken cancellationToken = default)
        {
            await using SqlConnection conn = new(_connectionString);
            await using SqlCommand cmd = new("usp_Person_GetByID", conn)
            {
                CommandType = CommandType.StoredProcedure
            };
            cmd.Parameters.Add("@PersonID", SqlDbType.Int).Value = personID;

            await conn.OpenAsync(cancellationToken);
            await using SqlDataReader reader = await cmd.ExecuteReaderAsync(
                CommandBehavior.SingleRow | CommandBehavior.SequentialAccess,
                cancellationToken);

            if (await reader.ReadAsync(cancellationToken))
            {
                PersonOrdinals ord = GetPersonOrdinals(reader);
                return MapReaderToPersonDTO(reader, ord);
            }

            return null;
        }

        public async Task<PersonDTO?> GetByNationalNoAsync(string nationalNo, CancellationToken cancellationToken = default)
        {
            await using SqlConnection conn = new(_connectionString);
            await using SqlCommand cmd = new("usp_Person_GetByNationalNo", conn)
            {
                CommandType = CommandType.StoredProcedure
            };
            cmd.Parameters.Add("@NationalNo", SqlDbType.NVarChar, 20).Value = nationalNo;

            await conn.OpenAsync(cancellationToken);
            await using SqlDataReader reader = await cmd.ExecuteReaderAsync(
                CommandBehavior.SequentialAccess | CommandBehavior.SingleRow,
                cancellationToken);

            if (await reader.ReadAsync(cancellationToken))
            {
                PersonOrdinals ord = GetPersonOrdinals(reader);
                return MapReaderToPersonDTO(reader, ord);
            }

            return null;
        }

        public async Task<int?> AddAsync(PersonDTO p, CancellationToken cancellationToken = default)
        {
            await using SqlConnection conn = new(_connectionString);
            await using SqlCommand cmd = new("usp_Person_Add", conn)
            {
                CommandType = CommandType.StoredProcedure
            };

            AddPersonParameters(cmd, p);

            SqlParameter outID = new("@NewPersonID", SqlDbType.Int)
            {
                Direction = ParameterDirection.Output
            };
            cmd.Parameters.Add(outID);

            await conn.OpenAsync(cancellationToken);
            await cmd.ExecuteNonQueryAsync(cancellationToken);

            return outID.Value != DBNull.Value ? Convert.ToInt32(outID.Value) : null;
        }

        public async Task<bool> UpdateAsync(PersonDTO p, CancellationToken cancellationToken = default)
        {
            await using SqlConnection conn = new(_connectionString);
            await using SqlCommand cmd = new("usp_Person_Update", conn)
            {
                CommandType = CommandType.StoredProcedure
            };

            cmd.Parameters.Add("@PersonID", SqlDbType.Int).Value = p.PersonID;
            AddPersonParameters(cmd, p);

            await conn.OpenAsync(cancellationToken);
            int rowsAffected = await cmd.ExecuteNonQueryAsync(cancellationToken);

            return rowsAffected > 0;
        }

        public async Task<bool> DeleteAsync(int personID, CancellationToken cancellationToken = default)
        {
            await using SqlConnection conn = new(_connectionString);
            await using SqlCommand cmd = new("usp_Person_Delete", conn)
            {
                CommandType = CommandType.StoredProcedure
            };
            cmd.Parameters.Add("@PersonID", SqlDbType.Int).Value = personID;

            await conn.OpenAsync(cancellationToken);
            int rowsAffected = await cmd.ExecuteNonQueryAsync(cancellationToken);

            return rowsAffected > 0;
        }

        public async Task<bool> ExistsByIDAsync(int personID, CancellationToken cancellationToken = default)
        {
            await using SqlConnection conn = new(_connectionString);
            await using SqlCommand cmd = new("usp_Person_ExistsByID", conn)
            {
                CommandType = CommandType.StoredProcedure
            };
            cmd.Parameters.Add("@PersonID", SqlDbType.Int).Value = personID;

            await conn.OpenAsync(cancellationToken);
            object? result = await cmd.ExecuteScalarAsync(cancellationToken);

            return result != null && result != DBNull.Value && Convert.ToBoolean(result);
        }

        public async Task<bool> ExistsByNationalNoAsync(string nationalNo, int? excludePersonID = null, CancellationToken cancellationToken = default)
        {
            await using SqlConnection conn = new(_connectionString);
            await using SqlCommand cmd = new("usp_Person_ExistsByNationalNo", conn)
            {
                CommandType = CommandType.StoredProcedure
            };
            cmd.Parameters.Add("@NationalNo", SqlDbType.NVarChar, PersonDTO.MaxNationalNoLength).Value = nationalNo;
            cmd.Parameters.Add("@ExcludePersonID", SqlDbType.Int).Value = (object?)excludePersonID ?? DBNull.Value;

            await conn.OpenAsync(cancellationToken);
            object? result = await cmd.ExecuteScalarAsync(cancellationToken);

            return result != null && result != DBNull.Value && Convert.ToBoolean(result);
        }

        #region Helper Methods for Parameters, Mapping & Ordinals

        private static void AddPersonParameters(SqlCommand cmd, PersonDTO p)
        {
            cmd.Parameters.Add("@FirstName", SqlDbType.NVarChar, PersonDTO.MaxFirstNameLength).Value = p.FirstName;
            cmd.Parameters.Add("@SecondName", SqlDbType.NVarChar, PersonDTO.MaxSecondNameLength).Value = p.SecondName;
            cmd.Parameters.Add("@LastName", SqlDbType.NVarChar, PersonDTO.MaxLastNameLength).Value = p.LastName;
            cmd.Parameters.Add("@NationalNo", SqlDbType.NVarChar, PersonDTO.MaxNationalNoLength).Value = p.NationalNo;
            cmd.Parameters.Add("@CountryID", SqlDbType.Int).Value = p.CountryID;
            cmd.Parameters.Add("@BirthDate", SqlDbType.Date).Value = p.BirthDate;
            cmd.Parameters.Add("@Gender", SqlDbType.TinyInt).Value = (byte)p.Gender;
            cmd.Parameters.Add("@Phone", SqlDbType.NVarChar, PersonDTO.MaxPhoneLength).Value = p.Phone;
            cmd.Parameters.Add("@Email", SqlDbType.NVarChar, PersonDTO.MaxEmailLength).Value = (object?)p.Email ?? DBNull.Value;
            cmd.Parameters.Add("@Address", SqlDbType.NVarChar, PersonDTO.MaxAddressLength).Value = (object?)p.Address ?? DBNull.Value;
        }

        private readonly record struct PersonOrdinals(
            int PersonIDOrd,
            int FirstNameOrd,
            int SecondNameOrd,
            int LastNameOrd,
            int NationalNoOrd,
            int CountryIDOrd,
            int CountryNameOrd,
            int BirthDateOrd,
            int GenderOrd,
            int PhoneOrd,
            int EmailOrd,
            int AddressOrd);

        private static PersonOrdinals GetPersonOrdinals(SqlDataReader reader)
        {
            return new PersonOrdinals(
                reader.GetOrdinal("PersonID"),
                reader.GetOrdinal("FirstName"),
                reader.GetOrdinal("SecondName"),
                reader.GetOrdinal("LastName"),
                reader.GetOrdinal("NationalNo"),
                reader.GetOrdinal("CountryID"),
                reader.GetOrdinal("CountryName"),
                reader.GetOrdinal("BirthDate"),
                reader.GetOrdinal("Gender"),
                reader.GetOrdinal("Phone"),
                reader.GetOrdinal("Email"),
                reader.GetOrdinal("Address"));
        }

        private static PersonDTO MapReaderToPersonDTO(SqlDataReader reader, PersonOrdinals ord)
        {
            int personID = reader.GetInt32(ord.PersonIDOrd);           // 0
            string firstName = reader.GetString(ord.FirstNameOrd);     // 1
            string secondName = reader.GetString(ord.SecondNameOrd);   // 2
            string lastName = reader.GetString(ord.LastNameOrd);       // 3
            string nationalNo = reader.GetString(ord.NationalNoOrd);   // 4
            int countryID = reader.GetInt32(ord.CountryIDOrd);         // 5
            string countryName = reader.GetString(ord.CountryNameOrd); // 6
            DateTime birthDate = reader.GetDateTime(ord.BirthDateOrd); // 7
            var gender = (PersonDTO.enGender)reader.GetByte(ord.GenderOrd); // 8 (أو GetInt32 حسب نوع العمود)
            string phone = reader.GetString(ord.PhoneOrd);             // 9
            string? email = reader.IsDBNull(ord.EmailOrd) ? null : reader.GetString(ord.EmailOrd);       // 10
            string? address = reader.IsDBNull(ord.AddressOrd) ? null : reader.GetString(ord.AddressOrd); // 11

            return new PersonDTO
            {
                PersonID = personID,
                FirstName = firstName,
                SecondName = secondName,
                LastName = lastName,
                NationalNo = nationalNo,
                CountryID = countryID,
                Country = new CountryDTO
                {
                    CountryID = countryID,
                    CountryName = countryName
                },
                BirthDate = birthDate,
                Gender = gender,
                Phone = phone,
                Email = email,
                Address = address
            };
        }

        #endregion
    }
}