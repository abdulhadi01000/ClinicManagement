namespace ClinicManagement.DTO
{
    public class PaymentDTO
    {
        public int PaymentID { get; set; }
        public int AppointmentID { get; set; }
        public AppointmentDTO? Appointment { get; set; }
        public DateTime PaymentDate { get; set; }
        public int PaymentMethodID { get; set; }
        public PaymentMethodDTO? PaymentMethod { get; set; }
        public decimal AmountPaid { get; set; }
        public enum enStatus { Paid = 1, Voided = 2, Refunded = 3 }
        public enStatus Status { get; set; }
        public string? Notes { get; set; }

        public const int MaxNotesLength = 200;
    }
}