using Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Data;

public class ApplicationDbContext
    : IdentityDbContext<ApplicationUser, IdentityRole<int>, int>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Client> Clients => Set<Client>();
    public DbSet<Manager> Managers => Set<Manager>();
    public DbSet<HouseProject> HouseProjects => Set<HouseProject>();
    public DbSet<House> Houses => Set<House>();
    public DbSet<ConstructionStage> ConstructionStages => Set<ConstructionStage>();
    public DbSet<TaskItem> TaskItems => Set<TaskItem>();
    public DbSet<Payment> Payments => Set<Payment>();
    public DbSet<Document> Documents => Set<Document>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.UseIdentityByDefaultColumns();

        builder.Entity<Client>().ToTable("Client");
        builder.Entity<Manager>().ToTable("Manager");
        builder.Entity<HouseProject>().ToTable("HouseProject");
        builder.Entity<House>().ToTable("House");
        builder.Entity<ConstructionStage>().ToTable("ConstructionStage");
        builder.Entity<TaskItem>().ToTable("TaskItem");
        builder.Entity<Payment>().ToTable("Payment");
        builder.Entity<Document>().ToTable("Document");
    }
}
