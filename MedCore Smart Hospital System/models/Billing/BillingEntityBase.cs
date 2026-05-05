namespace Hosptial_System.Models.Billing
{
    public abstract class BillingEntityBase
    {
        public bool IsDeleted { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime LastModified { get; set; }
    }
}
