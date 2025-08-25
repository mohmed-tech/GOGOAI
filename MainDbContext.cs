using FixoraBackend.Data;
using FixoraBackend.DTOs;
using FixoraBackend.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;

public class MainDbContext : IdentityDbContext<ApplicationUser>
{
    public MainDbContext(DbContextOptions<MainDbContext> options)
        : base(options) { }

    // Business
    public DbSet<BusinessClient> BusinessClients { get; set; }
    public DbSet<BusinessOrder> BusinessOrders { get; set; }
    public DbSet<BusinessSite> BusinessSites { get; set; }
    public DbSet<BusinessContract> BusinessContracts { get; set; }

    // Users & Access
    public DbSet<User> Users { get; set; }
    public DbSet<Rating> Ratings { get; set; }
    public DbSet<CompanyUser> CompanyUsers { get; set; }

    // Operations
    public DbSet<Wallet> Wallets { get; set; }
    public DbSet<Complaint> Complaints { get; set; }
    public DbSet<WarrantyCase> WarrantyCases { get; set; }
    public DbSet<WarrantyEscalation> WarrantyEscalations { get; set; }

    // Delivery
    public DbSet<DeliveryJob> DeliveryJobs { get; set; }
    public DbSet<Driver> Drivers { get; set; }
    public DbSet<AssignDriverToJob> AssignDriverToJobs { get; set; }

    // System
    public DbSet<AuditLog> AuditLogs { get; set; }
    public DbSet<Notification> Notifications { get; set; }
    public DbSet<Order> Orders { get; set; }
    public DbSet<ProviderPerformance> ProviderPerformances { get; set; }
    public DbSet<SystemSetting> Settings { get; set; }
    public DbSet<ProviderLocationHistory> ProviderLocationHistories { get; set; }
    public DbSet<WorkProof> WorkProofs { get; set; }
    public DbSet<WorkProofUploadRequest> WorkProofUploadRequests { get; set; }

    // Providers & Companies
    public DbSet<Supervisor> Supervisors { get; set; }
    public DbSet<Provider> Providers { get; set; }
    public DbSet<ServiceCompany> ServiceCompanies { get; set; }
    public DbSet<ProviderBadge> ProviderBadges { get; set; }

    // Invoices & Payments
    public DbSet<Invoice> Invoices { get; set; }
    public DbSet<InvoiceInstallment> InvoiceInstallments { get; set; }
    public DbSet<InvoiceItem> InvoiceItems { get; set; }
    public DbSet<InvoicePayment> InvoicePayments { get; set; }
    public DbSet<InvoiceStatusHistory> InvoiceStatusHistories { get; set; }
    public DbSet<PayoutRequest> PayoutRequests { get; set; }
    public DbSet<Referral> Referrals { get; set; }
    public DbSet<ReferralEarning> ReferralEarnings { get; set; }
    public DbSet<UserReferral> UserReferrals { get; set; }
    public DbSet<SaaSInvoice> SaaSInvoices { get; set; }
    public DbSet<SaaSPartner> SaaSPartners { get; set; }
    public DbSet<SaaSProvider> SaaSProviders { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Apply all entity configurations from EntityConfigurations/ folder
        //  modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);

        modelBuilder.Entity<Supervisor>()
            .HasIndex(s => s.Code)
            .IsUnique();

        modelBuilder.Entity<Provider>()
            .HasOne(p => p.Supervisor)
            .WithMany(s => s.Providers)
            .HasForeignKey(p => p.SupervisorId)
            .OnDelete(DeleteBehavior.SetNull);

        base.OnModelCreating(modelBuilder);
    }
}

