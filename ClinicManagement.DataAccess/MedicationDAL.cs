using Microsoft.Data.SqlClient;
using ClinicManagement.DataAccess.Interfaces;
using ClinicManagement.DTO;

namespace ClinicManagement.DataAccess
{
    internal class MedicationDAL(string? connectionString = null) : IMedicationDAL
    {
        private readonly string _connectionString = connectionString ?? ConnectionConfig.ConnectionString;
        public async Task<MedicationDTO?> GetByIDAsync(int medicationID, CancellationToken cancellationToken = default)
        {
            await using SqlConnection conn = new(_connectionString);
            await using SqlCommand cmd = new("usp_Medication_GetByID", conn)
            {
                CommandType = CommandType.StoredProcedure
            };
            cmd.Parameters.Add("@MedicationID", SqlDbType.Int).Value = medicationID;

            await conn.OpenAsync(cancellationToken);
            await using SqlDataReader reader = await cmd.ExecuteReaderAsync(
                CommandBehavior.SingleRow | CommandBehavior.SequentialAccess,
                cancellationToken);

            if (await reader.ReadAsync(cancellationToken))
            {
                MedicationOrdinals ord = GetMedicationOrdinals(reader);
                return MapReaderToMedicationDTO(reader, ord);
            }

            return null;
        }

        public async Task<List<MedicationDTO>> SearchAsync(MedicationDTO? filter, int pageSize = 10, int offset = 0, CancellationToken cancellationToken = default)
        {
            List<MedicationDTO> medicationList = new(pageSize > 0 ? pageSize : 10);

            await using SqlConnection conn = new(_connectionString);
            await using SqlCommand cmd = new("usp_Medication_Search", conn)
            {
                CommandType = CommandType.StoredProcedure
            };

            cmd.Parameters.Add("@MedicationName", SqlDbType.NVarChar, MedicationDTO.MaxMedicationNameLength).Value = (object?)filter?.MedicationName ?? DBNull.Value;
            cmd.Parameters.Add("@Category", SqlDbType.NVarChar, MedicationDTO.MaxCategoryLength).Value = (object?)filter?.Category ?? DBNull.Value;
            cmd.Parameters.Add("@DosageForm", SqlDbType.NVarChar, MedicationDTO.MaxDosageFormLength).Value = (object?)filter?.DosageForm ?? DBNull.Value;
            cmd.Parameters.Add("@Strength", SqlDbType.NVarChar, MedicationDTO.MaxStrengthLength).Value = (object?)filter?.Strength ?? DBNull.Value;
            cmd.Parameters.Add("@Manufacturer", SqlDbType.NVarChar, MedicationDTO.MaxManufacturerLength).Value = (object?)filter?.Manufacturer ?? DBNull.Value;
            cmd.Parameters.Add("@Indication", SqlDbType.NVarChar, MedicationDTO.MaxIndicationLength).Value = (object?)filter?.Indication ?? DBNull.Value;
            cmd.Parameters.Add("@Classification", SqlDbType.NVarChar, MedicationDTO.MaxClassificationLength).Value = (object?)filter?.Classification ?? DBNull.Value;

            cmd.Parameters.Add("@PageSize", SqlDbType.Int).Value = pageSize;
            cmd.Parameters.Add("@Offset", SqlDbType.Int).Value = offset;

            await conn.OpenAsync(cancellationToken);
            await using SqlDataReader reader = await cmd.ExecuteReaderAsync(
                CommandBehavior.SequentialAccess,
                cancellationToken);

            MedicationOrdinals ord = GetMedicationOrdinals(reader);
            while (await reader.ReadAsync(cancellationToken))
            {
                medicationList.Add(MapReaderToMedicationDTO(reader, ord));
            }

            return medicationList;
        }

        public async Task<List<MedicationDTO>> GetAllAsync(int pageSize = 10, int offset = 0, CancellationToken cancellationToken = default)
        {
            List<MedicationDTO> medicationList = new(pageSize > 0 ? pageSize : 10);

            await using SqlConnection conn = new(_connectionString);
            await using SqlCommand cmd = new("usp_Medication_GetAll", conn)
            {
                CommandType = CommandType.StoredProcedure
            };
            cmd.Parameters.Add("@PageSize", SqlDbType.Int).Value = pageSize;
            cmd.Parameters.Add("@Offset", SqlDbType.Int).Value = offset;

            await conn.OpenAsync(cancellationToken);
            await using SqlDataReader reader = await cmd.ExecuteReaderAsync(
                CommandBehavior.SequentialAccess,
                cancellationToken);

            MedicationOrdinals ord = GetMedicationOrdinals(reader);
            while (await reader.ReadAsync(cancellationToken))
            {
                medicationList.Add(MapReaderToMedicationDTO(reader, ord));
            }

            return medicationList;
        }

        #region Helper Methods for Mapping & Ordinals

        private readonly record struct MedicationOrdinals
        (
            int MedicationIDOrd,
            int MedicationNameOrd,
            int CategoryOrd,
            int DosageFormOrd,
            int StrengthOrd,
            int ManufacturerOrd,
            int IndicationOrd,
            int ClassificationOrd
        );

        private static MedicationOrdinals GetMedicationOrdinals(SqlDataReader reader)
        {
            return new MedicationOrdinals
            {
                MedicationIDOrd = reader.GetOrdinal("MedicationID"),
                MedicationNameOrd = reader.GetOrdinal("MedicationName"),
                CategoryOrd = reader.GetOrdinal("Category"),
                DosageFormOrd = reader.GetOrdinal("DosageForm"),
                StrengthOrd = reader.GetOrdinal("Strength"),
                ManufacturerOrd = reader.GetOrdinal("Manufacturer"),
                IndicationOrd = reader.GetOrdinal("Indication"),
                ClassificationOrd = reader.GetOrdinal("Classification")
            };
        }

        private static MedicationDTO MapReaderToMedicationDTO(SqlDataReader reader, MedicationOrdinals ord)
        {
            return new MedicationDTO
            {
                MedicationID = reader.GetInt32(ord.MedicationIDOrd),
                MedicationName = reader.GetString(ord.MedicationNameOrd),
                Category = reader.IsDBNull(ord.CategoryOrd) ? null : reader.GetString(ord.CategoryOrd),
                DosageForm = reader.IsDBNull(ord.DosageFormOrd) ? null : reader.GetString(ord.DosageFormOrd),
                Strength = reader.IsDBNull(ord.StrengthOrd) ? null : reader.GetString(ord.StrengthOrd),
                Manufacturer = reader.IsDBNull(ord.ManufacturerOrd) ? null : reader.GetString(ord.ManufacturerOrd),
                Indication = reader.IsDBNull(ord.IndicationOrd) ? null : reader.GetString(ord.IndicationOrd),
                Classification = reader.IsDBNull(ord.ClassificationOrd) ? null : reader.GetString(ord.ClassificationOrd)
            };
        }

        #endregion
    }
}