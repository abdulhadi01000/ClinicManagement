using SimpleClinic.BusinessLogic.Interfaces;
using SimpleClinic.DataAccess.Interfaces;
using SimpleClinic.DTO;

namespace SimpleClinic.BusinessLogic
{
    public class PaymentMethodBLL(IPaymentMethodDAL paymentMethodDAL) : IPaymentMethodBLL
    {
        private readonly IPaymentMethodDAL _paymentMethodDAL = paymentMethodDAL ?? throw new ArgumentNullException(nameof(paymentMethodDAL));
        public async Task<PaymentMethodDTO?> GetByIDAsync(int paymentMethodID, CancellationToken cancellationToken = default)
        {
            if (paymentMethodID <= 0) return null;

            return await _paymentMethodDAL.GetByIDAsync(paymentMethodID, cancellationToken);
        }

        public async Task<List<PaymentMethodDTO>> GetAllAsync(int pageSize = 10, int offset = 0, CancellationToken cancellationToken = default)
        {
            if (pageSize <= 0) pageSize = 10;
            if (offset < 0) offset = 0;

            return await _paymentMethodDAL.GetAllAsync(pageSize, offset, cancellationToken);
        }
    }
}