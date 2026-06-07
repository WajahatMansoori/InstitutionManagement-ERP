using IMERP.Application.Interfaces.InstituteSetup;
using IMERP.Application.Interfaces.LookUp;
using IMERP.Application.Services.InstituteSetup;
using IMERP.Application.Services.LookUp;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Shared.Authentication;
using Shared.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IMERP.Application
{
    public static class ServiceCollectionExtension
    {
        public static IServiceCollection AddInstitutionServices(this IServiceCollection services,string dbConnectionString)
        {
            services.AddDbContext<AppDbContext>(options =>
                    options.UseSqlServer(dbConnectionString, sqlOptions =>
                    {
                        sqlOptions.EnableRetryOnFailure();
                    }));

           
            services.AddScoped<ILookUpService, LookUpService>();
            services.AddScoped<IAuthService, AuthService>();
            services.AddScoped<ITokenHelper, TokenHelper>();
            services.AddScoped<IStartupSeederService, StartupSeederService>();

            return services;
        }
    }
}
