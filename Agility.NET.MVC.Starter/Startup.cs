using System;
using Agility.NET.FetchAPI.Helpers;
using Agility.NET.FetchAPI.Services;
using Agility.NET.MVC.Starter.Util.Middleware;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;


namespace Agility.NET.MVC.Starter
{
    public class Startup
    {
        public Startup(IConfiguration configuration, IWebHostEnvironment env)
        {
            Configuration = configuration;
        }

        public IConfiguration Configuration { get; }

        /// <summary>
        /// Who may show this site in a frame. Agility CMS frames the site from https://app.agilitycms.com
        /// for preview and Web Studio editing, so it must stay in the list.
        /// To let another site frame yours, add its origin, e.g. "https://intranet.example.com".
        /// </summary>
        private static readonly string[] FrameAncestors = { "'self'", "https://app.agilitycms.com" };


        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services)
        {
            services.AddRazorPages();

            services.Configure<AppSettings>(Configuration.GetSection("AppSettings"));

            services.AddHttpContextAccessor();

            services.AddHttpClient<FetchApiService>();

            services.AddSingleton<AgilityRouteTransformer>();
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {

            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }
            else
            {
                app.UseExceptionHandler("/Error");
                app.UseHsts();
            }

            // Send frame-ancestors on every response, error pages included
            app.Use(async (context, next) =>
            {
                context.Response.OnStarting(() =>
                {
                    context.Response.Headers["Content-Security-Policy"] = $"frame-ancestors {string.Join(" ", FrameAncestors)}";
                    return System.Threading.Tasks.Task.CompletedTask;
                });
                await next();
            });

            app.UseMiddleware<AgilityRedirectMiddleware>();
            app.UseHttpsRedirection();
            app.UseStaticFiles();
            app.UseRouting();
            app.UseAuthorization();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapRazorPages();
                endpoints.MapDynamicPageRoute<AgilityRouteTransformer>("/{**slug}");
            });
        }
    }
}
