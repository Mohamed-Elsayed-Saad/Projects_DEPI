
using AidAmena.BLL.Interfaces;
using AidAmena.BLL.Services;
using AidAmena.DAL.Database;
using AidAmena.DAL.Repo.Abstraction;
using AidAmena.DAL.Repo.Implemention;
using AidAmena.DAL.Repo.Impelementation;
using AidAmena.DAL.Repo.Implementation;
using AidAmena.PL.Services;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;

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
                options.DefaultSignInScheme = "ExternalCookie";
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
                });

            // Database
            var connectionString = builder.Configuration.GetConnectionString("Default")
                ?? "Server=.\\SQLEXPRESS;Database=Aid_Amena_Dev;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=true";
            builder.Services.AddDbContext<AidAmenaDbContext>(options => options.UseSqlServer(connectionString));

            // Prototype authentication (temporary in-memory account store)
            builder.Services.AddScoped<IAuthService, AuthService>();
            builder.Services.AddTransient<IEmailSender, SmtpEmailSender>();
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
            builder.Services.AddScoped<IAdditionalCostRepo, AdditionalCostRepo>();
            builder.Services.AddScoped<IPaymentRepo, PaymentRepo>();
            builder.Services.AddScoped<IReviewRepo, ReviewRepo>();
            builder.Services.AddScoped<IComplaintRepo, ComplaintRepo>();
            builder.Services.AddScoped<IMarketplaceService, MarketplaceService>();

            var app = builder.Build();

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
