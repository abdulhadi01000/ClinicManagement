using SimpleClinic.DTO;

namespace SimpleClinic.BusinessLogic.Interfaces
{
    public interface IPaymentBLL
    {
        Task<int?> AddAsync(PaymentDTO payment);
        Task<bool> UpdateAsync(PaymentDTO payment);

        Task<bool> UpdateStatusAsync(int paymentID, PaymentDTO.enStatus status, string? reason = null);
        Task<bool> VoidAsync(int paymentID, string reason);
        Task<bool> RefundAsync(int paymentID, string? reason = null);

        bool CanTransitionTo(PaymentDTO payment, PaymentDTO.enStatus newStatus, out string? reason);

        Task<PaymentDTO?> GetByIDAsync(int paymentID);
        Task<List<PaymentDTO>> GetAllAsync(int pageSize = 10, int offset = 0);

    }
}