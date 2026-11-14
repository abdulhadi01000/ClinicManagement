using SimpleClinic.DTO;

namespace SimpleClinic.BusinessLogic.Interfaces
{
    public interface IPaymentBLL
    {
        Task<int?> AddAsync(PaymentDTO payment);
        Task<bool> UpdateAsync(PaymentDTO payment);
        Task<bool> DeleteAsync(int paymentID);
        Task<PaymentDTO?> GetByIDAsync(int paymentID);
        Task<List<PaymentDTO>> GetAllAsync(int pageSize, int offset);
    }
}