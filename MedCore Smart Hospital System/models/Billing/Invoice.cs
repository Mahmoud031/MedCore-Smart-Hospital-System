namespace Hosptial_System.Models.Billing
{
    public class Invoice : BillingEntityBase
    {
        public int Id { get; set; }
        public int PatientId { get; set; }
        public int? AppointmentId { get; set; }
        public string InvoiceNumber { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime IssuedOn { get; set; }
        public DateTime DueOn { get; set; }
        public decimal Subtotal { get; set; }
        public decimal Tax { get; set; }
        public decimal Total { get; set; }
        public string Status { get; set; } = "Pending";

        public List<InvoiceLineItem> Items { get; set; } = new();
        public List<Payment> Payments { get; set; } = new();
    }
}
