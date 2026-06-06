using BeautySalon.Helpers;
using BeautySalon.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using static BeautySalon.Helpers.ClassHelpers;

namespace BeautySalon.Data
{
    public static class DbSeeder
    {
        public static async Task SeedAsync(IServiceProvider services)
        {
            using var scope = services.CreateScope();

            var context =
                scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

            var userManager =
                scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>();

            var roleManager =
                scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

           await context.Database.MigrateAsync();

            await SeedRoles(roleManager);

            await SeedUsers(userManager);

            await SeedServices(context);

            await SeedReservations(context, userManager);
        }

        private static async Task SeedRoles(RoleManager<IdentityRole> roleManager)
        {
            if (!await roleManager.RoleExistsAsync("Admin"))
            {
                await roleManager.CreateAsync(new IdentityRole("Admin"));
            }

            if (!await roleManager.RoleExistsAsync("User"))
            {
                await roleManager.CreateAsync(new IdentityRole("User"));
            }
        }

        private static async Task SeedUsers(UserManager<AppUser> userManager)
        {
            var adminEmail = "admin@salonkosmetyczny.pl";

            var admin = await userManager.FindByEmailAsync(adminEmail);

            if (admin == null)
            {
                admin = new AppUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    FirstName = "Administrator",
                    LastName = "Systemu",
                    EmailConfirmed = true
                };

                await userManager.CreateAsync(admin, "Testowe123!");
                await userManager.AddToRoleAsync(admin, "Admin");
            }

            var userEmail = "user@test.pl";

            var user = await userManager.FindByEmailAsync(userEmail);

            if (user == null)
            {
                user = new AppUser
                {
                    UserName = userEmail,
                    Email = userEmail,
                    FirstName = "Joanna",
                    LastName = "Kowalska",
                    EmailConfirmed = true,
                    PhoneNumber="555666333"
                };

                await userManager.CreateAsync(user, "Testowe123!");
                await userManager.AddToRoleAsync(user, "User");
            }
        }

