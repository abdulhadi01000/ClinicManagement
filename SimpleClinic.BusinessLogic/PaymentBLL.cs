using SimpleClinic.DTO;
using SimpleClinic.DataAccess;
using SimpleClinic.BusinessLogic.Interfaces;
using SimpleClinic.BusinessLogic.Helpers;

namespace SimpleClinic.BusinessLogic
{
    public class PaymentBLL(IAppointmentBLL appointmentBLL, IPaymentMethodBLL paymentMethodBLL) : IPaymentBLL
    {
        private readonly IAppointmentBLL _appointmentBLL = appointmentBLL ?? throw new ArgumentNullException(nameof(appointmentBLL));
        private readonly IPaymentMethodBLL _paymentMethodBLL = paymentMethodBLL ?? throw new ArgumentNullException(nameof(paymentMethodBLL));

        public async Task<int?> AddAsync(PaymentDTO payment)
        {
            if (payment == null)
                throw new ArgumentNullException(nameof(payment), "Payment data cannot be null.");

            if (payment.Status == 0)
                payment.Status = PaymentDTO.enStatus.Paid;

            if (payment.Status != PaymentDTO.enStatus.Paid)
                throw new InvalidOperationException("New payments can only be created with 'Paid' status.");

            if (payment.PaymentDate == default)
                payment.PaymentDate = DateTime.Now;

            await ValidatePaymentAsync(payment, isNew: true);

            return await PaymentDAL.AddPaymentAsync(payment);
        }

        public async Task<bool> UpdateAsync(PaymentDTO payment)
        {
            if (payment == null || payment.PaymentID <= 0)
                throw new ArgumentException("Payment data cannot be null.", nameof(payment));

            PaymentDTO? existing = await PaymentDAL.GetPaymentByIDAsync(payment.PaymentID) ??
                throw new KeyNotFoundException($"Payment with ID {payment.PaymentID} was not found.");

            if (existing.Status != PaymentDTO.enStatus.Paid)
                throw new InvalidOperationException($"Cannot modify a payment that is already '{existing.Status}'.");

            if (payment.Status != existing.Status)
                throw new InvalidOperationException("Use VoidAsync or RefundAsync to change the payment status.");

            if (existing.AppointmentID != payment.AppointmentID)
                throw new InvalidOperationException($"Cannot change the appointment associated with an existing payment.");

            await ValidatePaymentAsync(payment, isNew: false);

            return await PaymentDAL.UpdatePaymentAsync(payment);
        }


        public async Task<bool> UpdateStatusAsync(int paymentID, PaymentDTO.enStatus newStatus, string? reason = null)
        {
            if (paymentID <= 0)
                throw new ArgumentException("Invalid payment ID.", nameof(paymentID));

            if (!Enum.IsDefined(newStatus))
                throw new ArgumentException("Invalid payment status.", nameof(newStatus));

            PaymentDTO? existing = await PaymentDAL.GetPaymentByIDAsync(paymentID) ??
                throw new KeyNotFoundException($"Payment with ID {paymentID} was not found.");

            if (existing.Status == newStatus)
                return true;

            if (!TryValidateStatusTransition(existing, newStatus, out string? errorMsg))
                throw new InvalidOperationException(errorMsg);

            if (newStatus == PaymentDTO.enStatus.Voided && string.IsNullOrWhiteSpace(reason))
                throw new ArgumentException("A reason is required when voiding a payment.", nameof(reason));

            if (!string.IsNullOrWhiteSpace(reason))
            {
                string formatedReason = $"[{newStatus}:{reason.NormalizeSpaces()}]";

                existing.Notes = string.IsNullOrWhiteSpace(existing.Notes) ?
                    formatedReason :
                    $"{existing.Notes}\n{formatedReason}";

                ///TODO LATER: CHANGE THE HARD LEN TO GET MAX LEN FROM DTOs CLASS
                if (existing.Notes.Length > 200) existing.Notes = existing.Notes[..200];

                existing.Status = newStatus;
                return await PaymentDAL.UpdatePaymentAsync(existing);
            }

            return await PaymentDAL.UpdatePaymentStatusAsync(paymentID, (int)newStatus);
        }

        public async Task<bool> VoidAsync(int paymentID, string reason) =>
           await UpdateStatusAsync(paymentID, PaymentDTO.enStatus.Voided, reason);

        public async Task<bool> RefundAsync(int paymentID, string? reason = null) =>
           await UpdateStatusAsync(paymentID, PaymentDTO.enStatus.Refunded, reason);

        public bool CanTransitionTo(PaymentDTO payment, PaymentDTO.enStatus newStatus, out string? reason)
        {
            if (payment == null)
            {
                reason = "Payment data is missing.";
                return false;
            }

            if (!Enum.IsDefined(newStatus))
            {
                reason = "Invalid payment status.";
                return false;
            }

            return TryValidateStatusTransition(payment, newStatus, out reason);
        }


        public async Task<PaymentDTO?> GetByIDAsync(int paymentID)
        {
            if (paymentID <= 0)
                return null;

            return await PaymentDAL.GetPaymentByIDAsync(paymentID);
        }
        
        public async Task<List<PaymentDTO>> GetAllAsync(int pageSize = 10, int offset = 0)
        {
            if (pageSize <= 0) pageSize = 10;
            if (offset < 0) offset = 0;

            return await PaymentDAL.GetAllPaymentsAsync(pageSize, offset);
        }


        private static bool TryValidateStatusTransition(
            PaymentDTO existing,
            PaymentDTO.enStatus newStatus,
            out string? errorMsg
            )
        {
            bool isAllowed = (existing.Status, newStatus) switch
            {
                (PaymentDTO.enStatus.Paid, PaymentDTO.enStatus.Voided) => true,
                (PaymentDTO.enStatus.Paid, PaymentDTO.enStatus.Refunded) => true,
                _ => false
            };

            if (!isAllowed)
            {
                errorMsg = $"Cannot transition payment status from '{existing.Status}' to '{newStatus}'.";
                return false;
            }

            errorMsg = null;
            return true;
        }

        private async Task ValidatePaymentAsync(PaymentDTO payment, bool isNew)
        {
            if (payment.AppointmentID <= 0)
                throw new ArgumentException("Appointment ID is required.");

            if (payment.PaymentMethodID <= 0)
                throw new ArgumentException("Payment method is required.");

            if (payment.AmountPaid <= 0)

                throw new ArgumentException("Amount paid must be greater than zero.");

            if (payment.PaymentDate > DateTime.Now)
                throw new ArgumentException("Payment date cannot be in the future.");

            payment.Notes = string.IsNullOrWhiteSpace(payment.Notes) ? null : payment.Notes.NormalizeSpaces();

            ///TODO: CHECK IF NOTES LENGTH UNDER THE LIMIT AFTER ADDING MAX LEN TO EVERY DTO CLASS
            if (payment.Notes?.Length > 200)
                throw new ArgumentException("Notes cannot exceed 200 characters."); 

            AppointmentDTO? appointment = await _appointmentBLL.GetByIDAsync(payment.AppointmentID) ??
                throw new KeyNotFoundException($"Appointment with ID {payment.AppointmentID} was not found.");

            if (isNew && appointment.Status is AppointmentDTO.enStatus.Canceled or AppointmentDTO.enStatus.NoShow)
                throw new InvalidOperationException($"Cannot record a payment for an appointment with status '{appointment.Status}'.");

            if (await _paymentMethodBLL.GetByIDAsync(payment.PaymentMethodID) == null)
                throw new KeyNotFoundException($"Payment method with ID {payment.PaymentMethodID} was not found.");
        }
    }
}