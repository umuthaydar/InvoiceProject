using HInvoice.Persistence.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace HInvoice.Persistence;

internal sealed class HInvoiceDbContextDesignTimeFactory : IDesignTimeDbContextFactory<HInvoiceDbContext>
{
    public HInvoiceDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<HInvoiceDbContext>();

        optionsBuilder.UseSqlServer(
            "Server=(localdb)\\mssqllocaldb;Database=HInvoice_Design;Trusted_Connection=True;",
            sqlOptions => sqlOptions.MigrationsAssembly(typeof(HInvoiceDbContextDesignTimeFactory).Assembly.FullName)
        );

        return new HInvoiceDbContext(optionsBuilder.Options);
    }
}
