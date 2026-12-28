using ClinicManagement.DTO;

namespace ClinicManagement.BusinessLogic.Interfaces
{
    public interface IPaymentMethodBLL
    {
        Task<PaymentMethodDTO?> GetByIDAsync(int paymentMethodID, CancellationToken cancellationToken = default);
        Task<List<PaymentMethodDTO>> GetAllAsync(
            int pageSize = 10,
            int offset = 0,
            CancellationToken cancellationToken = default);
    }
}
