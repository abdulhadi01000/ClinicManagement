namespace SimpleClinic.DTO
{
    public class PaymentDTO
    {
        public int PaymentID {set; get;}
        public int AppointmentID { set; get; }
        public AppointmentDTO? Appointment {set; get;}
        public DateTime PaymentDate {set; get;}
        public int PaymentMethodID { get; set; }
        public PaymentMethodDTO? PaymentMethod {set; get;}
        public decimal AmountPaid {set; get;}
        public string? Notes { set; get; }
    }
}