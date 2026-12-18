using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.OpenApi.Models;
using SWI.SoftStock.ServerApps.DataModel2;
using SWI.SoftStock.ServerApps.MailSender;
using System;
using System.Collections.Generic;
using System.Configuration;

namespace SWI.SoftStock.WebApi.IIS2
{
    public class Startup
    {
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public IConfiguration Configuration { get; }

        // This method gets called by the runtime. Use this method to add services to the container.
        // For more information on how to configure your application, visit https://go.microsoft.com/fwlink/?LinkID=398940
        public void ConfigureServices(IServiceCollection services)
        {
            services.AddDbContextFactory<MainDbContext>(options => options
              .UseLazyLoadingProxies()
              .UseSqlServer(Configuration.GetConnectionString("DefaultConnection")));

            services.AddOAuth(Configuration);
            services.AddServicesApi(Configuration);
            services.AddMailSender(Configuration);
            services.AddCors();

            services.AddMvc(x =>
            {
                x.EnableEndpointRouting = false;
            }).AddNewtonsoftJson();

            services.AddRouting(x => x.LowercaseUrls = true);
            services.AddLoggingCustomized(Configuration);
            services.AddSwaggerGen(c =>
            {
                c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    Description = @"JWT Authorization header using the Bearer scheme. Enter 'Bearer' [space] and then your token in the text input below. Example: 'Bearer 12345abcdef'",
                    Name = "Authorization",
                    In = ParameterLocation.Header,
                    Type = SecuritySchemeType.ApiKey,
                    Scheme = "Bearer"
                });

                c.AddSecurityRequirement(new OpenApiSecurityRequirement()
                {
                    {
                        new OpenApiSecurityScheme
                        {
                            Reference = new OpenApiReference
                            {
                                Type = ReferenceType.SecurityScheme,
                                Id = "Bearer"
                            },
                            Scheme = "oauth2",
                            Name = "Bearer",
                            In = ParameterLocation.Header
                        },
                        new List<string>()
                    }
                });
            });
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env, ILoggerFactory loggerFactory)
        {
           // loggerFactory.AddLog4Net();
            app.ConfigureExceptionHandler();
            // Enable middleware to serve generated Swagger as a JSON endpoint.
            app.UseSwagger();

            // Enable middleware to serve swagger-ui (HTML, JS, CSS, etc.),
            // specifying the Swagger JSON endpoint.
            app.UseSwaggerUI(c =>
            {
                c.SwaggerEndpoint("/swagger/v1/swagger.json", "My API V1");
            });

            app.UseCors(x => x
                .AllowAnyMethod()
                .AllowAnyHeader()
                .SetIsOriginAllowed(origin => true) // allow any origin
                .AllowCredentials()); // allow credentials
            app.UseAuthentication();
            app.UseAuthorization();
            app.UseRouting();

            app.MapWhen(context => context.Request.Path == "/healthz", branch => branch.Run(async context =>
            {
                context.Response.StatusCode = StatusCodes.Status200OK;
                await context.Response.WriteAsync("Healthy");
            }));

            app.MapWhen(context => context.Request.Path == "/livez", branch => branch.Run(async context =>
            {
                context.Response.StatusCode = StatusCodes.Status200OK;
                await context.Response.WriteAsync("Alive");
            }));

            app.MapWhen(context => context.Request.Path == "/readyz", branch => branch.Run(async context =>
            {
                try
                {
                    var dbFactory = context.RequestServices.GetRequiredService<IDbContextFactory<MainDbContext>>();
                    await using var dbContext = await dbFactory.CreateDbContextAsync(context.RequestAborted);
                    var isConnected = await dbContext.Database.CanConnectAsync(context.RequestAborted);
                    context.Response.StatusCode = isConnected ? StatusCodes.Status200OK : StatusCodes.Status503ServiceUnavailable;
                    await context.Response.WriteAsync(isConnected ? "Ready" : "Not Ready");
                }
                catch (OperationCanceledException) when (context.RequestAborted.IsCancellationRequested)
                {
                }
                catch (Exception)
                {
                    context.Response.StatusCode = StatusCodes.Status503ServiceUnavailable;
                    await context.Response.WriteAsync("Not Ready");
                }
            }));

            app.UseMvc();
        }
    }
}
