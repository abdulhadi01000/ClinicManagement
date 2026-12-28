using Microsoft.Data.SqlClient;
using ClinicManagement.DataAccess.Interfaces;
using ClinicManagement.DTO;

namespace ClinicManagement.DataAccess
{
    internal class PaymentMethodDAL(string? connectionString = null) : IPaymentMethodDAL
    {
        private readonly string _connectionString = connectionString ?? ConnectionConfig.ConnectionString;

        public async Task<PaymentMethodDTO?> GetByIDAsync(int paymentMethodID, CancellationToken cancellationToken = default)
        {
            await using SqlConnection conn = new(_connectionString);
            await using SqlCommand cmd = new("usp_PaymentMethod_GetByID", conn)
            {
                CommandType = CommandType.StoredProcedure
            };
            cmd.Parameters.Add("@PaymentMethodID", SqlDbType.Int).Value = paymentMethodID;

            await conn.OpenAsync(cancellationToken);
            await using SqlDataReader reader = await cmd.ExecuteReaderAsync(
                CommandBehavior.SingleRow | CommandBehavior.SequentialAccess,
                cancellationToken);

            if (await reader.ReadAsync(cancellationToken))
            {
                PaymentMethodOrdinals ord = GetPaymentMethodOrdinals(reader);
                return MapReaderToPaymentMethodDTO(reader, ord);
            }

            return null;
        }

        public async Task<List<PaymentMethodDTO>> GetAllAsync(int pageSize = 10, int offset = 0, CancellationToken cancellationToken = default)
        {
            List<PaymentMethodDTO> paymentMethodList = new(pageSize > 0 ? pageSize : 10);

            await using SqlConnection conn = new(_connectionString);
            await using SqlCommand cmd = new("usp_PaymentMethod_GetAll", conn)
            {
                CommandType = CommandType.StoredProcedure
            };
            cmd.Parameters.Add("@PageSize", SqlDbType.Int).Value = pageSize;
            cmd.Parameters.Add("@Offset", SqlDbType.Int).Value = offset;

            await conn.OpenAsync(cancellationToken);
            await using SqlDataReader reader = await cmd.ExecuteReaderAsync(
                CommandBehavior.SequentialAccess,
                cancellationToken);

            PaymentMethodOrdinals ord = GetPaymentMethodOrdinals(reader);
            while (await reader.ReadAsync(cancellationToken))
            {
                paymentMethodList.Add(MapReaderToPaymentMethodDTO(reader, ord));
            }

            return paymentMethodList;
        }

        #region Helper Methods for Mapping & Ordinals

        private readonly record struct PaymentMethodOrdinals(
            int PaymentMethodIDOrd,
            int MethodNameOrd);

        private static PaymentMethodOrdinals GetPaymentMethodOrdinals(SqlDataReader reader)
        {
            return new PaymentMethodOrdinals(
                reader.GetOrdinal("PaymentMethodID"),
                reader.GetOrdinal("MethodName"));
        }

        private static PaymentMethodDTO MapReaderToPaymentMethodDTO(SqlDataReader reader, PaymentMethodOrdinals ord)
        {
            return new PaymentMethodDTO
            {
                PaymentMethodID = reader.GetInt32(ord.PaymentMethodIDOrd),
                MethodName = reader.GetString(ord.MethodNameOrd)
            };
        }

        #endregion
    }
}