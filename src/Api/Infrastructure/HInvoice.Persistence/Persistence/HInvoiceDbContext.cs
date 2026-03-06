using HInvoice.Domain.Entities.Identity;
using HInvoice.Domain.Entities.Invoice;
using HInvoice.Domain.Entities.Lookup;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace HInvoice.Persistence.Persistence;

public class HInvoiceDbContext : IdentityDbContext<
    User, Role, Guid, UserClaim, UserRole, IdentityUserLogin<Guid>, RoleClaim, IdentityUserToken<Guid>>
{
    public HInvoiceDbContext(DbContextOptions<HInvoiceDbContext> options) : base(options) { }

    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Invoice> Invoices => Set<Invoice>();
    public DbSet<InvoiceLine> InvoiceLines => Set<InvoiceLine>();
    public DbSet<Currency> Currencies => Set<Currency>();
    public DbSet<UnitType> UnitTypes => Set<UnitType>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        builder.Ignore<IdentityUserLogin<Guid>>();
        builder.Ignore<IdentityUserToken<Guid>>();

        base.OnModelCreating(builder);

        builder.ApplyConfigurationsFromAssembly(typeof(HInvoiceDbContext).Assembly);

        foreach (var entityType in builder.Model.GetEntityTypes())
        {
            if (entityType.IsKeyless && entityType.ClrType.Name.Contains("Identity"))
                continue;

            var tableName = entityType.GetTableName();
            if (!string.IsNullOrEmpty(tableName))
            {
                entityType.SetTableName(ToSnakeCase(tableName));
            }

            foreach (var property in entityType.GetProperties())
            {
                if (property.ClrType == typeof(Guid) || property.ClrType == typeof(Guid?))
                {
                    property.SetColumnType("uniqueidentifier");
                }

                property.SetColumnName(ToSnakeCase(property.Name));
            }
        }
    }

    private static string ToSnakeCase(string name)
    {
        if (string.IsNullOrEmpty(name)) return name;
        var sb = new System.Text.StringBuilder(name.Length + 4);
        for (var i = 0; i < name.Length; i++)
        {
            var c = name[i];
            if (char.IsUpper(c) && i > 0) sb.Append('_');
            sb.Append(char.ToLowerInvariant(c));
        }
        return sb.ToString();
    }
}