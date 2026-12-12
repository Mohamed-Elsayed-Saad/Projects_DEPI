
using AidAmena.BLL.Interfaces;
using AidAmena.BLL.Services;
using AidAmena.DAL.Database;
using AidAmena.DAL.Repo.Abstraction;
using AidAmena.DAL.Repo.Implemention;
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

            // Database
            builder.Services.AddScoped<AidAmenaDbContext>();
            builder.Services.AddDbContext<AidAmenaDbContext>(options =>
            options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
            // Artisan
            builder.Services.AddScoped<IArtisanRepo, ArtisanRepo>();
            builder.Services.AddScoped<IArtisanService, ArtisanService>();

            // Certificate
            builder.Services .AddScoped<ICertificateRepo, CertificateRepo>();
            builder.Services.AddScoped<ICertificateService, CertificateService>();

            // PortfolioItem
            builder.Services.AddScoped<IPortfolioItemRepo, PortfolioItemRepo>();
            builder.Services.AddScoped<IPortfolioItemService, PortfolioItemService>();
            //builder.Services.AddScoped<IPortfolioService, PortfolioService>();

            // ArtisanWorkingHour
            builder.Services.AddScoped<IArtisanWorkingHourRepo, ArtisanWorkingHourRepo>();
            builder.Services.AddScoped<IWorkingHourService, WorkingHourService>();

            // FileService
            builder.Services.AddScoped<IFileService, FileService>();


            // Prototype authentication (temporary in-memory account store)
            builder.Services.AddSingleton<IAuthService, AuthService>();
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
            // Payment
            builder.Services.AddScoped<IPaymentRepo, AidAmena.DAL.Repo.Implementation.PaymentRepo>();
            builder.Services.AddScoped<IPaymentService, PaymentService>();

	   // Review
	   builder.Services.AddScoped<IReviewRepo, AidAmena.DAL.Repo.Implementation.ReviewRepo>();
           builder.Services.AddScoped<IReviewService, ReviewService>();

           // Complaint
	   builder.Services.AddScoped<IComplaintRepo, AidAmena.DAL.Repo.Implementation.ComplaintRepo>();
	   builder.Services.AddScoped<IComplaintService, ComplaintService>();

	   // UsedMaterial
	   builder.Services.AddScoped<IUsedMaterialRepo, AidAmena.DAL.Repo.Implementation.UsedMaterialRepo>();
	   builder.Services.AddScoped<IUsedMaterialService, UsedMaterialService>();		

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



