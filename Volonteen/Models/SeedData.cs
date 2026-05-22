using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Volonteen.Models;
using Microsoft.AspNetCore.Identity;

namespace Volonteen.Models
{
    public static class SeedData
    {
        public static async Task EnsurePopulatedAsync(IApplicationBuilder app)
        {
            using var scope = app.ApplicationServices.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<VolonteenDbContext>();
            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();

            if (context.Database.GetPendingMigrations().Any())
            {
                context.Database.Migrate();
            }

            string[] roles = { "Admin", "User" };

            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }

            string adminEmail = "admin@Volonteen.com";
            string adminPassword = "Admin123!";

            if (await userManager.FindByEmailAsync(adminEmail) == null)
            {
                var adminUser = new IdentityUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    EmailConfirmed = true
                };

                var result = await userManager.CreateAsync(adminUser, adminPassword);
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(adminUser, "Admin");
                }
            }


            if (!context.Categories.Any())
            {
                var categories = new List<Category>
                {
                    new Category { Name = "Соціальна" },
                    new Category { Name = "Охорона здоров'я" },
                    new Category { Name = "Тварини" },
                    new Category { Name = "Освіта" },
                    new Category { Name = "Надзвичайні ситуації" },
                    new Category { Name = "Навколишнє середовище" },
                    new Category { Name = "Спорт" }
                };
                context.Categories.AddRange(categories);
                context.SaveChanges();
            }

            if (!context.Events.Any())
            {
                var categories = context.Categories.ToList();

                context.Events.AddRange(
                    new Event
                    {
                        Title = "Благодійний забіг 2025",
                        Description = "Благодійний забіг на підтримку дітей.",
                        Date = new DateTime(2025, 6, 15),
                        Location = "Київ",
                        IsActive = true,
                        CategoryId = categories.First(c => c.Name == "Спорт").Id
                    },
                    new Event
                    {
                        Title = "Збір продуктів",
                        Description = "Збір продуктів для малозабезпечених сімей.",
                        Date = new DateTime(2025, 7, 1),
                        Location = "Львів",
                        IsActive = true,
                        CategoryId = categories.First(c => c.Name == "Соціальна").Id
                    },
                    new Event
                    {
                        Title = "Кампанія здачі крові",
                        Description = "Збір донорів крові для місцевої лікарні.",
                        Date = new DateTime(2025, 5, 20),
                        Location = "Одеса",
                        IsActive = true,
                        CategoryId = categories.First(c => c.Name == "Охорона здоров'я").Id
                    },
                    new Event
                    {
                        Title = "Збір одягу",
                        Description = "Збір одягу для безпритульних.",
                        Date = new DateTime(2025, 8, 10),
                        Location = "Харків",
                        IsActive = true,
                        CategoryId = categories.First(c => c.Name == "Соціальна").Id
                    },
                    new Event
                    {
                        Title = "Прибирання парку",
                        Description = "Волонтерська акція з прибирання міського парку.",
                        Date = new DateTime(2025, 9, 5),
                        Location = "Дніпро",
                        IsActive = true,
                        CategoryId = categories.First(c => c.Name == "Навколишнє середовище").Id
                    },
                    new Event
                    {
                        Title = "Допомога притулку для тварин",
                        Description = "Допомога притулку для тварин.",
                        Date = new DateTime(2025, 10, 12),
                        Location = "Вінниця",
                        IsActive = true,
                        CategoryId = categories.First(c => c.Name == "Тварини").Id
                    },
                    new Event
                    {
                        Title = "Благодійний концерт",
                        Description = "Концерт для збору коштів на підтримку дітей з онкологією.",
                        Date = new DateTime(2025, 11, 20),
                        Location = "Херсон",
                        IsActive = true,
                        CategoryId = categories.First(c => c.Name == "Соціальна").Id
                    },
                    new Event
                    {
                        Title = "Збір зимового одягу",
                        Description = "Збір зимового одягу для малозабезпечених.",
                        Date = new DateTime(2025, 12, 1),
                        Location = "Запоріжжя",
                        IsActive = true,
                        CategoryId = categories.First(c => c.Name == "Соціальна").Id
                    },
                    new Event
                    {
                        Title = "Збір шкільного приладдя",
                        Description = "Збір шкільного приладдя для дітей із сільської місцевості.",
                        Date = new DateTime(2025, 8, 20),
                        Location = "Чернігів",
                        IsActive = true,
                        CategoryId = categories.First(c => c.Name == "Освіта").Id
                    },
                    new Event
                    {
                        Title = "Гала-вечір збору коштів",
                        Description = "Гала-вечір для збору коштів на розвиток волонтерського руху.",
                        Date = new DateTime(2025, 12, 15),
                        Location = "Львів",
                        IsActive = true,
                        CategoryId = categories.First(c => c.Name == "Соціальна").Id
                    }
                );
                context.SaveChanges();
            }

            if (!context.Fundraisings.Any())
            {
                var categories = context.Categories.ToList();

                context.Fundraisings.AddRange(
                    new Fundraising
                    {
                        Name = "Допомога дитячому будинку",
                        Description = "Збір коштів для дитячого будинку.",
                        GoalAmount = 10000m,
                        RaisedAmount = 1340m,
                        IsActive = true,
                        CategoryId = categories.First(c => c.Name == "Соціальна").Id
                    },
                    new Fundraising
                    {
                        Name = "Медичне обладнання",
                        Description = "Збір на медичне обладнання в лікарню.",
                        GoalAmount = 50000m,
                        RaisedAmount = 38200m,
                        IsActive = true,
                        CategoryId = categories.First(c => c.Name == "Охорона здоров'я").Id
                    },
                    new Fundraising
                    {
                        Name = "Притулок для тварин",
                        Description = "Збір коштів для притулку тварин.",
                        GoalAmount = 15000m,
                        RaisedAmount = 6600m,
                        IsActive = true,
                        CategoryId = categories.First(c => c.Name == "Тварини").Id
                    },
                    new Fundraising
                    {
                        Name = "Шкільне приладдя",
                        Description = "Збір шкільного приладдя для дітей із сільської місцевості.",
                        GoalAmount = 8000m,
                        RaisedAmount = 0m,
                        IsActive = true,
                        CategoryId = categories.First(c => c.Name == "Освіта").Id
                    },
                    new Fundraising
                    {
                        Name = "Допомога при стихійних лихах",
                        Description = "Допомога постраждалим від природних катастроф.",
                        GoalAmount = 40000m,
                        RaisedAmount = 555m,
                        IsActive = true,
                        CategoryId = categories.First(c => c.Name == "Надзвичайні ситуації").Id
                    },
                    new Fundraising
                    {
                        Name = "Проєкт чистої води",
                        Description = "Забезпечення чистою водою малозабезпечених регіонів.",
                        GoalAmount = 25000m,
                        RaisedAmount = 1100m,
                        IsActive = true,
                        CategoryId = categories.First(c => c.Name == "Навколишнє середовище").Id
                    },
                    new Fundraising
                    {
                        Name = "Дослідження раку",
                        Description = "Фінансування досліджень з лікування раку.",
                        GoalAmount = 60000m,
                        RaisedAmount = 21000m,
                        IsActive = true,
                        CategoryId = categories.First(c => c.Name == "Охорона здоров'я").Id
                    },
                    new Fundraising
                    {
                        Name = "Підтримка дитячого спорту",
                        Description = "Підтримка дитячих спортивних команд.",
                        GoalAmount = 12000m,
                        RaisedAmount = 3300m,
                        IsActive = true,
                        CategoryId = categories.First(c => c.Name == "Спорт").Id
                    }
                );
                context.SaveChanges();
            }
            if (!context.Donations.Any())
            {
                var fundraisings = context.Fundraisings.ToList();

                context.Donations.AddRange(
                    new Donation
                    {
                        Amount = 500m,
                        Date = new DateTime(2025, 5, 1),
                        FundraisingId = fundraisings.First(f => f.Name == "Медичне обладнання").Id
                    },
                    new Donation
                    {
                        Amount = 150m,
                        Date = new DateTime(2025, 5, 3),
                        FundraisingId = fundraisings.First(f => f.Name == "Притулок для тварин").Id
                    },
                    new Donation
                    {
                        Amount = 200m,
                        Date = new DateTime(2025, 5, 5),
                        FundraisingId = fundraisings.First(f => f.Name == "Шкільне приладдя").Id
                    },
                    new Donation
                    {
                        Amount = 1000m,
                        Date = new DateTime(2025, 5, 7),
                        FundraisingId = fundraisings.First(f => f.Name == "Допомога при стихійних лихах").Id
                    },
                    new Donation
                    {
                        Amount = 750m,
                        Date = new DateTime(2025, 5, 9),
                        FundraisingId = fundraisings.First(f => f.Name == "Дослідження раку").Id
                    },
                    new Donation
                    {
                        Amount = 300m,
                        Date = new DateTime(2025, 5, 10),
                        FundraisingId = fundraisings.First(f => f.Name == "Підтримка дитячого спорту").Id
                    },
                    new Donation
                    {
                        Amount = 450m,
                        Date = new DateTime(2025, 5, 12),
                        FundraisingId = fundraisings.First(f => f.Name == "Медичне обладнання").Id
                    },
                    new Donation
                    {
                        Amount = 120m,
                        Date = new DateTime(2025, 5, 13),
                        FundraisingId = fundraisings.First(f => f.Name == "Притулок для тварин").Id
                    },
                    new Donation
                    {
                        Amount = 180m,
                        Date = new DateTime(2025, 5, 14),
                        FundraisingId = fundraisings.First(f => f.Name == "Шкільне приладдя").Id
                    },
                    new Donation
                    {
                        Amount = 250m,
                        Date = new DateTime(2025, 5, 15),
                        FundraisingId = fundraisings.First(f => f.Name == "Допомога при стихійних лихах").Id
                    },
                    new Donation
                    {
                        Amount = 1100m,
                        Date = new DateTime(2025, 5, 16),
                        FundraisingId = fundraisings.First(f => f.Name == "Дослідження раку").Id
                    },
                    new Donation
                    {
                        Amount = 600m,
                        Date = new DateTime(2025, 5, 17),
                        FundraisingId = fundraisings.First(f => f.Name == "Підтримка дитячого спорту").Id
                    },
                    new Donation
                    {
                        Amount = 300m,
                        Date = new DateTime(2025, 5, 18),
                        FundraisingId = fundraisings.First(f => f.Name == "Медичне обладнання").Id
                    },
                    new Donation
                    {
                        Amount = 210m,
                        Date = new DateTime(2025, 5, 19),
                        FundraisingId = fundraisings.First(f => f.Name == "Притулок для тварин").Id
                    },
                    new Donation
                    {
                        Amount = 180m,
                        Date = new DateTime(2025, 5, 20),
                        FundraisingId = fundraisings.First(f => f.Name == "Шкільне приладдя").Id
                    },
                    new Donation
                    {
                        Amount = 800m,
                        Date = new DateTime(2025, 5, 21),
                        FundraisingId = fundraisings.First(f => f.Name == "Допомога при стихійних лихах").Id
                    },
                    new Donation
                    {
                        Amount = 400m,
                        Date = new DateTime(2025, 5, 22),
                        FundraisingId = fundraisings.First(f => f.Name == "Дослідження раку").Id
                    },
                    new Donation
                    {
                        Amount = 500m,
                        Date = new DateTime(2025, 5, 23),
                        FundraisingId = fundraisings.First(f => f.Name == "Підтримка дитячого спорту").Id
                    },
                    new Donation
                    {
                        Amount = 350m,
                        Date = new DateTime(2025, 5, 24),
                        FundraisingId = fundraisings.First(f => f.Name == "Медичне обладнання").Id
                    },
                    new Donation
                    {
                        Amount = 220m,
                        Date = new DateTime(2025, 5, 25),
                        FundraisingId = fundraisings.First(f => f.Name == "Притулок для тварин").Id
                    },
                    new Donation
                    {
                        Amount = 190m,
                        Date = new DateTime(2025, 5, 26),
                        FundraisingId = fundraisings.First(f => f.Name == "Шкільне приладдя").Id
                    },
                    new Donation
                    {
                        Amount = 900m,
                        Date = new DateTime(2025, 5, 27),
                        FundraisingId = fundraisings.First(f => f.Name == "Допомога при стихійних лихах").Id
                    },
                    new Donation
                    {
                        Amount = 850m,
                        Date = new DateTime(2025, 5, 27),
                        FundraisingId = fundraisings.First(f => f.Name == "Дослідження раку").Id
                    },
                    new Donation
                    {
                        Amount = 400m,
                        Date = new DateTime(2025, 5, 28),
                        FundraisingId = fundraisings.First(f => f.Name == "Підтримка дитячого спорту").Id
                    },
                    new Donation
                    {
                        Amount = 600m,
                        Date = new DateTime(2025, 5, 28),
                        FundraisingId = fundraisings.First(f => f.Name == "Медичне обладнання").Id
                    },
                    new Donation
                    {
                        Amount = 230m,
                        Date = new DateTime(2025, 5, 28),
                        FundraisingId = fundraisings.First(f => f.Name == "Притулок для тварин").Id
                    }
                );
                context.SaveChanges();
            }

        }
    }
}
