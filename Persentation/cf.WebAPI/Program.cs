using AspNetCoreRateLimit;
using cf.Application.Common;
using cf.Application.DTOs.CategoryDtos;
using cf.Application.Interfaces;
using cf.Application.Mapping.CategoryMapping;
using cf.Application.Mapping.MenuItemMapping;
using cf.Application.Services.Abstract;
using cf.Application.Services.Concrete;
using cf.Application.Validators.Category;
using cf.Infrastructure.DependencyInjection;
using cf.Persistance.Context;
using cf.Persistance.Identity;
using cf.Persistance.Middlewares;
using cf.Persistance.Repository;
using FluentValidation;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Scalar.AspNetCore;
using Serilog;
using Serilog.Sinks.MSSqlServer;
using System.Collections.ObjectModel;
using System.Reflection;
using System.Text;

namespace cf.WebAPI
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.           

            builder.Services.AddDbContext<AppDbContext>(opt =>
             {
                 var conf = builder.Configuration;
                 var database = conf.GetConnectionString("DefaultConnection");
                 opt.UseSqlServer(database);
             });
            builder.Services.AddDbContext<AppIdentityDbContext>(opt =>
            {
                var conf = builder.Configuration;
                var database = conf.GetConnectionString("DefaultConnection");
                opt.UseSqlServer(database);
            });
            builder.Services.AddIdentity<AppIdentityUser, AppIdentityRole>(opt =>
            {
                opt.User.RequireUniqueEmail = true;
                opt.Password.RequireDigit = false;
                opt.Password.RequiredLength = 6;
                opt.Password.RequireLowercase = false;
                opt.Password.RequireUppercase = false;
                opt.Password.RequireNonAlphanumeric = false;
            }).AddEntityFrameworkStores<AppIdentityDbContext>()
            .AddDefaultTokenProviders();

            // service ve repository emeliyyatlarinin register edilmesi  daha sonra bunu umumilesdiriceyik 
            builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));

            //butun registerler bu clasin icindedir 
            builder.Services.AddInfrastructure();
            //AutoMappingin register  edilmesi
            builder.Services.AddAutoMapper(typeof(CategoryAutoMapping).Assembly);


            // FluentValidationlarin register edilmesi
            builder.Services.AddValidatorsFromAssembly(typeof(CreateCategoryDto).Assembly);
            //jwt 
            builder.Services.AddAuthentication(opt =>
            {
                opt.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                opt.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            }).AddJwtBearer(o =>
            {
                o.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = builder.Configuration["Jwt:Issuer"],
                    ValidAudience = builder.Configuration["Jwt:Audience"],
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]))
                };
            });
            builder.Services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new OpenApiInfo { Title = "cf.WebAPI", Version = "v1" });
                c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    Description = "JWT Token daxil edin. Format: Bearer {token}",
                    Name = "Authorization",
                    In = ParameterLocation.Header,
                    Type = SecuritySchemeType.Http,
                    Scheme = "bearer",
                    BearerFormat = "JWT"
                });
                c.AddSecurityRequirement(new OpenApiSecurityRequirement
                {
                     {
                        new OpenApiSecurityScheme
                          {
                             Reference = new OpenApiReference
                              {
                                Type = ReferenceType.SecurityScheme,
                                 Id = "Bearer"
                              }
                          },
                             Array.Empty<string>()
                     }
                });
            });

            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddHttpContextAccessor();
            builder.Services.AddControllers();


            //serilog config
            Log.Logger = new LoggerConfiguration()
                .ReadFrom.Configuration(builder.Configuration)
                .Enrich.FromLogContext()
                .CreateLogger();


            builder.Host.UseSerilog();

            builder.Services.AddMemoryCache();
            builder.Services.Configure<IpRateLimitOptions>(
                builder.Configuration.GetSection("IpRateLimiting"));
            builder.Services.AddInMemoryRateLimiting();
            builder.Services.AddSingleton<IRateLimitConfiguration,RateLimitConfiguration>();

            var app = builder.Build();

            app.MapScalarApiReference(opt =>
            {
                opt.Title = "kafeApi v1";
                opt.Theme = ScalarTheme.BluePlanet;
                opt.DefaultHttpClient = new(ScalarTarget.Http, ScalarClient.Http11);
            });
            //if (app.Environment.IsDevelopment())
            //{
            //    app.UseSwagger();
            //    app.UseSwaggerUI();
            //}
            app.UseIpRateLimiting();
            app.UseSwagger();
            app.UseSwaggerUI();
            app.UseHttpsRedirection();
            app.UseMiddleware<SerilogMiddleware>();
            app.UseAuthentication();
            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
