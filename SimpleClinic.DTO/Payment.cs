namespace SimpleClinic.DTO
{
    public class Payment
    {
        public int PaymentID {set; get;}
        public int AppointmentID { set; get; }
        public Appointment? Appointment {set; get;}
        public DateTime PaymentDate {set; get;}
        public int PaymentMethodID { get; set; }
        public PaymentMethod? PaymentMethod {set; get;}
        public decimal AmountPaid {set; get;}
        public string? Notes { set; get; }
    }
}