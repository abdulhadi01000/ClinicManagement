using ClinicManagement.DTO;

namespace ClinicManagement.BusinessLogic.Interfaces
{
    public interface IPaymentBLL
    {
        Task<int?> AddAsync(PaymentDTO payment, CancellationToken cancellationToken = default);
        Task<bool> UpdateAsync(PaymentDTO payment, CancellationToken cancellationToken = default);

        Task<bool> UpdateStatusAsync(int paymentID, PaymentDTO.enStatus status, string? reason = null, CancellationToken cancellationToken = default);
        Task<bool> VoidAsync(int paymentID, string reason, CancellationToken cancellationToken = default);
        Task<bool> RefundAsync(int paymentID, string? reason = null, CancellationToken cancellationToken = default);

        bool CanTransitionTo(PaymentDTO payment, PaymentDTO.enStatus newStatus, out string? reason);

        Task<PaymentDTO?> GetByIDAsync(int paymentID, CancellationToken cancellationToken = default);
        Task<List<PaymentDTO>> GetAllAsync(int pageSize = 10, int offset = 0, CancellationToken cancellationToken = default);
    }
}