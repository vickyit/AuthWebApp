
using AuthWebApp.Api.Middleware;
using AuthWebApp.Api.Services;
using AuthWebApp.Data;
using AuthWebApp.Data.UserLogins;
using AuthWebApp.Service.UserLogins;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;

namespace AuthWebApp.Api
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();

            var connection = builder.Configuration.GetConnectionString("DefaultConnection");
            builder.Services.AddDbContext<DataContext>(option =>
           option.UseSqlServer(connection));

            builder.Services.AddScoped<IUserLoginRepository, UserLoginRepository>();


            builder.Services.AddSingleton<IEmailService, EmailService>();

            builder.Services.AddScoped<IUserLoginService, UserLoginService>();


            builder.Services.AddSwaggerGen(option =>
            {
                option.SwaggerDoc("v1", new OpenApiInfo { Title = "My API", Version = "v1" });

                option.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    Name = "Authorization",
                    Type = SecuritySchemeType.Http,
                    Scheme = "bearer",
                    BearerFormat = "JWT",
                    In = ParameterLocation.Header,
                    Description = "Enter JWT token. Example: Bearer {your token}"
                });

                option.AddSecurityRequirement(new OpenApiSecurityRequirement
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

            builder.Services.AddAuthentication("Bearer")
                .AddJwtBearer("Bearer", option =>
                {
                    var jwt = builder.Configuration.GetSection("Jwt");
                    option.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateAudience = true,
                        ValidateIssuer = true,
                        ValidateIssuerSigningKey =true,
                        ValidateLifetime = true,

                        ValidAudience = jwt["Audience"],
                        ValidIssuer = jwt["Issuer"],
                        IssuerSigningKey=new  SymmetricSecurityKey(
                             Encoding.UTF8.GetBytes(jwt["key"])
                            ),
                    };
                });

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
            }
            
            app.UseSwagger();
            app.UseSwaggerUI();

            Console.WriteLine("Printed......");

            app.UseMiddleware<MyMiddleware>();

            app.Use( async( context, request) =>
            {
                Console.WriteLine("request 2 ......");


                await request(context);

                Console.WriteLine("response 2 ......");
                

            });

           // app.Run();

            app.Use(async (context, request) =>
            {
                Console.WriteLine("request 3 ......");
                await request(context);

                Console.WriteLine("response 3 ......");


            });


            app.UseHttpsRedirection();

            app.UseAuthentication();
            app.UseAuthorization();
            
             
          

            app.Run();
        }
    }
}
