using System;
using Microsoft.EntityFrameworkCore;
using RiskManagement.Models;

namespace RiskManagement.Data;

public class NewRiskDbContext : DbContext
{
    public NewRiskDbContext(DbContextOptions<NewRiskDbContext> dbContextOptions) : base(dbContextOptions)
    {
        
    }
    public DbSet<Risk> Risks { get; set; }
    public DbSet<MitigationAction> MitigationActions { get; set; }
    public DbSet<User> Users { get; set; }
}
