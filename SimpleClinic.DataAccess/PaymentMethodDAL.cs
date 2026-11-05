using Microsoft.Data.SqlClient;
using SimpleClinic.DTO;
using System.Data;

namespace SimpleClinic.DataAccess
{
    public static class PaymentMethodDAL
    {
        public static async Task<PaymentMethodDTO?> GetPaymentMethodDataByIDAsync(int paymentMethodID)
        {
            PaymentMethodDTO? paymentMethod = null;

            using (SqlConnection conn = new SqlConnection(ConnectionConfig.ConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand("usp_PaymentMethod_GetByID", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@PaymentMethodID", paymentMethodID);

                    await conn.OpenAsync();
                    using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                    {
                        var ordinals = GetPaymentMethodOrdinals(reader);

                        if (await reader.ReadAsync())
                        {
                            paymentMethod = MapReaderToPaymentMethodDTO(reader, ordinals);
                        }
                    }
                }
            }
            return paymentMethod;
        }

        public static async Task<List<PaymentMethodDTO>> GetPaymentMethodAllDataAsync(int pageSize = 10, int offset = 0)
        {
            List<PaymentMethodDTO> paymentMethodList = new List<PaymentMethodDTO>();

            using (SqlConnection conn = new SqlConnection(ConnectionConfig.ConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand("usp_PaymentMethod_GetAll", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@PageSize", pageSize);
                    cmd.Parameters.AddWithValue("@Offset", offset);

                    await conn.OpenAsync();
                    using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                    {
                        var ordinals = GetPaymentMethodOrdinals(reader);

                        while (await reader.ReadAsync())
                        {
                            paymentMethodList.Add(MapReaderToPaymentMethodDTO(reader, ordinals));
                        }
                    }
                }
            }
            return paymentMethodList;
        }

        #region Helper Methods for Mapping & Ordinals

        private class PaymentMethodOrdinals
        {
            public int PaymentMethodID { get; set; }
            public int MethodName { get; set; }
        }

        private static PaymentMethodOrdinals GetPaymentMethodOrdinals(SqlDataReader reader)
        {
            return new PaymentMethodOrdinals
            {
                PaymentMethodID = reader.GetOrdinal("PaymentMethodID"),
                MethodName = reader.GetOrdinal("MethodName")
            };
        }

        private static PaymentMethodDTO MapReaderToPaymentMethodDTO(SqlDataReader reader, PaymentMethodOrdinals ord)
        {
            return new PaymentMethodDTO
            {
                PaymentMethodID = reader.GetInt32(ord.PaymentMethodID),
                MethodName = reader.GetString(ord.MethodName)
            };
        }

        #endregion
    }
}