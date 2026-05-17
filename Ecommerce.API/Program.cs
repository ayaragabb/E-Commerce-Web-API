
using AutoMapper;
using Ecommerce.API.CustomMiddlewares;
using Ecommerce.API.ExsitantionMethods;
using Ecommerce.API.Factories;
using Ecommerce.API.MapperProfile;
using Ecommerce.Services.Abstraction;
using ECommerce.Domain.Contract;
using ECommerce.Domain.Entities.IdentityModule;
using ECommerce.Persistence.Data.DataSeeding;
using ECommerce.Persistence.Data.DbContexts;
using ECommerce.Persistence.IdentityData.DataSeed;
using ECommerce.Persistence.IdentityData.DbContexts;
using ECommerce.Persistence.Repositories;
using ECommerce.Services;
using ECommerce.Services.MapperProfile;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using StackExchange.Redis;
using System.Text;
using System.Threading.Tasks;

namespace Ecommerce.API
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            #region DI Managment
            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            builder.Services.AddCors(opt =>
            {
                opt.AddPolicy( 

                    "DevelopmentPolicy",
                    builder =>
                    {      // any url         //any get or post.. //any Clint
                        builder.AllowAnyHeader().AllowAnyMethod().AllowAnyOrigin();
                    }
                    );
            });

            builder.Services.AddDbContext<StoreDbContext>(option =>
            {
                option.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
            }
            );

            builder.Services.AddKeyedScoped<IDataIntializer, DataIntializer>("Defualt");

            builder.Services.AddKeyedScoped<IDataIntializer, IdentityDataIntalizer>("Identity");

            builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

            // builder.Services.AddAutoMapper(X => X.AddProfile<ProductProfile>());
            // builder.Services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());

            //  builder.Services.AddAutoMapper(typeof(ProductProfile).Assembly);

            builder.Services.AddAutoMapper(typeof(ServicesAssemblyReference).Assembly);



            builder.Services.AddScoped<IProductService, ProductService>();

            builder.Services.AddTransient<ProductPictureURLResolver>();

            builder.Services.AddSingleton<IConnectionMultiplexer>(sp =>
            {
                return ConnectionMultiplexer.Connect(builder.Configuration.GetConnectionString("RedicConnection")!);
            });

            builder.Services.AddScoped<IBasketRepository, BasketRepository>();
            builder.Services.AddScoped<IBasketService, BasketService>();
            builder.Services.AddScoped<ICachRepository, CachRepository>();
            builder.Services.AddScoped<ICachService, CachService>();

            builder.Services.AddScoped<IAuthenticationService, AuthenticationService>();
            #endregion
            WebApplication app;

            builder.Services.Configure<ApiBehaviorOptions>(option =>
            {
                option.InvalidModelStateResponseFactory = ApiReponseFactory.GenerateApiValidationResponse;
            }

            );

            builder.Services.AddDbContext<StoreIdentityDbContext>(options =>
            {
                options.UseSqlServer(builder.Configuration.GetConnectionString("IdentityConnection"));
            });

            builder.Services.AddIdentityCore<ApplactionUser>()                       
                // AddIdentityCore is ligt more than AddIdentity it add what i want
                     .AddRoles<IdentityRole>()
                     .AddEntityFrameworkStores<StoreIdentityDbContext>();
            //  builder.Services.AddIdentity<ApplactionUser, IdentityRole>()
            //  .AddEntityFrameworkStores<StoreIdentityDbContext>();
            //   // AddIdentity Add All Manager i donnot it

            builder.Services.AddAuthentication(option =>
            {
                option.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;

                option.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            }).AddJwtBearer(option =>
            {
                option.SaveToken = true;
                option.TokenValidationParameters = new TokenValidationParameters()
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidIssuer = builder.Configuration["JWTOptions:Issuer"],
                    ValidAudience = builder.Configuration["JWTOptions:Audience"],
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["JWTOptions:SecretKey"]!))

                };
                
            });

            builder.Services.AddScoped<IOrderService, OrderService>();

            builder.Services.AddScoped<IPaymentService, PaymentService>();
         

            app = builder.Build();






            await app.MaigrationDatabaseAsync();

            await app.MaigrationIdentityDatabaseAsync();

            await app.SeedDataAsync();

            await app.SeedIdentityDataAsync();

            #region MiddelWare (Pipline)
            // Configure the HTTP request pipeline.

            //app.Use(async (context, next) =>

            //{
            //    try
            //    {
            //        await next();
            //    }
            //    catch (Exception ex)
            //    {

            //        Console.WriteLine(ex.Message);

            //        context.Response.StatusCode = StatusCodes.Status500InternalServerError;

            //        await context.Response.WriteAsJsonAsync(new
            //        {
            //            StatusCode = StatusCodes.Status500InternalServerError,
            //            Error = $"An unexpected error Occured {ex.Message}"
            //        });
            //    }
            //}
            //);

           // app.UseMiddleware<ExecptionhandlerMiddleware>();

            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseCors("DevelopmentPolicy");

            app.UseAuthentication();

            app.UseAuthorization();


            app.MapControllers();

            app.UseStaticFiles();

            
            #endregion

          await  app.RunAsync();
        }
    }
}
