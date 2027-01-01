
using BLL.BL;
using Microsoft.AspNetCore.Authentication.Cookies;

namespace BLL.Common
{
    public static class ModularBussinesLogicLayer
    {
        public static IServiceCollection AddBussinesInBll(this IServiceCollection services)
        {
            #region Custem Services
            services.AddScoped<ICategories, ClsCategories>();
            services.AddScoped<Iitems, ClsItems>();
            services.AddScoped<IitemTypes, ClsItemTypes>();
            services.AddScoped<IOs, ClsOs>();
            services.AddScoped<IItemImages, ClsItemImages>();
            services.AddScoped<ISalesInvoiceItems, ClsSalesInvoiceItems>();
            services.AddScoped<ISalesInvoice, ClsSalesInvoice>();
            #endregion

            #region Identity
            services.AddIdentity<AppUser, IdentityRole>(options =>
                {
                    options.Password.RequiredLength = 8;
                    options.Password.RequireNonAlphanumeric = true;
                    options.Password.RequireUppercase = true;
                    options.User.RequireUniqueEmail = true;
                })
                .AddEntityFrameworkStores<LapShopContext>();
            #endregion

            #region Cookies
            services.ConfigureApplicationCookie(options =>
               {
                   options.AccessDeniedPath = "/Users/AccessDenied";
                   options.Cookie.Name = "Cookie";
                   options.Cookie.HttpOnly = true;
                   options.ExpireTimeSpan = TimeSpan.FromMinutes(720);
                   options.LoginPath = "/Users/Login";
                   options.ReturnUrlParameter = CookieAuthenticationDefaults.ReturnUrlParameter;
                   options.SlidingExpiration = true;
               });
            return services; 
            #endregion
        }
    }
}
