using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Myrsik.Data.Context;
using Myrsik.Data.Repositories;
using Myrsik.Data.Interfaces;
using Myrsik.Filters;
using Myrsik.Services;
using Myrsik.Middleware;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.WebEncoders;
using System.Text.Unicode;
using System.Text.Encodings.Web;
using Microsoft.Net.Http.Headers;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.AspNetCore.Routing;
using System;

namespace Myrsik
{
    public class Startup
    {
        public Startup(IConfiguration configuration, IWebHostEnvironment env)
        {
            Configuration = configuration;
            Environment = env;
        }

        public IConfiguration Configuration { get; }
        public IWebHostEnvironment Environment { get; }

        public void ConfigureServices(IServiceCollection services)
        {
            services.AddLogging(logging =>
            {
                logging.ClearProviders();
                logging.AddConsole();
                logging.AddDebug();
                logging.SetMinimumLevel(LogLevel.Information);
            });
            
            var connection = Configuration.GetConnectionString("DefaultConnection");
            services.AddDbContext<DataContext>(options =>
                options.UseSqlServer(connection));

            services.AddSession(options =>
            {
                options.IdleTimeout = TimeSpan.FromMinutes(30);
                options.Cookie.HttpOnly = true;
                options.Cookie.IsEssential = true;
            });

            services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
                .AddCookie(options =>
                {
                    options.LoginPath = "/Admin/Login";
                    options.AccessDeniedPath = "/StatusCode/AccessDenied";
                    options.ExpireTimeSpan = TimeSpan.FromDays(10);
                    options.SlidingExpiration = true;
                    options.Cookie.HttpOnly = true;
                    options.Cookie.IsEssential = true;
                });

            services.Configure<WebEncoderOptions>(options =>
            {
                options.TextEncoderSettings = new TextEncoderSettings(UnicodeRanges.All);
            });
            services.AddScoped<ValidateRecaptchaFilterAttribute>();
            services.AddControllersWithViews();
            //services.AddControllersWithViews(options =>
            //{
            //    options.Filters.Add<ValidateRecaptchaFilterAttribute>();
            //});

            services.Configure<RouteOptions>(opts =>
            {
                opts.LowercaseUrls = true;
            });

            services.AddResponseCompression(options =>
            {
                options.EnableForHttps = true;
            });

            services.AddScoped<ILogService, LogService>();
            services.AddScoped<IIdentificationService, IdentificationService>();
            services.AddScoped<IViberService, ViberService>();
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<IRoleRepository, RoleRepository>();
            services.AddScoped<IUserRoleRepository, UserRoleRepository>();
            services.AddScoped<ICustomerRepository, CustomerRepository>();
            services.AddScoped<ICategoryRepository, CategoryRepository>();
            services.AddScoped<IProductRepository, ProductRepository>();
            services.AddScoped<IProductHistoryRepository, ProductHistoryRepository>();
            services.AddScoped<IOrderRequestRepository, OrderRequestRepository>();
            services.AddScoped<IOrderRepository, OrderRepository>();
            services.AddScoped<IOrderCommentRepository, OrderCommentRepository>();

            services.AddSingleton<IConfiguration>(Configuration);
            services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();
            services.AddSingleton<IActionContextAccessor, ActionContextAccessor>();

            // Для AutoMapper в .NET 6
            services.AddAutoMapper(typeof(Startup).Assembly);
        }

        public void Configure(IApplicationBuilder app, IWebHostEnvironment env, ILoggerFactory loggerFactory, DataContext context)
        {
            Data.Common.Log.Initialize(loggerFactory);
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }
            else
            {
                app.UseExceptionHandler("/StatusCode/Error");
                app.UseHsts();
            }
            
            app.UseResponseCompression();
            app.UseStatusCodePagesWithReExecute("/StatusCode/{0}");

            // Кастомное middleware
            app.UseSitemapMiddleware();

            // Инициализация БД
            DbInitializer.Initialize(context);

            app.UseHttpsRedirection();

            // Статические файлы ПЕРЕД Routing
            app.UseStaticFiles(new StaticFileOptions
            {
                OnPrepareResponse = ctx =>
                {
                    const int durationInSeconds = 60 * 60 * 24 * 30;
                    ctx.Context.Response.Headers[HeaderNames.CacheControl] =
                        "public,max-age=" + durationInSeconds;
                }
            });

            app.UseRouting();

            app.UseAuthentication();
            app.UseAuthorization();

            app.UseSession();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers(); 

                endpoints.MapControllerRoute(
                   name: "home",
                   pattern: "{action=Index}/{id?}",
                   defaults: new { controller = "Home" });

                endpoints.MapControllerRoute(
                    name: "default",
                    pattern: "{controller=Home}/{action=Index}/{id?}");

                endpoints.MapControllerRoute(
                   name: "category",
                   pattern: "{categoryName}",
                   defaults: new { controller = "Home", action = "ViewCategory" });

                endpoints.MapControllerRoute(
                   name: "product",
                   pattern: "{categoryName}/{productName}",
                   defaults: new { controller = "Home", action = "ProductDetails" });
            });
        }
    }
}