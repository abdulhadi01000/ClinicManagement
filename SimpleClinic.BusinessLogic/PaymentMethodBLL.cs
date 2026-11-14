using SimpleClinic.BusinessLogic.Interfaces;
using SimpleClinic.DataAccess;
using SimpleClinic.DTO;

namespace SimpleClinic.BusinessLogic
{
    public class PaymentMethodBLL : IPaymentMethodBLL
    {
        public async Task<PaymentMethodDTO?> GetByIDAsync(int paymentMethodID)
        {
            if (paymentMethodID <= 0) return null;

            return await PaymentMethodDAL.GetPaymentMethodDataByIDAsync(paymentMethodID);
        }

        public async Task<List<PaymentMethodDTO>> GetAllAsync(int pageSize = 10, int offset = 0)
        {
            if (pageSize <= 0) pageSize = 10;
            if (offset < 0) offset = 0;

            return await PaymentMethodDAL.GetPaymentMethodAllDataAsync(pageSize, offset);
        }
    }
}