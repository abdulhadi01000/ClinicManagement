using Microsoft.Data.SqlClient;
using SimpleClinic.DTO;
using System.Data;

namespace SimpleClinic.DataAccess
{
    public static class MedicationDAL
    {
        public static async Task<MedicationDTO?> GetMedicationDataByIDAsync(int medicationID)
        {
            MedicationDTO? medication = null;

            using (SqlConnection conn = new SqlConnection(ConnectionConfig.ConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand("usp_Medication_GetByID", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@MedicationID", medicationID);

                    await conn.OpenAsync();
                    using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                    {
                        var ordinals = GetMedicationOrdinals(reader);

                        if (await reader.ReadAsync())
                        {
                            medication = MapReaderToMedicationDTO(reader, ordinals);
                        }
                    }
                }
            }
            return medication;
        }

        public static async Task<List<MedicationDTO>> SearchMedicationDataAsync(MedicationDTO? m, int pageSize = 10, int offset = 0)
        {
            List<MedicationDTO> medicationList = new List<MedicationDTO>();

            using (SqlConnection conn = new SqlConnection(ConnectionConfig.ConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand("usp_Medication_Search", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@MedicationName", (object?)m?.MedicationName ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Category", (object?)m?.Category ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@DosageForm", (object?)m?.DosageForm ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Strength", (object?)m?.Strength ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Manufacturer", (object?)m?.Manufacturer ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Indication", (object?)m?.Indication ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Classification", (object?)m?.Classification ?? DBNull.Value);

                    cmd.Parameters.AddWithValue("@PageSize", pageSize);
                    cmd.Parameters.AddWithValue("@Offset", offset);

                    await conn.OpenAsync();
                    using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                    {
                        var ordinals = GetMedicationOrdinals(reader);

                        while (await reader.ReadAsync())
                        {
                            medicationList.Add(MapReaderToMedicationDTO(reader, ordinals));
                        }
                    }
                }
            }
            return medicationList;
        }

        public static async Task<List<MedicationDTO>> GetAllMedicationDataAsync(int pageSize = 10, int offset = 0)
        {
            List<MedicationDTO> medicationList = new List<MedicationDTO>();

            using (SqlConnection conn = new SqlConnection(ConnectionConfig.ConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand("usp_Medication_GetAll", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@PageSize", pageSize);
                    cmd.Parameters.AddWithValue("@Offset", offset);

                    await conn.OpenAsync();
                    using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                    {
                        var ordinals = GetMedicationOrdinals(reader);

                        while (await reader.ReadAsync())
                        {
                            medicationList.Add(MapReaderToMedicationDTO(reader, ordinals));
                        }
                    }
                }
            }
            return medicationList;
        }

        #region Helper Methods for Mapping & Ordinals

        private class MedicationOrdinals
        {
            public int MedicationIDOrd { get; set; }
            public int MedicationNameOrd { get; set; }
            public int CategoryOrd { get; set; }
            public int DosageFormOrd { get; set; }
            public int StrengthOrd { get; set; }
            public int ManufacturerOrd { get; set; }
            public int IndicationOrd { get; set; }
        }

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
                IndicationOrd = reader.GetOrdinal("Indication")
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
                Indication = reader.IsDBNull(ord.IndicationOrd) ? null : reader.GetString(ord.IndicationOrd)
            };
        }

        #endregion
    }
}