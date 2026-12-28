namespace ClinicManagement.DTO
{
    public class PaymentMethodDTO
    {
        public int PaymentMethodID { get; set; }
        public string? MethodName { get; set; }

        public const int MaxMethodNameLength = 20;
    }
}