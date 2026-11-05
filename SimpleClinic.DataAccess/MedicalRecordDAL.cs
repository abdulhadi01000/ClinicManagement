using Microsoft.Data.SqlClient;
using SimpleClinic.DTO;
using System.Data;

namespace SimpleClinic.DataAccess
{
    public static class MedicalRecordDAL
    {
        public static async Task<int> AddMedicalRecordAsync(MedicalRecordDTO record)
        {
            int newMedicalRecordID = -1;

            using (SqlConnection conn = new SqlConnection(ConnectionConfig.ConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand("usp_MedicalRecord_Add", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@AppointmentID", record.AppointmentID);
                    cmd.Parameters.AddWithValue("@Description", (object?)record.Description ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Diagnosis", (object?)record.Diagnosis ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Notes", (object?)record.Notes ?? DBNull.Value);

                    SqlParameter outID = new SqlParameter("@NewMedicalRecordID", SqlDbType.Int)
                    {
                        Direction = ParameterDirection.Output
                    };
                    cmd.Parameters.Add(outID);

                    await conn.OpenAsync();
                    await cmd.ExecuteNonQueryAsync();

                    if (outID.Value != DBNull.Value)
                    {
                        newMedicalRecordID = Convert.ToInt32(outID.Value);
                    }
                }
            }
            return newMedicalRecordID;
        }

        public static async Task<bool> UpdateMedicalRecordAsync(MedicalRecordDTO record)
        {
            int rowsAffected = 0;

            using (SqlConnection conn = new SqlConnection(ConnectionConfig.ConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand("usp_MedicalRecord_Update", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@MedicalRecordID", record.MedicalRecordID);
                    cmd.Parameters.AddWithValue("@AppointmentID", record.AppointmentID);
                    cmd.Parameters.AddWithValue("@Description", (object?)record.Description ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Diagnosis", (object?)record.Diagnosis ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Notes", (object?)record.Notes ?? DBNull.Value);

                    await conn.OpenAsync();
                    rowsAffected = await cmd.ExecuteNonQueryAsync();
                }
            }
            return rowsAffected > 0;
        }

        public static async Task<MedicalRecordDTO?> GetMedicalRecordByIDAsync(int medicalRecordID)
        {
            MedicalRecordDTO? record = null;

            using (SqlConnection conn = new SqlConnection(ConnectionConfig.ConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand("usp_MedicalRecord_GetByID", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@MedicalRecordID", medicalRecordID);

                    await conn.OpenAsync();
                    using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                    {
                        var ordinals = GetMedicalRecordOrdinals(reader);

                        if (await reader.ReadAsync())
                        {
                            record = MapReaderToMedicalRecordDTO(reader, ordinals);
                        }
                    }
                }
            }
            return record;
        }

        public static async Task<List<MedicalRecordDTO>> GetAllMedicalRecordsAsync(int pageSize = 10, int offset = 0)
        {
            List<MedicalRecordDTO> recordList = new List<MedicalRecordDTO>();

            using (SqlConnection conn = new SqlConnection(ConnectionConfig.ConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand("usp_MedicalRecord_GetAll", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@PageSize", pageSize);
                    cmd.Parameters.AddWithValue("@Offset", offset);

                    await conn.OpenAsync();
                    using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                    {
                        var ordinals = GetMedicalRecordOrdinals(reader);

                        while (await reader.ReadAsync())
                        {
                            recordList.Add(MapReaderToMedicalRecordDTO(reader, ordinals));
                        }
                    }
                }
            }
            return recordList;
        }

        #region Helper Methods for Mapping & Ordinals

        private class MedicalRecordOrdinals
        {
            public int MedicalRecordID { get; set; }
            public int AppointmentID { get; set; }
            public int Description { get; set; }
            public int Diagnosis { get; set; }
            public int Notes { get; set; }
        }

        private static MedicalRecordOrdinals GetMedicalRecordOrdinals(SqlDataReader reader)
        {
            return new MedicalRecordOrdinals
            {
                MedicalRecordID = reader.GetOrdinal("MedicalRecordID"),
                AppointmentID = reader.GetOrdinal("AppointmentID"),
                Description = reader.GetOrdinal("Description"),
                Diagnosis = reader.GetOrdinal("Diagnosis"),
                Notes = reader.GetOrdinal("Notes")
            };
        }

        private static MedicalRecordDTO MapReaderToMedicalRecordDTO(SqlDataReader reader, MedicalRecordOrdinals ord)
        {
            return new MedicalRecordDTO
            {
                MedicalRecordID = reader.GetInt32(ord.MedicalRecordID),
                AppointmentID = reader.GetInt32(ord.AppointmentID),
                Description = reader.IsDBNull(ord.Description) ? null : reader.GetString(ord.Description),
                Diagnosis = reader.IsDBNull(ord.Diagnosis) ? null : reader.GetString(ord.Diagnosis),
                Notes = reader.IsDBNull(ord.Notes) ? null : reader.GetString(ord.Notes)
            };
        }

        #endregion
    }
}