using Autofac;
using Common;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using WebFramework.Configuration;
using WebFramework.CustomMapping;
using WebFramework.Middlewares;
using WebFramework.Swagger;
using Serilog;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.WebSockets;
using System;
using Google.Apis.Auth.OAuth2;
using System.IO;
using System.Threading;
using System.Threading.Tasks;


namespace GVEX.API
{
    public class Startup
    {
        private readonly SiteSettings _siteSetting;
        private readonly NotifSettings _notifSettings;
        string devCorsPolicy = "AllowOrigin";
        //string devCorsPolicy = "devCorsPolicy";

        public IConfiguration Configuration { get; }

        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;

            _siteSetting = configuration.GetSection(nameof(SiteSettings)).Get<SiteSettings>();
            _notifSettings = configuration.GetSection(nameof(NotifSettings)).Get<NotifSettings>();
        }

        public void ConfigureServices(IServiceCollection services)
        {
            services.Configure<SiteSettings>(Configuration.GetSection(nameof(SiteSettings)));
            services.InitializeAutoMapper();
            services.AddDbContext(Configuration);
            services.AddHttpClient();
            services.AddCustomIdentity(_siteSetting.IdentitySettings);
            services.AddClaimBasedAuthorization();
            services.AddMinimalMvc();
            services.AddJwtAuthentication(_siteSetting.JwtSettings);
            services.AddCustomApiVersioning();
            services.AddIdentitySwagger();
            services.AddHttpContextAccessor();

            services.AddCors(options =>
            {
                options.AddPolicy(devCorsPolicy, builder =>
                {
                    builder
                        .WithOrigins(
                        "http://localhost:3000",
                        "http://168.119.204.33:7070",
                        "http://168.119.204.33:80",
                        "http://168.119.204.33",
                        "http://azharlessan.com"
                        )
                        .AllowAnyHeader()
                        .AllowAnyMethod()
                        .AllowCredentials();
                });
            });

        }

        public void ConfigureContainer(ContainerBuilder builder)
        {
            builder.AddServices();
        }

        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            app.UseCustomExceptionHandler();
            app.UseHsts(env);
            app.UseHttpsRedirection();
            app.UseSwaggerAndUI();
            app.UseSerilogRequestLogging();
            app.UseRouting();
            app.UseAuthentication();
            app.UseAuthorization();
            app.UseStaticFiles();
            app.UseCors(devCorsPolicy);
            app.UseEndpoints(config =>
            {
                config.MapControllers();
            });


        }
    }
}
