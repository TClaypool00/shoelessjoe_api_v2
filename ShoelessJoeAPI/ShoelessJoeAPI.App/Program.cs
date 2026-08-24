using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.OpenApi.Models;
using ShoelessJoeAPI.App.App_Code.Middlewares;
using ShoelessJoeAPI.Core.IServices;
using ShoelessJoeAPI.DataAccess;
using ShoelessJoeAPI.DataAccess.DataModels;
using ShoelessJoeAPI.DataAccess.Extensions;
using ShoelessJoeAPI.DataAccess.Services;

namespace ShoelessJoeAPI.App
{
    public static class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddControllers();

            builder.Services.AddOpenApi();

            builder.Services.Configure<ApiBehaviorOptions>(options =>
            {
                options.SuppressModelStateInvalidFilter = true;
            });

            builder.Services.AddCors(options =>
            {
                options.AddPolicy("AllowSpecificOrigin", policy =>
                {
                    policy.WithOrigins(SecretConfig.DevFrontEndBaseUrl)
                    .AllowAnyHeader()
                    .AllowAnyMethod();
                });
            });

            //Swagger Gen
            builder.Services.AddSwaggerGen(options =>
            {
                options.SwaggerDoc(builder.Configuration["App:Version"], new OpenApiInfo { Title = builder.Configuration["App:AppName"], Version = builder.Configuration["App:Version"] });


                options.AddSecurityDefinition(builder.Configuration.GetSwaggerValue("ReferenceId"), new OpenApiSecurityScheme
                {
                    In = ParameterLocation.Header,
                    Description = builder.Configuration.GetSwaggerValue("Description"),
                    Name = builder.Configuration.GetSwaggerValue("Name"),
                    BearerFormat = builder.Configuration.GetSwaggerValue("Format"),
                    Scheme = builder.Configuration.GetSwaggerValue("Scheme"),
                    Type = SecuritySchemeType.Http,
                });

                options.AddSecurityRequirement(new OpenApiSecurityRequirement
                {
                    {
                        new OpenApiSecurityScheme
                        {
                            Reference = new OpenApiReference
                            {
                                Type = ReferenceType.SecurityScheme,
                                Id = builder.Configuration.GetSwaggerValue("ReferenceId")
                            }
                        },
                        Array.Empty<string>()
                    }
                });
            });

            //JWT Authentication
            builder.Services.AddAuthentication(options => {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
            })
                    // Adding Jwt Bearer
                    .AddJwtBearer(options => {
                        options.SaveToken = true;
                        options.RequireHttpsMetadata = false;
                        options.TokenValidationParameters = JWTExtension.GetValidationParameters(builder.Configuration);
                    });

            //Database
            builder.Services.AddDbContext<ShoelessJoeDbContext>(o => o.UseMySql(SecretConfig.ConnectionString, new MySqlServerVersion(SecretConfig.Version)));

            //Services
            builder.Services.AddScoped<IActivityService, ActivityService>();
            builder.Services.AddScoped<IFileService, FileService>();
            builder.Services.AddScoped<IFootOptionService, FootOptionService>();
            builder.Services.AddScoped<IManufacturerService, ManufacturerService>();
            builder.Services.AddScoped<IModelService, ModelService>();
            builder.Services.AddScoped<IPurchaseMesssageService, PurchaseMessageService>();
            builder.Services.AddScoped<IPurchaseShoeService, PurchaseShoeService>();
            builder.Services.AddScoped<IPurchaseService, PurchaseService>();
            builder.Services.AddScoped<IRoleService, RoleService>();
            builder.Services.AddScoped<IShoeCollectionService, ShoeCollectionService>();
            builder.Services.AddScoped<IShoeService, ShoeService>();
            builder.Services.AddScoped<IUserService, UserService>();
            builder.Services.AddScoped<IUserRoleService, UserRoleService>();
            builder.Services.TryAddSingleton<IHttpContextAccessor, HttpContextAccessor>();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();   

                app.UseSwagger();

                app.UseSwaggerUI(c =>
                {
                    c.RoutePrefix = string.Empty;
                    c.SwaggerEndpoint(builder.Configuration.GetSwaggerValue("Endpoint"), builder.Configuration.GetSwaggerValue("Title"));
                });
            }

            app.UseHttpsRedirection();

            app.UseCors("AllowSpecificOrigin");

            app.UseAuthentication();
            app.UseAuthorization();

            app.UseMiddleware<ExceptionMiddleware>();

            app.MapControllers();

            app.Run();
        }
    }
}
