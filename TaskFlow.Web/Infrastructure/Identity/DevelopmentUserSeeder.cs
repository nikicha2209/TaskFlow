using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using TaskFlow.Data.Models;
using TaskFlow.Web.Common.Constants;

namespace TaskFlow.Web.Infrastructure.Identity;

public static class DevelopmentUserSeeder
{
    private const string DemoPassword = "TaskFlow123!";

    private static readonly (string Email, string FirstName, string LastName, string[] Roles)[] Users =
    [
        ("admin@taskflow.local", "TaskFlow", "Admin", [RoleConstants.User, RoleConstants.Administrator]),
        ("maria@taskflow.local", "Maria", "Ivanova", [RoleConstants.User]),
        ("ivan@taskflow.local", "Ivan", "Petrov", [RoleConstants.User])
    ];

    public static async Task SeedAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

        foreach (var (email, firstName, lastName, roles) in Users)
        {
            var user = await userManager.FindByEmailAsync(email);

            if (user is null)
            {
                user = new ApplicationUser
                {
                    UserName = email,
                    Email = email,
                    EmailConfirmed = true,
                    FirstName = firstName,
                    LastName = lastName
                };

                var createResult = await userManager.CreateAsync(user, DemoPassword);
                EnsureSucceeded(createResult, $"create development user '{email}'");
            }

            foreach (string role in roles)
            {
                if (await userManager.IsInRoleAsync(user, role))
                {
                    continue;
                }

                var roleResult = await userManager.AddToRoleAsync(user, role);
                EnsureSucceeded(roleResult, $"assign role '{role}' to '{email}'");
            }
        }
    }

    private static void EnsureSucceeded(IdentityResult result, string operation)
    {
        if (result.Succeeded)
        {
            return;
        }

        string errors = string.Join(", ", result.Errors.Select(error => error.Description));
        throw new InvalidOperationException($"Could not {operation}: {errors}");
    }
}
