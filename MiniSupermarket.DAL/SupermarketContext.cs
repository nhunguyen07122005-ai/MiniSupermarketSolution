using System.Data.Entity;
using System.ComponentModel.DataAnnotations.Schema;
using MiniSupermarket.Entities;

namespace MiniSupermarket.DAL
{
    public class SupermarketContext : DbContext
    {
        // EF sẽ đọc connection string "SupermarketContext" trong App.config của UI
        public SupermarketContext() : base("name=SupermarketContext") { }

        // Các bảng trong database được ánh xạ thành DbSet
        public DbSet<Product> Products { get; set; }
        public DbSet<Employee> Employees { get; set; }
        public DbSet<Invoice> Invoices { get; set; }
        public DbSet<InvoiceDetail> InvoiceDetails { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            // Khóa chính cho từng bảng
            modelBuilder.Entity<Product>().HasKey(p => p.ProductID);
            modelBuilder.Entity<Employee>().HasKey(e => e.EmployeeID);
            modelBuilder.Entity<Invoice>().HasKey(i => i.InvoiceID);
            modelBuilder.Entity<InvoiceDetail>().HasKey(d => d.InvoiceDetailID); // ✅ dùng PK mới

            // Cấu hình identity cho InvoiceDetailID
            modelBuilder.Entity<InvoiceDetail>()
                        .Property(d => d.InvoiceDetailID)
                        .HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);

            // Quan hệ 1-n giữa Invoice và InvoiceDetail
            modelBuilder.Entity<Invoice>()
                        .HasMany(i => i.Details)
                        .WithRequired(d => d.Invoice)
                        .HasForeignKey(d => d.InvoiceID)
                        .WillCascadeOnDelete(false);

            // Quan hệ 1-n giữa Product và InvoiceDetail
            modelBuilder.Entity<Product>()
                        .HasMany(p => p.InvoiceDetails)
                        .WithRequired(d => d.Product)
                        .HasForeignKey(d => d.ProductID)
                        .WillCascadeOnDelete(false);

            base.OnModelCreating(modelBuilder);
        }
    }
}


