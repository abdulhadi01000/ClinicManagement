using Microsoft.Data.SqlClient;
using SimpleClinic.DataAccess.Interfaces;
using SimpleClinic.DTO;

namespace SimpleClinic.DataAccess
{
    internal class SpecializationDAL(string? connectionString = null) : ISpecializationDAL
    {
        private readonly string _connectionString = connectionString ?? ConnectionConfig.ConnectionString;

        public async Task<SpecializationDTO?> GetByIDAsync(int specializationID, CancellationToken cancellationToken = default)
        {
            await using SqlConnection conn = new(_connectionString);
            await using SqlCommand cmd = new("usp_Specialization_GetByID", conn)
            {
                CommandType = CommandType.StoredProcedure
            };
            cmd.Parameters.Add("@SpecializationID", SqlDbType.Int).Value = specializationID;

            await conn.OpenAsync(cancellationToken);
            await using SqlDataReader reader = await cmd.ExecuteReaderAsync(
                CommandBehavior.SingleRow | CommandBehavior.SequentialAccess,
                cancellationToken);

            if (await reader.ReadAsync(cancellationToken))
            {
                SpecializationOrdinals ord = GetSpecializationOrdinals(reader);
                return MapReaderToSpecializationDTO(reader, ord);
            }

            return null;
        }

        public async Task<List<SpecializationDTO>> GetAllAsync(int pageSize = 10, int offset = 0, CancellationToken cancellationToken = default)
        {
            List<SpecializationDTO> specializationList = new(pageSize > 0 ? pageSize : 10);

            await using SqlConnection conn = new(_connectionString);
            await using SqlCommand cmd = new("usp_Specialization_GetAll", conn)
            {
                CommandType = CommandType.StoredProcedure
            };
            cmd.Parameters.Add("@PageSize", SqlDbType.Int).Value = pageSize;
            cmd.Parameters.Add("@Offset", SqlDbType.Int).Value = offset;

            await conn.OpenAsync(cancellationToken);
            await using SqlDataReader reader = await cmd.ExecuteReaderAsync(
                CommandBehavior.SequentialAccess,
                cancellationToken);

            SpecializationOrdinals ord = GetSpecializationOrdinals(reader);
            while (await reader.ReadAsync(cancellationToken))
            {
                specializationList.Add(MapReaderToSpecializationDTO(reader, ord));
            }

            return specializationList;
        }

        #region Helper Methods for Mapping & Ordinals

        private readonly record struct SpecializationOrdinals(
            int SpecializationIDOrd,
            int SpecializationNameOrd);

        private static SpecializationOrdinals GetSpecializationOrdinals(SqlDataReader reader)
        {
            return new SpecializationOrdinals(
                reader.GetOrdinal("SpecializationID"),
                reader.GetOrdinal("SpecializationName"));
        }

        private static SpecializationDTO MapReaderToSpecializationDTO(SqlDataReader reader, SpecializationOrdinals ord)
        {
            return new SpecializationDTO
            {
                SpecializationID = reader.GetInt32(ord.SpecializationIDOrd),
                SpecializationName = reader.GetString(ord.SpecializationNameOrd)
            };
        }

        #endregion
    }
}
