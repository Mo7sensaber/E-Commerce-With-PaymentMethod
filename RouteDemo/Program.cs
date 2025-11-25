using Domain.Model.IdentityModule;
using Domain.RepoInterface;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Persistence;
using Persistence.Context;
using Persistence.Identity;
using Persistence.Repository;
using RouteDemo.MiddleWare;
using RouteDemo.ValidationFactories;
using Service;
using Service.MappingProfile;
using Service.Specification;
using ServiceAbastraction;
using Shared.ErrorsMiddleWare;
using StackExchange.Redis;
using Swashbuckle.AspNetCore.SwaggerUI;
using System.Text.Json;
using System.Threading.Tasks;

namespace RouteDemo
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            #region Add services to the container.

            // تم دمج تسجيل AddControllers هنا وتفعيل camelCase
            builder.Services.AddControllers()
                .AddJsonOptions(options =>
                {
                    // **التصحيح الحاسم:** تفعيل camelCase لأسماء الخصائص (مثلاً Id تصبح id)
                    options.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;

                    // الحفاظ على المحول الخاص بالـ Enum
                    options.JsonSerializerOptions.Converters.Add(new System.Text.Json.Serialization.JsonStringEnumConverter());
                });

            builder.Services.AddCors(option =>
            {
                option.AddPolicy("AllowAll", builder =>
                {
                    builder.AllowAnyHeader();
                    builder.AllowAnyMethod();
                    builder.AllowAnyOrigin();
                });
            });
            builder.Services.AddHttpClient();

            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen(option =>
            {
                option.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme()
                {
                    In = ParameterLocation.Header,
                    Name = "Authorization",
                    Type = SecuritySchemeType.ApiKey,
                    Scheme = "Bearer",
                    Description = "Please enter Bearer Followed by Space and your token"
                });
                option.AddSecurityRequirement(new OpenApiSecurityRequirement()
                {
                    {
                        new OpenApiSecurityScheme()
                        {
                            Reference=new OpenApiReference()
                            {
                                Type=ReferenceType.SecurityScheme,
                                Id="Bearer"
                            }
                        },
                        new string[] {}
                    }

                });
            });
            builder.Services.AddDbContext<StoreDBContext>(option =>
            {
                option.UseSqlServer(builder.Configuration.GetConnectionString("CS"));
            });
            builder.Services.AddDbContext<IdentityContext>(option =>
            {
                option.UseSqlServer(builder.Configuration.GetConnectionString("IdenConnection"));
            });
            builder.Services.AddIdentity<ApplicationUser, IdentityRole>()
    .AddEntityFrameworkStores<IdentityContext>()
    .AddDefaultTokenProviders();

            // تم حذف السطر القديم builder.Services.AddControllers()... هنا


            builder.Services.AddScoped<IDataSeed, DataSeeding>();
            builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
            builder.Services.AddScoped<IServiceManager, ServiceManagerWithFactoryDelegate>();
            builder.Services.AddScoped<IBascketRepository, BascketRepository>();
            builder.Services.AddScoped<IProductService, ProductService>();
            builder.Services.AddScoped<ICashService, CashService>();
            builder.Services.AddScoped<IPaymentService, PaymentService>();
            builder.Services.AddScoped<IBascketService, BascketService>();
            builder.Services.AddScoped<IAuthentecationService, AuthentacationService>();
            builder.Services.AddScoped<ICashRepository, CashRepository>();
            builder.Services.AddScoped<IOrederService, OrderService>();

            builder.Services.AddScoped<Func<IProductService>>(provider =>
                () => provider.GetRequiredService<IProductService>());

            builder.Services.AddScoped<Func<IBascketService>>(provider =>
                () => provider.GetRequiredService<IBascketService>());

            builder.Services.AddScoped<Func<IAuthentecationService>>(provider =>
                () => provider.GetRequiredService<IAuthentecationService>());

            builder.Services.AddScoped<Func<IOrederService>>(provider =>
                () => provider.GetRequiredService<IOrederService>());

            builder.Services.AddScoped<Func<IPaymentService>>(provider =>
                () => provider.GetRequiredService<IPaymentService>());


            // التسجيل الصريح للـ Resolver لحل مشكلة حقن التبعية (DI)
            builder.Services.AddScoped<OrderPictureUrlResolver>();

            builder.Services.AddSingleton<IConnectionMultiplexer>((_) =>
            {
                return ConnectionMultiplexer.Connect(builder.Configuration.GetConnectionString("Redis"));
            });
            builder.Services.AddAutoMapper(X => X.AddProfile(new BascketProfile()));
            builder.Services.AddAutoMapper(X => X.AddProfile(new ProductProfile()));
            builder.Services.AddAutoMapper(X => X.AddProfile(new IdentityProfile()));
            builder.Services.AddAutoMapper(X => X.AddProfile(new OrderProfile()));
            builder.Services.Configure<ApiBehaviorOptions>(option =>
            {
                option.InvalidModelStateResponseFactory = Factories.CreateValidationErrorResponse;
            });
            builder.Services.AddAuthentication(option =>
            {
                option.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                option.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;

            }).AddJwtBearer(op =>
            {
                op.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidIssuer = builder.Configuration["JWToptions:Issuer"],
                    ValidAudience = builder.Configuration["JWToptions:audience"],
                    IssuerSigningKey = new SymmetricSecurityKey(System.Text.Encoding.UTF8.GetBytes(builder.Configuration["JWToptions:SecretKey"])),
                };
            });

            #endregion

            var app = builder.Build();
            using var scope = app.Services.CreateScope();
            var obj = scope.ServiceProvider.GetRequiredService<IDataSeed>();
            await obj.DataSeedAsync();
            await obj.IdentityDataSeedAsync();

            #region // Configure the HTTP request pipeline.
            app.UseMiddleware<ExceptionHandlerMiddleWare>();
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI(options =>
                {
                    options.ConfigObject = new ConfigObject()
                    {
                        DisplayRequestDuration = true
                    };
                    options.DocExpansion(DocExpansion.None);
                    options.JsonSerializerOptions = new JsonSerializerOptions()
                    {
                        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
                    };
                    options.DocumentTitle = "ZED E-Commerce";
                    options.EnableFilter();
                    options.EnablePersistAuthorization();
                });
            }
            app.UseHttpsRedirection();
            app.UseStaticFiles();
            app.UseCors("AllowAll");
            app.UseRouting();
            app.UseAuthentication();
            app.UseAuthorization();


            app.MapControllers();

            app.Run();
            #endregion
        }
    }
}