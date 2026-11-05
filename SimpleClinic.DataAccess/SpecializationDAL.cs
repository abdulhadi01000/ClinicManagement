using Microsoft.Data.SqlClient;
using SimpleClinic.DTO;
using System.Data;

namespace SimpleClinic.DataAccess
{
    public static class SpecializationDAL
    {

        public static async Task<SpecializationDTO?> GetSpecializationDataByIDAsync(int SpecializationID)
        {
            SpecializationDTO? s = null;

            using (SqlConnection conn = new SqlConnection(ConnectionConfig.ConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand("usp_Specialization_GetByID", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@SpecializationID", SpecializationID);

                    try
                    {
                        await conn.OpenAsync();
                        using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                        {
                            //Specialization Data
                            int dSpecializationIDOrd = reader.GetOrdinal("SpecializationID");
                            int dSpecializationNameOrd = reader.GetOrdinal("SpecializationName");

                            if (await reader.ReadAsync())
                            {
                                s = new SpecializationDTO
                                {
                                    SpecializationID = reader.GetInt32(dSpecializationIDOrd),
                                    SpecializationName = reader.GetString(dSpecializationNameOrd)
                                };
                            }
                        }
                    }
                    catch
                    {
                        throw;
                    }
                }
            }
            return s;
        }

        public static async Task<List<SpecializationDTO>> GetAllSpecializationDataAsync(int pageSize = 10, int offset = 0)
        {
            List<SpecializationDTO> specializationList = new List<SpecializationDTO>();

            using (SqlConnection conn = new SqlConnection(ConnectionConfig.ConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand("usp_Specialization_GetAll", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@PageSize", pageSize);
                    cmd.Parameters.AddWithValue("@Offset", offset);

                    try
                    {
                        await conn.OpenAsync();
                        using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                        {
                            //Specialization Data
                            int dSpecializationIDOrd = reader.GetOrdinal("SpecializationID");
                            int dSpecializationNameOrd = reader.GetOrdinal("SpecializationName");

                            while (await reader.ReadAsync())
                            {
                                specializationList.Add(
                                    new SpecializationDTO
                                    {
                                        SpecializationID = reader.GetInt32(dSpecializationIDOrd),
                                        SpecializationName = reader.GetString(dSpecializationNameOrd)
                                    });
                            }
                        }
                    }
                    catch
                    {
                        throw;
                    }
                }
            }
            return specializationList;
        }
    }
}
