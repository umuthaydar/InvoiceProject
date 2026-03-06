using HInvoice.Domain.Entities.Identity;
using HInvoice.Persistence.Persistence;
using Microsoft.EntityFrameworkCore;

namespace HInvoice.Persistence.Seed;

public static class DbInitializer
{
    public static async Task SeedAsync(HInvoiceDbContext context)
    {
        await context.Database.MigrateAsync();

        if (!await context.Currencies.AnyAsync())
        {
            await context.Currencies.AddRangeAsync(SeedData.Currencies);
            await context.UnitTypes.AddRangeAsync(SeedData.UnitTypes);
            await context.SaveChangesAsync();
        }

        if (!await context.Roles.AnyAsync())
        {
            await context.Roles.AddRangeAsync(SeedData.Roles);
            await context.Users.AddRangeAsync(SeedData.Users);
            await context.SaveChangesAsync();

            await context.UserRoles.AddRangeAsync(SeedData.UserRoles);
            await context.Set<RoleClaim>().AddRangeAsync(SeedData.RoleClaims);
            await context.Set<UserClaim>().AddRangeAsync(SeedData.UserClaims);
            await context.SaveChangesAsync();
        }

        if (!await context.Customers.AnyAsync())
        {
            await context.Customers.AddRangeAsync(SeedData.Customers);
            await context.Invoices.AddRangeAsync(SeedData.Invoices);
            await context.InvoiceLines.AddRangeAsync(SeedData.InvoiceLines);
            await context.SaveChangesAsync();
        }
    }
}