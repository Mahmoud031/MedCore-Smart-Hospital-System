namespace Hosptial_System.Models.Billing
{
    public class Payment : BillingEntityBase
    {
        public int Id { get; set; }
        public int PatientId { get; set; }
        public int InvoiceId { get; set; }
        public int PaymentMethodId { get; set; }
        public string ReferenceNumber { get; set; } = string.Empty;
        public DateTime PaidOn { get; set; }
        public decimal Amount { get; set; }

        public Invoice Invoice { get; set; } = null!;
        public PaymentMethod PaymentMethod { get; set; } = null!;
    }
}
