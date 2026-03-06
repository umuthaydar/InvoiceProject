using System.Reflection;

namespace HInvoice.Common.Authorization;

public static class Permissions
{
    public static List<string> GetAllPermissions()
    {
        var permissions = new List<string>();

        var modules = typeof(Permissions).GetNestedTypes();

        foreach (var module in modules)
        {
            var fields = module.GetFields(BindingFlags.Public | BindingFlags.Static | BindingFlags.FlattenHierarchy);

            foreach (var field in fields)
            {
                if (field.IsLiteral && !field.IsInitOnly && field.FieldType == typeof(string))
                {
                    var permissionValue = field.GetValue(null)?.ToString();
                    if (!string.IsNullOrEmpty(permissionValue))
                    {
                        permissions.Add(permissionValue);
                    }
                }
            }
        }

        return permissions;
    }
    
    public static class Users
    {
        public const string Create = "users.create";
        public const string Read = "users.read";
        public const string Update = "users.update";
        public const string Delete = "users.delete";
    }

    public static class Invoices
    {
        public const string Create = "invoices.create";
        public const string Read = "invoices.read";
        public const string Update = "invoices.update";
        public const string Delete = "invoices.delete";
    }


    public static class Customers
    {
        public const string Create = "customers.create";
        public const string Read = "customers.read";
        public const string Update = "customers.update";
        public const string Delete = "customers.delete";
    }

    public static class Lookup
    {
        public const string Create = "lookup.create";
        public const string Read   = "lookup.read";
        public const string Delete = "lookup.delete";
    }
}
