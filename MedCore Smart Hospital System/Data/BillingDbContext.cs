using Hosptial_System.Models.Billing;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Hosptial_System.Data
{
    public class BillingDbContext : DbContext
    {
        public BillingDbContext(DbContextOptions<BillingDbContext> options) : base(options)
        {
        }

        public DbSet<Invoice> Invoices => Set<Invoice>();
        public DbSet<InvoiceLineItem> InvoiceLineItems => Set<InvoiceLineItem>();
        public DbSet<PaymentMethod> PaymentMethods => Set<PaymentMethod>();
        public DbSet<Payment> Payments => Set<Payment>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Invoice>(entity =>
            {
                entity.Property(i => i.InvoiceNumber).HasMaxLength(32).IsRequired();
                entity.Property(i => i.Description).HasMaxLength(200).IsRequired();
                entity.Property(i => i.Status).HasMaxLength(20).IsRequired();
                entity.Property(i => i.Subtotal).HasColumnType("decimal(18,2)");
                entity.Property(i => i.Tax).HasColumnType("decimal(18,2)");
                entity.Property(i => i.Total).HasColumnType("decimal(18,2)");
                entity.HasIndex(i => new { i.PatientId, i.InvoiceNumber }).IsUnique();
                entity.HasIndex(i => i.AppointmentId);
            });

            modelBuilder.Entity<InvoiceLineItem>(entity =>
            {
                entity.Property(i => i.Label).HasMaxLength(150).IsRequired();
                entity.Property(i => i.Amount).HasColumnType("decimal(18,2)");
                entity.HasOne(i => i.Invoice)
                    .WithMany(i => i.Items)
                    .HasForeignKey(i => i.InvoiceId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<PaymentMethod>(entity =>
            {
                entity.Property(pm => pm.Brand).HasMaxLength(30).IsRequired();
                entity.Property(pm => pm.Last4).HasMaxLength(4).IsRequired();
                entity.Property(pm => pm.Expiry).HasMaxLength(5).IsRequired();
            });

            modelBuilder.Entity<Payment>(entity =>
            {
                entity.Property(p => p.ReferenceNumber).HasMaxLength(24).IsRequired();
                entity.Property(p => p.Amount).HasColumnType("decimal(18,2)");
                entity.HasOne(p => p.Invoice)
                    .WithMany(i => i.Payments)
                    .HasForeignKey(p => p.InvoiceId)
                    .OnDelete(DeleteBehavior.Restrict);
                entity.HasOne(p => p.PaymentMethod)
                    .WithMany(pm => pm.Payments)
                    .HasForeignKey(p => p.PaymentMethodId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            ApplySoftDeleteGlobalFilter(modelBuilder);
        }

        private static void ApplySoftDeleteGlobalFilter(ModelBuilder modelBuilder)
        {
            foreach (var entityType in modelBuilder.Model.GetEntityTypes())
            {
                if (entityType.BaseType != null)
                    continue;

                if (entityType.ClrType.GetProperty(nameof(BillingEntityBase.IsDeleted)) == null)
                    continue;

                var parameter = Expression.Parameter(entityType.ClrType, "e");
                var isDeletedProperty = Expression.Property(parameter, nameof(BillingEntityBase.IsDeleted));
                var compareExpression = Expression.Equal(isDeletedProperty, Expression.Constant(false));
                var lambda = Expression.Lambda(compareExpression, parameter);

                modelBuilder.Entity(entityType.ClrType).HasQueryFilter(lambda);
            }
        }

        public override int SaveChanges()
        {
            HandleAuditAndSoftDelete();
            return base.SaveChanges();
        }

        public override int SaveChanges(bool acceptAllChangesOnSuccess)
        {
            HandleAuditAndSoftDelete();
            return base.SaveChanges(acceptAllChangesOnSuccess);
        }

        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            HandleAuditAndSoftDelete();
            return base.SaveChangesAsync(cancellationToken);
        }

        public override Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess, CancellationToken cancellationToken = default)
        {
            HandleAuditAndSoftDelete();
            return base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
        }

        private void HandleAuditAndSoftDelete()
        {
            var entries = ChangeTracker.Entries()
                .Where(e => e.State == EntityState.Added ||
                            e.State == EntityState.Modified ||
                            e.State == EntityState.Deleted);

            foreach (var entry in entries)
            {
                if (entry.Metadata.FindProperty(nameof(BillingEntityBase.LastModified)) != null)
                    entry.Property(nameof(BillingEntityBase.LastModified)).CurrentValue = DateTime.UtcNow;

                if (entry.State == EntityState.Added &&
                    entry.Metadata.FindProperty(nameof(BillingEntityBase.CreatedAt)) != null)
                {
                    entry.Property(nameof(BillingEntityBase.CreatedAt)).CurrentValue = DateTime.UtcNow;
                }

                if (entry.State == EntityState.Deleted &&
                    entry.Metadata.FindProperty(nameof(BillingEntityBase.IsDeleted)) != null)
                {
                    entry.State = EntityState.Modified;
                    entry.Property(nameof(BillingEntityBase.IsDeleted)).CurrentValue = true;
                }
            }
        }
    }
}
