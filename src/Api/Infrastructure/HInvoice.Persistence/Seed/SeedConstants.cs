using System.Collections.Immutable;
using HInvoice.Common.Authorization;
using HInvoice.Domain.Entities.Identity;
using HInvoice.Domain.Entities.Invoice;
using HInvoice.Domain.Entities.Lookup;

namespace HInvoice.Persistence.Seed;

internal static class SeedData
{
    private static Guid CreateGuid(char prefix, int index)
        => new($"{new string(prefix, 8)}-{new string(prefix, 4)}-{new string(prefix, 4)}-{new string(prefix, 4)}-{index:D12}");

    public static class Ids
    {
        public static class Roles
        {
            public static readonly Guid Admin = CreateGuid('a', 1);
            public static readonly Guid Viewer = CreateGuid('a', 2);
        }

        public static class Users
        {
            public static readonly Guid Admin = CreateGuid('b', 1);
            public static readonly Guid Viewer = CreateGuid('b', 2);
            public static readonly Guid TestUser = CreateGuid('b', 3);
        }

        public static class Business
        {
            public static readonly Guid Customer1 = CreateGuid('c', 1);
            public static readonly Guid Customer2 = CreateGuid('c', 2);
            public static readonly Guid Customer3 = CreateGuid('c', 3);
            public static readonly Guid Invoice1 = CreateGuid('d', 1);
            public static readonly Guid Invoice2 = CreateGuid('d', 2);
            public static readonly Guid Invoice3 = CreateGuid('d', 3);
            public static readonly Guid Line1 = CreateGuid('e', 1);
            public static readonly Guid Line2 = CreateGuid('e', 2);
            public static readonly Guid Line3 = CreateGuid('e', 3);
        }

        public static class Lookup
        {
            public static readonly Guid TRY = CreateGuid('f', 1);
            public static readonly Guid USD = CreateGuid('f', 2);
            public static readonly Guid EUR = CreateGuid('f', 3);
            public static readonly Guid Adet = CreateGuid('1', 1);
            public static readonly Guid Kg = CreateGuid('1', 2);
            public static readonly Guid M = CreateGuid('1', 3);
        }
    }

    private static class Defaults
    {
        public const string PasswordHash = "AQAAAAIAAYagAAAAEL+ogcr/GuU0pOKviEdXJlWjYrbehK+5YrwbwbsGm3XdAnxKjexKGt82Mi6s24j5eQ==";
        public static readonly DateTime SeedDate = new(2026, 2, 22, 0, 0, 0, DateTimeKind.Utc);
        public const string SecurityStamp = "7B0AF6D2-EF12-4567-890A-BCDE12345678";
    }

    public static readonly ImmutableList<Role> Roles = [
        new() { Id = Ids.Roles.Admin, Name = "Admin", NormalizedName = "ADMIN" },
        new() { Id = Ids.Roles.Viewer, Name = "Viewer", NormalizedName = "VIEWER" },
    ];

    public static readonly ImmutableList<User> Users = [
        CreateUser(Ids.Users.Admin, "admin", "admin@hinvoice.com", "Admin", "User", true),
        CreateUser(Ids.Users.Viewer, "viewer", "viewer@hinvoice.com", "Viewer", "User", true),
        CreateUser(Ids.Users.TestUser, "testuser", "testuser@hinvoice.com", "Test", "User", false)
    ];

    public static readonly ImmutableList<UserRole> UserRoles = [
        new() { UserId = Ids.Users.Admin, RoleId = Ids.Roles.Admin },
        new() { UserId = Ids.Users.Viewer, RoleId = Ids.Roles.Viewer },
        new() { UserId = Ids.Users.TestUser, RoleId = Ids.Roles.Viewer }
    ];

    public static readonly ImmutableList<RoleClaim> RoleClaims = GenerateRoleClaims();

    private static ImmutableList<RoleClaim> GenerateRoleClaims()
    {
        var claims = new List<RoleClaim>();
        var perms = Permissions.GetAllPermissions().OrderBy(p => p).ToList();

        foreach (var p in perms)
        {
            claims.Add(new RoleClaim { 
                RoleId = Ids.Roles.Admin, 
                ClaimType = "permission", 
                ClaimValue = p 
            });
        }

        foreach (var p in perms.Where(p => p.EndsWith(".read")))
        {
            claims.Add(new RoleClaim { 
                RoleId = Ids.Roles.Viewer, 
                ClaimType = "permission", 
                ClaimValue = p 
            });
        }

        return claims.ToImmutableList();
    }

    public static readonly ImmutableList<UserClaim> UserClaims = [
        new() { UserId = Ids.Users.Admin, ClaimType = "FullName", ClaimValue = "Admin User" },
        new() { UserId = Ids.Users.Viewer, ClaimType = "FullName", ClaimValue = "Viewer User" },
        new() { UserId = Ids.Users.TestUser, ClaimType = "FullName", ClaimValue = "Test User" }
    ];


