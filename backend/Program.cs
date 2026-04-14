using System.Text;
using backend.Models;
using backend.Repositories;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;

namespace backend
{
    public class Program
    {
        public static void Main(string[] args)
        {
            DotEnvLoader.Load();
            var builder = WebApplication.CreateBuilder(args);
            var corsPolicyName = "ConfiguredCors";
            var jwtSecret = builder.Configuration["Jwt:Secret"];

            if (string.IsNullOrWhiteSpace(jwtSecret))
            {
                throw new InvalidOperationException(
                    "Missing configuration value 'Jwt:Secret'. Set it in backend/.env or environment variables.");
            }

            var allowedOrigins = GetAllowedOrigins(builder.Configuration["Cors:AllowedOrigins"]);

            builder.Services.AddCors(options =>
            {
                options.AddPolicy(corsPolicyName, policy =>
                {
                    policy.AllowAnyHeader()
                        .AllowAnyMethod();

                    if (allowedOrigins.Length == 0 || allowedOrigins.Contains("*"))
                    {
                        policy.AllowAnyOrigin();
                        return;
                    }

                    policy.WithOrigins(allowedOrigins);
                });
            });

            builder.Services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(options =>
            {
                options.RequireHttpsMetadata = false;
                options.SaveToken = true;
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSecret)),
                    ValidateIssuer = false,
                    ValidateAudience = false
                };
            });

            builder.Services.AddAuthorization();

            builder.Services.AddScoped<IRepository<User>, UserRepository>();
            builder.Services.AddScoped<IRepository<Product>, ProductRepository>();

            builder.Services.AddScoped<IListRepository<Order>, OrderRepository>();
            builder.Services.AddScoped<IListRepository<ProductSize>, ProductSizeRepository>();
            builder.Services.AddScoped<IListRepository<OrderItem>, OrderItemRepository>();
            builder.Services.AddScoped<IJwtService, JwtService>();

            builder.Services.AddControllers();
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseCors(corsPolicyName);

            app.UseAuthentication();
            app.UseAuthorization();

            app.MapControllers();

            app.Run();
        }

        private static string[] GetAllowedOrigins(string? rawOrigins)
        {
            return (rawOrigins ?? "*")
                .Split(new[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        }
    }
}
