using Microsoft.EntityFrameworkCore;
using WarnetManagement.Api.Models;

namespace WarnetManagement.Api.Data;

public class WarnetDbContext : DbContext
{
    public WarnetDbContext(DbContextOptions<WarnetDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<Computer> Computers => Set<Computer>();
    public DbSet<Package> Packages => Set<Package>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<RentalSession> RentalSessions => Set<RentalSession>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<ProductSale> ProductSales => Set<ProductSale>();
    public DbSet<ProductSaleDetail> ProductSaleDetails => Set<ProductSaleDetail>();
    public DbSet<IncomeRecord> IncomeRecords => Set<IncomeRecord>();
    public DbSet<Payment> Payments => Set<Payment>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<User>(e => {
            e.ToTable("users"); e.HasKey(x => x.UserId);
            e.Property(x => x.UserId).HasColumnName("user_id");
            e.Property(x => x.FullName).HasColumnName("full_name").HasMaxLength(120).IsRequired();
            e.Property(x => x.Username).HasColumnName("username").HasMaxLength(50).IsRequired();
            e.HasIndex(x => x.Username).IsUnique();
            e.Property(x => x.PasswordHash).HasColumnName("password_hash").HasMaxLength(255).IsRequired();
            e.Property(x => x.Role).HasColumnName("role").HasColumnType("enum('OWNER','OPERATOR')");
            e.Property(x => x.IsActive).HasColumnName("is_active");
            e.Property(x => x.CreatedAt).HasColumnName("created_at");
            e.Property(x => x.UpdatedAt).HasColumnName("updated_at");
        });

        modelBuilder.Entity<Computer>(e => {
            e.ToTable("computers"); e.HasKey(x => x.ComputerId);
            e.Property(x => x.ComputerId).HasColumnName("computer_id");
            e.Property(x => x.ComputerCode).HasColumnName("computer_code").HasMaxLength(20);
            e.HasIndex(x => x.ComputerCode).IsUnique();
            e.Property(x => x.ComputerName).HasColumnName("computer_name").HasMaxLength(80);
            e.Property(x => x.Specifications).HasColumnName("specifications").HasColumnType("text");
            e.Property(x => x.ComputerType).HasColumnName("computer_type").HasColumnType("enum('REGULAR','GAMING')");
            e.Property(x => x.Status).HasColumnName("status").HasColumnType("enum('AVAILABLE','IN_USE','MAINTENANCE')");
            e.Property(x => x.Notes).HasColumnName("notes").HasMaxLength(255);
            e.Property(x => x.CreatedAt).HasColumnName("created_at");
            e.Property(x => x.UpdatedAt).HasColumnName("updated_at");
        });

        modelBuilder.Entity<Package>(e => {
            e.ToTable("packages"); e.HasKey(x => x.PackageId);
            e.Property(x => x.PackageId).HasColumnName("package_id");
            e.Property(x => x.PackageName).HasColumnName("package_name").HasMaxLength(100);
            e.Property(x => x.BillingType).HasColumnName("billing_type").HasColumnType("enum('HOURLY','FIXED')");
            e.Property(x => x.DurationMinutes).HasColumnName("duration_minutes");
            e.Property(x => x.Price).HasColumnName("price").HasPrecision(12,2);
            e.Property(x => x.ComputerType).HasColumnName("computer_type").HasColumnType("enum('ALL','REGULAR','GAMING')");
            e.Property(x => x.Description).HasColumnName("description").HasMaxLength(255);
            e.Property(x => x.IsActive).HasColumnName("is_active");
            e.Property(x => x.CreatedAt).HasColumnName("created_at");
            e.Property(x => x.UpdatedAt).HasColumnName("updated_at");
        });

        modelBuilder.Entity<Customer>(e => {
            e.ToTable("customers"); e.HasKey(x => x.CustomerId);
            e.Property(x => x.CustomerId).HasColumnName("customer_id");
            e.Property(x => x.CustomerCode).HasColumnName("customer_code").HasMaxLength(20);
            e.HasIndex(x => x.CustomerCode).IsUnique();
            e.Property(x => x.FullName).HasColumnName("full_name").HasMaxLength(120);
            e.Property(x => x.Phone).HasColumnName("phone").HasMaxLength(25);
            e.Property(x => x.JoinedAt).HasColumnName("joined_at").HasColumnType("date");
            e.Property(x => x.MemberBalance).HasColumnName("member_balance").HasPrecision(12,2);
            e.Property(x => x.MemberPoints).HasColumnName("member_points");
            e.Property(x => x.Notes).HasColumnName("notes").HasMaxLength(255);
            e.Property(x => x.CreatedAt).HasColumnName("created_at");
            e.Property(x => x.UpdatedAt).HasColumnName("updated_at");
        });

        modelBuilder.Entity<RentalSession>(e => {
            e.ToTable("rental_sessions"); e.HasKey(x => x.RentalSessionId);
            e.Property(x => x.RentalSessionId).HasColumnName("rental_session_id");
            e.Property(x => x.ComputerId).HasColumnName("computer_id");
            e.Property(x => x.CustomerId).HasColumnName("customer_id");
            e.Property(x => x.PackageId).HasColumnName("package_id");
            e.Property(x => x.OperatorId).HasColumnName("operator_id");
            e.Property(x => x.StartedAt).HasColumnName("started_at");
            e.Property(x => x.EndedAt).HasColumnName("ended_at");
            e.Property(x => x.DurationMinutes).HasColumnName("duration_minutes");
            e.Property(x => x.PackagePriceSnapshot).HasColumnName("package_price_snapshot").HasPrecision(12,2);
            e.Property(x => x.TotalAmount).HasColumnName("total_amount").HasPrecision(12,2);
            e.Property(x => x.Status).HasColumnName("status").HasColumnType("enum('ACTIVE','COMPLETED','CANCELLED')");
            e.Property(x => x.Notes).HasColumnName("notes").HasMaxLength(255);
            e.Property(x => x.CreatedAt).HasColumnName("created_at");
            e.Property(x => x.UpdatedAt).HasColumnName("updated_at");
            e.HasOne(x => x.Computer).WithMany().HasForeignKey(x => x.ComputerId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.Customer).WithMany().HasForeignKey(x => x.CustomerId).OnDelete(DeleteBehavior.SetNull);
            e.HasOne(x => x.Package).WithMany().HasForeignKey(x => x.PackageId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.Operator).WithMany().HasForeignKey(x => x.OperatorId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Product>(e => {
            e.ToTable("products"); e.HasKey(x => x.ProductId);
            e.Property(x => x.ProductId).HasColumnName("product_id");
            e.Property(x => x.ProductCode).HasColumnName("product_code").HasMaxLength(20);
            e.HasIndex(x => x.ProductCode).IsUnique();
            e.Property(x => x.ProductName).HasColumnName("product_name").HasMaxLength(120);
            e.Property(x => x.Category).HasColumnName("category").HasColumnType("enum('FOOD','DRINK','PRINTING','OTHER')");
            e.Property(x => x.SellingPrice).HasColumnName("selling_price").HasPrecision(12,2);
            e.Property(x => x.Stock).HasColumnName("stock");
            e.Property(x => x.IsActive).HasColumnName("is_active");
            e.Property(x => x.CreatedAt).HasColumnName("created_at");
            e.Property(x => x.UpdatedAt).HasColumnName("updated_at");
        });

        modelBuilder.Entity<ProductSale>(e => {
            e.ToTable("product_sales"); e.HasKey(x => x.ProductSaleId);
            e.Property(x => x.ProductSaleId).HasColumnName("product_sale_id");
            e.Property(x => x.CustomerId).HasColumnName("customer_id");
            e.Property(x => x.RentalSessionId).HasColumnName("rental_session_id");
            e.Property(x => x.OperatorId).HasColumnName("operator_id");
            e.Property(x => x.SaleDate).HasColumnName("sale_date");
            e.Property(x => x.TotalAmount).HasColumnName("total_amount").HasPrecision(12,2);
            e.Property(x => x.Status).HasColumnName("status").HasColumnType("enum('COMPLETED','CANCELLED')");
            e.Property(x => x.Notes).HasColumnName("notes").HasMaxLength(255);
            e.Property(x => x.CreatedAt).HasColumnName("created_at");
            e.HasOne(x => x.Customer).WithMany().HasForeignKey(x => x.CustomerId).OnDelete(DeleteBehavior.SetNull);
            e.HasOne(x => x.RentalSession).WithMany().HasForeignKey(x => x.RentalSessionId).OnDelete(DeleteBehavior.SetNull);
            e.HasOne(x => x.Operator).WithMany().HasForeignKey(x => x.OperatorId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<ProductSaleDetail>(e => {
            e.ToTable("product_sale_details"); e.HasKey(x => x.ProductSaleDetailId);
            e.Property(x => x.ProductSaleDetailId).HasColumnName("product_sale_detail_id");
            e.Property(x => x.ProductSaleId).HasColumnName("product_sale_id");
            e.Property(x => x.ProductId).HasColumnName("product_id");
            e.Property(x => x.Quantity).HasColumnName("quantity");
            e.Property(x => x.UnitPrice).HasColumnName("unit_price").HasPrecision(12,2);
            e.Property(x => x.Subtotal).HasColumnName("subtotal").HasPrecision(12,2);
            e.HasOne(x => x.ProductSale).WithMany().HasForeignKey(x => x.ProductSaleId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.Product).WithMany().HasForeignKey(x => x.ProductId).OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<IncomeRecord>(e => {
            e.ToTable("income_records"); e.HasKey(x => x.IncomeRecordId);
            e.Property(x => x.IncomeRecordId).HasColumnName("income_record_id");
            e.Property(x => x.RentalSessionId).HasColumnName("rental_session_id");
            e.Property(x => x.ProductSaleId).HasColumnName("product_sale_id");
            e.Property(x => x.RecordedBy).HasColumnName("recorded_by");
            e.Property(x => x.IncomeDate).HasColumnName("income_date");
            e.Property(x => x.Amount).HasColumnName("amount").HasPrecision(12,2);
            e.Property(x => x.Description).HasColumnName("description").HasMaxLength(255);
            e.Property(x => x.Status).HasColumnName("status").HasColumnType("enum('RECORDED','VOID')");
            e.Property(x => x.CreatedAt).HasColumnName("created_at");
            e.Property(x => x.UpdatedAt).HasColumnName("updated_at");
            e.HasIndex(x => x.RentalSessionId).IsUnique();
            e.HasIndex(x => x.ProductSaleId).IsUnique();
            e.HasOne(x => x.RentalSession).WithMany().HasForeignKey(x => x.RentalSessionId).OnDelete(DeleteBehavior.SetNull);
            e.HasOne(x => x.ProductSale).WithMany().HasForeignKey(x => x.ProductSaleId).OnDelete(DeleteBehavior.SetNull);
            e.HasOne(x => x.User).WithMany().HasForeignKey(x => x.RecordedBy).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Payment>(e => {
            e.ToTable("payments"); e.HasKey(x => x.PaymentId);
            e.Property(x => x.PaymentId).HasColumnName("payment_id");
            e.Property(x => x.IncomeRecordId).HasColumnName("income_record_id");
            e.Property(x => x.PaymentMethod).HasColumnName("payment_method").HasColumnType("enum('CASH','E_WALLET','BANK_TRANSFER','QRIS')");
            e.Property(x => x.Amount).HasColumnName("amount").HasPrecision(12,2);
            e.Property(x => x.PaidAt).HasColumnName("paid_at");
            e.Property(x => x.ReferenceNumber).HasColumnName("reference_number").HasMaxLength(100);
            e.Property(x => x.ReceivedBy).HasColumnName("received_by");
            e.Property(x => x.Notes).HasColumnName("notes").HasMaxLength(255);
            e.HasOne(x => x.IncomeRecord).WithMany().HasForeignKey(x => x.IncomeRecordId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.User).WithMany().HasForeignKey(x => x.ReceivedBy).OnDelete(DeleteBehavior.Restrict);
        });
    }
}
