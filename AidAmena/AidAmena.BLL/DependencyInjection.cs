using AidAmena.BLL.Services.Abstraction;
using AidAmena.BLL.Services.Implementation;
using AidAmena.DAL.Database;
using AidAmena.DAL.Repo.Abstraction;
using AidAmena.DAL.Repo.Implemention;
using Microsoft.Extensions.DependencyInjection;

namespace AidAmena.BLL
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddBusinessLogicLayer(this IServiceCollection services)
        {
            // DAL Registration
            services.AddDbContext<AidAmenaDbContext>();
            services.AddScoped<IUnitOfWork, UnitOfWork>();

            // BLL State & Services
            services.AddSingleton<AdminDataStore>();
            services.AddScoped<IAdminAuthService, AdminAuthService>();
            services.AddScoped<IAdminOverviewService, AdminOverviewService>();
            services.AddScoped<IAdminUserService, AdminUserService>();
            services.AddScoped<IAdminArtisanService, AdminArtisanService>();
            services.AddScoped<IAdminCatalogService, AdminCatalogService>();
            services.AddScoped<IAdminOrderService, AdminOrderService>();
            services.AddScoped<IAdminPaymentService, AdminPaymentService>();
            services.AddScoped<IAdminReviewService, AdminReviewService>();
            services.AddScoped<IAdminComplaintService, AdminComplaintService>();
            services.AddScoped<IAdminSettingsService, AdminSettingsService>();

            return services;
        }
    }
}
