using SimpleClinic.DTO;

namespace SimpleClinic.BusinessLogic.Interfaces
{
    public interface IPaymentMethodBLL
    {
        Task<PaymentMethodDTO?> GetByIDAsync(int paymentMethodID);
        Task<List<PaymentMethodDTO>> GetAllAsync(
            int pageSize,
            int offset
            );
    }
}
