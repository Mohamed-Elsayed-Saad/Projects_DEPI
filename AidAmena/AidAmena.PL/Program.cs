
using AidAmena.BLL.Interfaces;
using AidAmena.BLL.Services;
using AidAmena.DAL.Database;
using AidAmena.DAL.Repo.Abstraction;
using AidAmena.DAL.Repo.Implemention;
using AidAmena.DAL.Repo.Impelementation;
using AidAmena.DAL.Repo.Implementation;
using AidAmena.PL.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace AidAmena.PL
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();

            var authentication = builder.Services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = "ApplicationCookie";
                options.DefaultChallengeScheme = "ApplicationCookie";
                options.DefaultSignInScheme = "ExternalCookie";
            }).AddCookie("ApplicationCookie", options =>
            {
                options.Cookie.Name = ".AidAmena.Auth";
                options.Cookie.HttpOnly = true;
                options.Cookie.SameSite = SameSiteMode.Lax;
                options.ExpireTimeSpan = TimeSpan.FromDays(30);
                options.SlidingExpiration = true;
                options.Events.OnValidatePrincipal = async context =>
                {
                    // Logout must always be able to clear the browser cookie, even if the
                    // database is unavailable or the browser cancels another request.
                    if (context.HttpContext.Request.Path.Equals("/Auth/Logout", StringComparison.OrdinalIgnoreCase))
                        return;

                    var userId = context.Principal?.FindFirstValue(ClaimTypes.NameIdentifier);
                    var role = context.Principal?.FindFirstValue(ClaimTypes.Role);
                    if (userId == "admin" && role == "Admin")
                        return;

                    var db = context.HttpContext.RequestServices.GetRequiredService<AidAmenaDbContext>();
                    var user = (Role: (string?)null, Stauts: (string?)null, Exists: false);
                    try
                    {
                        var userRecord = await db.Users.AsNoTracking()
                            .Where(candidate => candidate.Id == userId)
                            .Select(candidate => new { candidate.Role, candidate.Stauts })
                            .FirstOrDefaultAsync(context.HttpContext.RequestAborted);
                        if (userRecord is not null)
                            user = (userRecord.Role, userRecord.Stauts, true);
                    }
                    catch (OperationCanceledException)
                    {
                        // Request cancellation is normal during navigation/logout. Do not let
                        // it escape the cookie event and become an unhandled exception.
                        return;
                    }

                    if (!user.Exists || !string.Equals(user.Stauts, "Active", StringComparison.OrdinalIgnoreCase) ||
                        !string.Equals(user.Role, role, StringComparison.OrdinalIgnoreCase))
                    {
                        context.RejectPrincipal();
                        await context.HttpContext.SignOutAsync("ApplicationCookie");
                    }
                };
            }).AddCookie("ExternalCookie", options =>
            {
                options.Cookie.Name = ".AidAmena.External";
                options.ExpireTimeSpan = TimeSpan.FromMinutes(10);
            });

            var googleClientId = builder.Configuration["Authentication:Google:ClientId"];
            var googleClientSecret = builder.Configuration["Authentication:Google:ClientSecret"];
            if (!string.IsNullOrWhiteSpace(googleClientId) && !string.IsNullOrWhiteSpace(googleClientSecret))
                authentication.AddGoogle("Google", options =>
                {
                    options.ClientId = googleClientId;
                    options.ClientSecret = googleClientSecret;
                    options.SignInScheme = "ExternalCookie";
                    options.CallbackPath = "/signin-google";
                    options.Scope.Add("email");
                });

            var facebookAppId = builder.Configuration["Authentication:Facebook:AppId"];
            var facebookAppSecret = builder.Configuration["Authentication:Facebook:AppSecret"];
            if (!string.IsNullOrWhiteSpace(facebookAppId) && !string.IsNullOrWhiteSpace(facebookAppSecret))
                authentication.AddFacebook("Facebook", options =>
                {
                    options.AppId = facebookAppId;
                    options.AppSecret = facebookAppSecret;
                    options.SignInScheme = "ExternalCookie";
                    options.CallbackPath = "/signin-facebook";
                    options.Fields.Add("email");
                    options.Scope.Add("email");
                    options.Events.OnRemoteFailure = context =>
                    {
                        var role = "Customer";
                        if (context.Properties is { } properties &&
                            properties.Items.TryGetValue("role", out var requestedRole))
                        {
                            role = requestedRole;
                        }
                        role = string.IsNullOrWhiteSpace(role) ? "Customer" : role;

                        context.HandleResponse();
                        context.Response.Redirect($"/Auth/ExternalLoginCancelled?role={Uri.EscapeDataString(role)}");
                        return Task.CompletedTask;
                    };
                });

            // Database
            var connectionString = builder.Configuration.GetConnectionString("Default")
                ?? "Server=.\\SQLEXPRESS;Database=Aid_Amena_Dev;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=true";
            builder.Services.AddDbContext<AidAmenaDbContext>(options => options.UseSqlServer(connectionString));

            // Prototype authentication (temporary in-memory account store)
            builder.Services.AddScoped<IAuthService, AuthService>();
            builder.Services.AddHttpClient<IEmailSender, EmailJsEmailSender>();
            builder.Services.AddHttpClient("Stripe", client => client.Timeout = TimeSpan.FromSeconds(30));
            builder.Services.AddScoped<StripeCheckoutService>();
            builder.Services.AddHttpClient<GeminiAssistantService>(client => client.Timeout = TimeSpan.FromSeconds(45));
            builder.Services.AddDistributedMemoryCache();
            builder.Services.AddSession(options =>
            {
                options.IdleTimeout = TimeSpan.FromHours(8);
                options.Cookie.HttpOnly = true;
                options.Cookie.IsEssential = true;
            });

            // Governorate
            builder.Services.AddScoped<IGovernorateRepo, GovernorateRepo>();
            builder.Services.AddScoped<IGovernorateService, GovernorateService>();

            // City
            builder.Services.AddScoped<ICityRepo, CityRepo>();
            builder.Services.AddScoped<ICityService, CityService>();

            // Village
            builder.Services.AddScoped<IVillageRepo, VillageRepo>();
            builder.Services.AddScoped<IVillageService, VillageService>();

            // Category
            builder.Services.AddScoped<ICategoryRepo, CategoryRepo>();
            builder.Services.AddScoped<ICategoryService, CategoryService>();

            // SubCategory
            builder.Services.AddScoped<ISubCategoryRepo, SubCategoryRepo>();
            builder.Services.AddScoped<ISubCategoryService, SubCategoryService>();

            builder.Services.AddScoped<IAddressRepo, AddressRepo>();
            builder.Services.AddScoped<IAddressService, AddressService>();
            builder.Services.AddScoped<IArtisanRepo, ArtisanRepo>();
            builder.Services.AddScoped<ICertificateRepo, CertificateRepo>();
            builder.Services.AddScoped<IArtisanWorkingHourRepo, ArtisanWorkingHourRepo>();
            builder.Services.AddScoped<IPortfolioItemRepo, PortfolioItemRepo>();
            builder.Services.AddScoped<IArtisanService, ArtisanService>();
            builder.Services.AddScoped<ICertificateService, CertificateService>();
            builder.Services.AddScoped<IWorkingHourService, WorkingHourService>();
            builder.Services.AddScoped<IPortfolioItemService, PortfolioItemService>();
            builder.Services.AddScoped<IFileService, FileService>();
            builder.Services.AddScoped<IAdditionalCostRepo, AdditionalCostRepo>();
            builder.Services.AddScoped<IPaymentRepo, PaymentRepo>();
            builder.Services.AddScoped<IReviewRepo, ReviewRepo>();
            builder.Services.AddScoped<IComplaintRepo, ComplaintRepo>();
            builder.Services.AddScoped<IMarketplaceService, MarketplaceService>();

            var app = builder.Build();

            // Keep the local Development database schema in sync with the EF model
            // before authenticated requests query entities that use newly added columns.
            if (app.Environment.IsDevelopment())
            {
                using var scope = app.Services.CreateScope();
                var db = scope.ServiceProvider.GetRequiredService<AidAmenaDbContext>();
                db.Database.Migrate();
            }

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();   // keep it: uploaded files live in wwwroot/uploads
            app.UseRouting();
            app.UseSession();

            app.UseAuthentication();
            app.Use(async (context, next) =>
            {
                if (context.User.Identity?.IsAuthenticated == true &&
                    string.IsNullOrWhiteSpace(context.Session.GetString("Auth.UserId")))
                {
                    var userId = context.User.FindFirstValue(ClaimTypes.NameIdentifier);
                    var role = context.User.FindFirstValue(ClaimTypes.Role);
                    var name = context.User.FindFirstValue(ClaimTypes.Name);
                    var email = context.User.FindFirstValue(ClaimTypes.Email);
                    var phone = context.User.FindFirstValue(ClaimTypes.MobilePhone);
                    if (!string.IsNullOrWhiteSpace(userId) && !string.IsNullOrWhiteSpace(role))
                    {
                        context.Session.SetString("Auth.UserId", userId);
                        context.Session.SetString("Auth.Role", role);
                        context.Session.SetString("Auth.UserName", name ?? string.Empty);
                        context.Session.SetString("Auth.Email", email ?? string.Empty);
                        context.Session.SetString("Auth.Phone", phone ?? string.Empty);
                    }
                }

                await next();
            });
            app.UseAuthorization();

            app.MapStaticAssets();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();

            app.Run();
        }
    }
}
