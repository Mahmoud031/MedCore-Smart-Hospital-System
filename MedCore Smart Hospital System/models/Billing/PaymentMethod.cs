namespace Hosptial_System.Models.Billing
{
    public class PaymentMethod : BillingEntityBase
    {
        public int Id { get; set; }
        public int PatientId { get; set; }
        public string Brand { get; set; } = string.Empty;
        public string Last4 { get; set; } = string.Empty;
        public string Expiry { get; set; } = string.Empty;
        public bool IsDefault { get; set; }

        public List<Payment> Payments { get; set; } = new();
    }
}