        private static async Task SeedServices(ApplicationDbContext context)
        {
            if (await context.Services.AnyAsync())
            {
                return;
            }

            var services = new List<Service>
            {
                new()
                {
                    Name = "Manicure hybrydowy",
                    Description = "Profesjonalny manicure hybrydowy z opracowaniem skórek.",
                    Price = 90,
                    DurationMinutes = 60,
                    ImageUrl = "https://res.cloudinary.com/dxm3gzztk/image/upload/v1780488124/1_iv7axj.png",
                    IsActive = true
                },

                new()
                {
                    Name = "Pedicure SPA",
                    Description = "Kompleksowy pedicure z peelingiem i maską regenerującą.",
                    Price = 140,
                    DurationMinutes = 90,
                    ImageUrl = "https://res.cloudinary.com/dxm3gzztk/image/upload/v1780488152/2_vshcsg.png",
                    IsActive = true
                },

                new()
                {
                    Name = "Regulacja brwi",
                    Description = "Profesjonalna regulacja brwi dopasowana do kształtu twarzy.",
                    Price = 40,
                    DurationMinutes = 20,
                    ImageUrl = "https://res.cloudinary.com/dxm3gzztk/image/upload/v1780488157/3_eovjrh.png",
                    IsActive = true
                },

                new()
                {
                    Name = "Henna brwi i rzęs",
                    Description = "Farbowanie brwi i rzęs wraz z regulacją.",
                    Price = 60,
                    DurationMinutes = 30,
                    ImageUrl = "https://res.cloudinary.com/dxm3gzztk/image/upload/v1780488162/4_fevoqv.png",
                    IsActive = true
                },

                new()
                {
                    Name = "Oczyszczanie twarzy",
                    Description = "Dogłębne oczyszczanie skóry twarzy.",
                    Price = 150,
                    DurationMinutes = 90,
                    ImageUrl = "https://res.cloudinary.com/dxm3gzztk/image/upload/v1780488167/5_xtieze.png",
                    IsActive = true
                },

                new()
                {
                    Name = "Mikrodermabrazja",
                    Description = "Zabieg złuszczający poprawiający kondycję skóry.",
                    Price = 180,
                    DurationMinutes = 60,
                    ImageUrl = "https://res.cloudinary.com/dxm3gzztk/image/upload/v1780488172/6_nofvvi.png",
                    IsActive = true
                },

                new()
                {
                    Name = "Makijaż okolicznościowy",
                    Description = "Makijaż na wesele, studniówkę lub inną uroczystość.",
                    Price = 220,
                    DurationMinutes = 90,
                    ImageUrl = "https://res.cloudinary.com/dxm3gzztk/image/upload/v1780488178/7_dwyly7.png",
                    IsActive = true
                },

                new()
                {
                    Name = "Przedłużanie rzęs 1:1",
                    Description = "Naturalne przedłużenie rzęs metodą 1:1.",
                    Price = 200,
                    DurationMinutes = 120,
                    ImageUrl = "https://res.cloudinary.com/dxm3gzztk/image/upload/v1780488182/8_wjn3ip.png",
                    IsActive = true
                },

                new()
                {
                    Name = "Laminacja brwi",
                    Description = "Modelowanie i utrwalenie kształtu brwi.",
                    Price = 120,
                    DurationMinutes = 60,
                    ImageUrl = "https://res.cloudinary.com/dxm3gzztk/image/upload/v1780488186/9_qypqfb.png",
                    IsActive = false
                },

                new()
                {
                    Name = "Masaż twarzy Kobido",
                    Description = "Japoński liftingujący masaż twarzy.",
                    Price = 180,
                    DurationMinutes = 75,
                    ImageUrl = "https://res.cloudinary.com/dxm3gzztk/image/upload/v1780488191/10_uoji0i.png",
                    IsActive = true
                }
            };

            context.Services.AddRange(services);

            await context.SaveChangesAsync();
        }
        private static async Task SeedReservations(
    ApplicationDbContext context,
    UserManager<AppUser> userManager)
        {
            if (await context.Reservations.AnyAsync())
            {
                return;
            }

            var user =
                await userManager.FindByEmailAsync(
                    "user@test.pl");

            if (user == null)
            {
                return;
            }

            var services =
                await context.Services
                    .OrderBy(x => x.Id)
                    .ToListAsync();

            if (services.Count < 7)
            {
                return;
            }

            var reservations =
                new List<Reservation>
                {
            new Reservation
        {
            UserId = user.Id,
            ServiceId = services[0].Id,
            ServicePrice = services[0].Price,

            ReservationDate =
                DateTime.Now.AddDays(-14),

            Status =
                ReservationStatus.Approved,

            Notes = string.Empty
        },

        new Reservation
        {
            UserId = user.Id,
            ServiceId = services[1].Id,
            ServicePrice = services[1].Price,

            ReservationDate =
                DateTime.Now.AddDays(-7),

            Status =
                ReservationStatus.Rejected,

            Notes =
                "Brak dostępnego personelu w wybranym terminie."
        },

        new Reservation
        {
            UserId = user.Id,
            ServiceId = services[2].Id,
            ServicePrice = services[2].Price,

            ReservationDate =
                DateTime.Now.AddDays(5),

            Status =
                ReservationStatus.Approved,

            Notes = string.Empty
        },

        new Reservation
        {
            UserId = user.Id,
            ServiceId = services[3].Id,
            ServicePrice = services[3].Price,

            ReservationDate =
                DateTime.Now.AddDays(10),

            Status =
                ReservationStatus.Pending,

            Notes = string.Empty
        },

        new Reservation
        {
            UserId = user.Id,
            ServiceId = services[4].Id,
            ServicePrice = services[4].Price,

            ReservationDate =
                DateTime.Now.AddDays(15),

            Status =
                ReservationStatus.Rejected,

            Notes =
                "Wybrany termin został już zarezerwowany."
        }
                };

            context.Reservations.AddRange(
                reservations);

            await context.SaveChangesAsync();
        }
    }
}