    public static readonly ImmutableList<Customer> Customers = [
        new() { Id = Ids.Business.Customer1, Title = "Türkiye Teknik Sistemler A.Ş.", TaxNumber = "1234567890", Email = "muhasebe@turkiyeteknik.com.tr", CreatedAt = Defaults.SeedDate, CreatedBy = Ids.Users.Admin },
        new() { Id = Ids.Business.Customer2, Title = "Ankara Yazılım Ltd. Şti.", TaxNumber = "9876543210", Email = "muhasebe@ankarayar.com.tr", CreatedAt = Defaults.SeedDate, CreatedBy = Ids.Users.Admin },
        new() { Id = Ids.Business.Customer3, Title = "İstanbul Bilişim A.Ş.", TaxNumber = "5555555555", Email = "muhasebe@istanbulbilisim.com.tr", CreatedAt = Defaults.SeedDate, CreatedBy = Ids.Users.Admin }
    ];

    public static readonly ImmutableList<Invoice> Invoices = [
        new() { Id = Ids.Business.Invoice1, InvoiceNumber = "INV-2026-0001", CustomerId = Ids.Business.Customer1, TotalAmount = 1000m, InvoiceDate = Defaults.SeedDate, CreatedAt = Defaults.SeedDate, CreatedBy = Ids.Users.Admin },
        new() { Id = Ids.Business.Invoice2, InvoiceNumber = "INV-2026-0002", CustomerId = Ids.Business.Customer2, TotalAmount = 2000m, InvoiceDate = Defaults.SeedDate, CreatedAt = Defaults.SeedDate, CreatedBy = Ids.Users.Admin },
        new() { Id = Ids.Business.Invoice3, InvoiceNumber = "INV-2026-0003", CustomerId = Ids.Business.Customer3, TotalAmount = 3000m, InvoiceDate = Defaults.SeedDate, CreatedAt = Defaults.SeedDate, CreatedBy = Ids.Users.Admin }
    ];

    public static readonly ImmutableList<InvoiceLine> InvoiceLines = [
        new() { Id = Ids.Business.Line1, InvoiceId = Ids.Business.Invoice1, ItemName = "Yazılım Hizmeti", Quantity = 1, UnitPrice = 1000m, UnitTypeId = Ids.Lookup.Adet, CurrencyId = Ids.Lookup.TRY, CreatedAt = Defaults.SeedDate, CreatedBy = Ids.Users.Admin },
        new() { Id = Ids.Business.Line2, InvoiceId = Ids.Business.Invoice2, ItemName = "Danışmanlık Hizmeti", Quantity = 2, UnitPrice = 1000m, UnitTypeId = Ids.Lookup.Adet, CurrencyId = Ids.Lookup.TRY, CreatedAt = Defaults.SeedDate, CreatedBy = Ids.Users.Admin },
        new() { Id = Ids.Business.Line3, InvoiceId = Ids.Business.Invoice3, ItemName = "Eğitim Hizmeti", Quantity = 3, UnitPrice = 1000m, UnitTypeId = Ids.Lookup.Adet, CurrencyId = Ids.Lookup.TRY, CreatedAt = Defaults.SeedDate, CreatedBy = Ids.Users.Admin }
    ];

    public static readonly ImmutableList<Currency> Currencies = [
        new() { Id = Ids.Lookup.TRY, Code = "TRY", Name = "Türk Lirası" },
        new() { Id = Ids.Lookup.USD, Code = "USD", Name = "Dolar" },
        new() { Id = Ids.Lookup.EUR, Code = "EUR", Name = "Euro" }
    ];

    public static readonly ImmutableList<UnitType> UnitTypes = [
        new() { Id = Ids.Lookup.Adet, Code = "ADET", Name = "Adet" },
        new() { Id = Ids.Lookup.Kg, Code = "KG", Name = "Kilogram" },
        new() { Id = Ids.Lookup.M, Code = "M", Name = "Metre" }
    ];

    private static User CreateUser(Guid id, string username, string email, string first, string last, bool systemGenerated) => new()
    {
        Id = id,
        UserName = username,
        NormalizedUserName = username.ToUpperInvariant(),
        Email = email,
        NormalizedEmail = email.ToUpperInvariant(),
        EmailConfirmed = true,
        PasswordHash = Defaults.PasswordHash,
        SecurityStamp = Defaults.SecurityStamp,
        FirstName = first,
        LastName = last,
        CreatedAt = Defaults.SeedDate,
        CreatedBy = Ids.Users.Admin,
        IsActive = true,
        SystemGenerated = systemGenerated
    };
}