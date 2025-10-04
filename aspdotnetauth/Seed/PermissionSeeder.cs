using aspdotnetauth.Data;
using aspdotnetauth.Entities;
using Microsoft.EntityFrameworkCore;

namespace aspdotnetauth.Seed
{
    public static class PermissionSeeder
    {
        public static async Task SeedPermissionsAsync(UserDbContext context)
        {
            var roles = new[] { "Admin", "Editor", "SuperUser", "HR", "Finance", "Operations", "Projects", "Support", "Student", "Staff" };
            var tables = new[] { "Permissions", "Users", "GeneralLedgers", "EditableProfiles", "AccountTypes", "ChartOfAccounts", "JobTitles", "MainGeralLedgers", "MajorAccounts", "ProjectCodes", "TransDocs", "TransTypes", "Years" }; // add your tables here

            foreach (var role in roles)
            {
                foreach (var table in tables)
                {
                    // Check if this combination already exists
                    var exists = await context.Permissions
                        .AsNoTracking()
                        .AnyAsync(p => p.Role == role && p.TableName == table);

                    if (!exists)
                    {
                        // Default permissions based on role
                        var permission = new Permission
                        {
                            Role = role,
                            TableName = table,
                            CanRead = true,
                            CanWrite = role != "Admin" ? false : true,  // you can adjust per role
                            CanDelete = role == "Admin"               // only Admin can delete
                        };

                        context.Permissions.Add(permission);
                    }
                }
            }

            await context.SaveChangesAsync();
        }
    }
}
