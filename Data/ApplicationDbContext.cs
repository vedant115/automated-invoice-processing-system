
using InvoiceProcessor.Models;
using Microsoft.EntityFrameworkCore;

namespace InvoiceProcessor.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Invoice> Invoices { get; set; }
    }
}
