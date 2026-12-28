using ClinicManagement.DTO;

namespace ClinicManagement.DataAccess.Interfaces
{
    public interface IPaymentDAL
    {
        Task<int?> AddAsync(PaymentDTO payment, CancellationToken cancellationToken = default);
        Task<bool> UpdateAsync(PaymentDTO payment, CancellationToken cancellationToken = default);
        Task<bool> UpdateStatusAsync(int paymentID, PaymentDTO.enStatus status, CancellationToken cancellationToken = default);
        Task<PaymentDTO?> GetByIDAsync(int paymentID, CancellationToken cancellationToken = default);
        Task<List<PaymentDTO>> GetAllAsync(int pageSize = 10, int offset = 0, CancellationToken cancellationToken = default);
    }
}