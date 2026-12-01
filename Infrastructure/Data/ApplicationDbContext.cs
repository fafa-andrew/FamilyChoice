using Application.Shared;
using Domain.Entities.Customers;
using Domain.Shared;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
    : IdentityDbContext<ApplicationUser, IdentityRole<int>, int>(options)
{
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        => optionsBuilder.UseSnakeCaseNamingConvention();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("public");
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
        
        var root = new IdentityRole<int>
        {
            Id = 1,
            Name = "root",
            NormalizedName = "ROOT",
            ConcurrencyStamp = "2e456c4a-f3b2-46d8-8e3a-47da76720412"
        };
        modelBuilder.Entity<IdentityRole<int>>().HasData(root);

        var sysAdmin = new IdentityRole<int>
        {
            Id = 2,
            Name = "sysadmin",
            NormalizedName = "SYSADMIN",
            ConcurrencyStamp = "c5e1a95a-4abd-4f3b-8b3b-0f9d8b5b8d22"
        };
        modelBuilder.Entity<IdentityRole<int>>().HasData(sysAdmin);

        var rootUser = new ApplicationUser
        {
            Id = 1,
            UserName = "fafa@skycode.biz",
            NormalizedUserName = "FAFA@SKYCODE.BIZ",
            Email = "fafa@skycode.biz",
            NormalizedEmail = "FAFA@SKYCODE.BIZ",
            EmailConfirmed = true,
            PhoneNumber = "233243456789",
            PhoneNumberConfirmed = true,
            TimeZone = "Africa/Accra",
            CreatedOn = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc),
            SecurityStamp = "88b7642d-69d5-476d-96f5-3a82665d057b",
            ConcurrencyStamp = "a00c7095-8d53-4fff-afae-d16d62e44b40",
            PasswordHash =
                "AQAAAAIAAYagAAAAELJiVaMmjNunH8YRy384KfDke+Oi66Jl2gVXVpy2YSKWZYLWXhqrHoKQ6t5W7ssNGQ==" //hasher.HashPassword(rootUser, "password");
        };

        modelBuilder.Entity<ApplicationUser>().HasData(rootUser);

        var userRole = new IdentityUserRole<int>
        {
            UserId = rootUser.Id,
            RoleId = root.Id
        };
        modelBuilder.Entity<IdentityUserRole<int>>().HasData(userRole);

        var rootCustomer = Customer.Create(rootUser.Id, "Root", "User", "Accra");

        rootCustomer.SetCreatedOn(new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc));
        rootCustomer.SetModifiedOn(new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc));

        typeof(BaseEntity).GetProperty("Id")!.SetValue(rootCustomer, 1);
        modelBuilder.Entity<Customer>().HasData(rootCustomer);
    }

    public override int SaveChanges()
    {
        ChangeTracker.DetectChanges();
        UpdateTimestamps();
        
        return base.SaveChanges();
    }

    public override async Task<int> SaveChangesAsync(CancellationToken ct = default)
    {
        ChangeTracker.DetectChanges();
        UpdateTimestamps();

        return await base.SaveChangesAsync(ct);
    }
    
    private void UpdateTimestamps()
    {
        var entries = ChangeTracker
            .Entries()
            .Where(e => e is {Entity: BaseEntity, State: EntityState.Added or EntityState.Modified});

        foreach (var entry in entries)
        {
            var entity = (BaseEntity) entry.Entity;

            switch (entry.State)
            {
                case EntityState.Added:
                    entity.SetCreatedOn(DateTime.UtcNow);
                    break;
                case EntityState.Modified:
                    var hasRealChanges = entry.Properties.Any(p =>
                        p.IsModified &&
                        p.Metadata.Name != nameof(BaseEntity.CreatedOn) &&
                        p.Metadata.Name != nameof(BaseEntity.ModifiedOn));

                    if (hasRealChanges) entity.SetModifiedOn(DateTime.UtcNow);
                    break;
            }
        }
    }
}