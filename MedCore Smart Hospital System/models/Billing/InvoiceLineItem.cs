namespace Hosptial_System.Models.Billing
{
    public class InvoiceLineItem : BillingEntityBase
    {
        public int Id { get; set; }
        public int InvoiceId { get; set; }
        public string Label { get; set; } = string.Empty;
        public decimal Amount { get; set; }

        public Invoice Invoice { get; set; } = null!;
    }
}
