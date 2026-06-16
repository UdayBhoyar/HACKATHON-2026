using Microsoft.EntityFrameworkCore;
using backend.Models;

namespace backend.Data;

public class BankingDbContext : DbContext
{
    public BankingDbContext(DbContextOptions<BankingDbContext> options) : base(options)
    {
    }

    public DbSet<Customer> Customers { get; set; } = null!;
    public DbSet<Beneficiary> Beneficiaries { get; set; } = null!;
    public DbSet<Transaction> Transactions { get; set; } = null!;
}
