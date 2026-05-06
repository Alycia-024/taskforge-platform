using Microsoft.EntityFrameworkCore;
using TaskForge.Backend.Models;

namespace TaskForge.API.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }


        public DbSet<Contractor> Contractors { get; set; }
        public DbSet<ContractorPortfolio> ContractorPortfolios { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Interaction> Interactions { get; set; }
        public DbSet<AdminUser> AdminUsers { get; set; }
        public DbSet<ContractorReference> ContractorReferences { get; set; }
        public DbSet<FollowUpLog> FollowUpLogs { get; set; }
        public DbSet<AdminAuditLog> AdminAuditLogs { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Contractor
           
            modelBuilder.Entity<Contractor>(entity =>
            {
                entity.HasKey(c => c.ContractorId);

                entity.Property(c => c.BusinessName)
                    .IsRequired()
                    .HasMaxLength(200);

                entity.Property(c => c.ContactPerson)
                    .IsRequired()
                    .HasMaxLength(150);

                entity.Property(c => c.Phone)
                    .IsRequired()
                    .HasMaxLength(20);

                entity.Property(c => c.Email)
                    .IsRequired()
                    .HasMaxLength(150);

                entity.Property(c => c.Region)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(c => c.ProjectCategory)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(c => c.Services)
                    .HasMaxLength(500);

                entity.HasIndex(c => c.Email)
                    .IsUnique();

                entity.Property(c => c.IsApproved)
                    .HasDefaultValue(false);

                entity.Property(c => c.IsActive)
                    .HasDefaultValue(true);

                entity.Property(c => c.DateJoined)
                    .HasDefaultValueSql("GETUTCDATE()");

            });

            modelBuilder.Entity<ContractorReference>()
                 .HasOne(r => r.Contractor)
                 .WithMany(c => c.References)
                 .HasForeignKey(r => r.ContractorId);


            // Contractor Portfolio

            modelBuilder.Entity<ContractorPortfolio>(entity =>
            {
                entity.HasKey(p => p.PortfolioId);

                entity.Property(p => p.ImageUrl)
                    .IsRequired()
                    .HasMaxLength(500);

                entity.Property(p => p.Description)
                    .HasMaxLength(300);

                entity.Property(p => p.UploadedAt)
                    .HasDefaultValueSql("GETUTCDATE()");

                entity.HasOne(p => p.Contractor)
                    .WithMany(c => c.Portfolios)
                    .HasForeignKey(p => p.ContractorId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            
            // Customer
           
            modelBuilder.Entity<Customer>(entity =>
            {
                entity.HasKey(c => c.CustomerId);

                entity.Property(c => c.Name)
                    .IsRequired()
                    .HasMaxLength(150);

                entity.Property(c => c.Phone)
                    .HasMaxLength(20);

                entity.Property(c => c.Email)
                    .HasMaxLength(150);

                entity.Property(c => c.Region)
                    .HasMaxLength(100);

                entity.Property(c => c.CreatedAt)
                    .HasDefaultValueSql("GETUTCDATE()");
            });

           
            // Interaction
            
            modelBuilder.Entity<Interaction>(entity =>
            {
                entity.HasKey(i => i.InteractionId);

                entity.Property(i => i.InteractionType)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(i => i.Status)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(i => i.CreatedAt)
                    .HasDefaultValueSql("GETUTCDATE()");

                entity.Property(i => i.Notes)
                    .HasMaxLength(500);

                entity.HasOne(i => i.Customer)
                    .WithMany()
                    .HasForeignKey(i => i.CustomerId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(i => i.Contractor)
                    .WithMany()
                    .HasForeignKey(i => i.ContractorId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasIndex(i => new { i.CustomerId, i.ContractorId });
            });

            // Admin User
            
            modelBuilder.Entity<AdminUser>(entity =>
            {
                entity.HasKey(a => a.AdminUserId);

                entity.Property(a => a.Name)
                    .IsRequired()
                    .HasMaxLength(150);

                entity.Property(a => a.Email)
                    .IsRequired()
                    .HasMaxLength(150);

                
                entity.HasIndex(a => a.Email)
                    .IsUnique();
            });
        }
    }
}
