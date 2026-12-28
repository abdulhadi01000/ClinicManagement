using ClinicManagement.BusinessLogic.Helpers;
using ClinicManagement.BusinessLogic.Interfaces;
using ClinicManagement.DataAccess;
using ClinicManagement.DataAccess.Interfaces;
using ClinicManagement.DTO;

namespace ClinicManagement.BusinessLogic
{
    public class PaymentBLL(
        IPaymentDAL paymentDAL,
        IAppointmentBLL appointmentBLL,
        IPaymentMethodBLL paymentMethodBLL) : IPaymentBLL
    {
        private readonly IPaymentDAL _paymentDAL = paymentDAL ?? throw new ArgumentNullException(nameof(paymentDAL));
        private readonly IAppointmentBLL _appointmentBLL = appointmentBLL ?? throw new ArgumentNullException(nameof(appointmentBLL));
        private readonly IPaymentMethodBLL _paymentMethodBLL = paymentMethodBLL ?? throw new ArgumentNullException(nameof(paymentMethodBLL));

        public async Task<int?> AddAsync(PaymentDTO payment, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(payment);
            
            if (payment.Status == 0)
                payment.Status = PaymentDTO.enStatus.Paid;

            if (payment.Status != PaymentDTO.enStatus.Paid)
                throw new InvalidOperationException("New payments can only be created with 'Paid' status.");

            if (payment.PaymentDate == default)
                payment.PaymentDate = DateTime.Now;

            await ValidatePaymentAsync(payment, isNew: true, cancellationToken);

            return await _paymentDAL.AddAsync(payment, cancellationToken);
        }

        public async Task<bool> UpdateAsync(PaymentDTO payment, CancellationToken cancellationToken = default)
        {
            if (payment == null || payment.PaymentID <= 0)
                throw new ArgumentException("Invalid payment data or ID for update.", nameof(payment));

            PaymentDTO? existing = await _paymentDAL.GetByIDAsync(payment.PaymentID, cancellationToken) ??
                throw new KeyNotFoundException($"Payment with ID {payment.PaymentID} was not found.");

            if (existing.Status != PaymentDTO.enStatus.Paid)
                throw new InvalidOperationException($"Cannot modify a payment that is already '{existing.Status}'.");

            if (payment.Status != existing.Status)
                throw new InvalidOperationException("Use VoidAsync or RefundAsync to change the payment status.");

            if (existing.AppointmentID != payment.AppointmentID)
                throw new InvalidOperationException("Cannot change the appointment associated with an existing payment.");

            await ValidatePaymentAsync(payment, isNew: false, cancellationToken);

            return await _paymentDAL.UpdateAsync(payment, cancellationToken);
        }


        public async Task<bool> UpdateStatusAsync(int paymentID, PaymentDTO.enStatus newStatus, string? reason = null,CancellationToken cancellationToken = default)
        {
            if (paymentID <= 0)
                throw new ArgumentException("Invalid payment ID.", nameof(paymentID));

            if (!Enum.IsDefined(newStatus))
                throw new ArgumentException("Invalid payment status.", nameof(newStatus));

            PaymentDTO? existing = await _paymentDAL.GetByIDAsync(paymentID, cancellationToken) ??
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

                if (existing.Notes.Length > PaymentDTO.MaxNotesLength)
                    existing.Notes = existing.Notes[..PaymentDTO.MaxNotesLength];

                existing.Status = newStatus;
                return await _paymentDAL.UpdateAsync(existing, cancellationToken);
            }

            return await _paymentDAL.UpdateStatusAsync(paymentID, newStatus, cancellationToken);
        }

        public async Task<bool> VoidAsync(int paymentID, string reason, CancellationToken cancellationToken = default) =>
            await UpdateStatusAsync(paymentID, PaymentDTO.enStatus.Voided, reason, cancellationToken);

        public async Task<bool> RefundAsync(int paymentID, string? reason = null, CancellationToken cancellationToken = default) =>
            await UpdateStatusAsync(paymentID, PaymentDTO.enStatus.Refunded, reason, cancellationToken);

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

        public async Task<PaymentDTO?> GetByIDAsync(int paymentID, CancellationToken cancellationToken = default)
        {
            if (paymentID <= 0)
                return null;

            return await _paymentDAL.GetByIDAsync(paymentID, cancellationToken);
        }

        public async Task<List<PaymentDTO>> GetAllAsync(int pageSize = 10, int offset = 0, CancellationToken cancellationToken = default)
        {
            if (pageSize <= 0) pageSize = 10;
            if (offset < 0) offset = 0;

            return await _paymentDAL.GetAllAsync(pageSize, offset, cancellationToken);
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

        private async Task ValidatePaymentAsync(PaymentDTO payment, bool isNew, CancellationToken cancellationToken)
        {
            if (payment.AppointmentID <= 0)
                throw new ArgumentException("Appointment ID is required.");

            if (payment.PaymentMethodID <= 0)
                throw new ArgumentException("Payment method is required.");

            if (payment.AmountPaid <= 0)
                throw new ArgumentException("Amount paid must be greater than zero.");

            if (payment.PaymentDate > DateTime.Now)
                throw new ArgumentException("Payment date cannot be in the future.");

            payment.Notes = ValidationHelper.ValidateOptionalString(payment.Notes, "Notes", PaymentDTO.MaxNotesLength, trimOnly: false);

            AppointmentDTO? appointment = await _appointmentBLL.GetByIDAsync(payment.AppointmentID, cancellationToken) ??
                throw new KeyNotFoundException($"Appointment with ID {payment.AppointmentID} was not found.");

            if (isNew && appointment.Status is AppointmentDTO.enStatus.Canceled or AppointmentDTO.enStatus.NoShow)
                throw new InvalidOperationException($"Cannot record a payment for an appointment with status '{appointment.Status}'.");

            if (await _paymentMethodBLL.GetByIDAsync(payment.PaymentMethodID, cancellationToken) == null)
                throw new KeyNotFoundException($"Payment method with ID {payment.PaymentMethodID} was not found.");
        }
    }
}