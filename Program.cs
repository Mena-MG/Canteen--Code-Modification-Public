using canteenSYS.Data;
using canteenSYS.Repos.Implementation;
using canteenSYS.Repos.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace canteenSYS
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddControllers();

            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();


            builder.Services.AddSingleton(typeof(IGenericRepository<>),
               typeof(GenericRepository<>));


            builder.Services.AddDbContext<AppDbContext>(
                op => op.UseSqlServer(builder.Configuration.GetConnectionString("con")),
                ServiceLifetime.Singleton
            );
            builder.Services.AddScoped<ICustomerRepo, CustomerRepo>();


            builder.Services.AddSingleton<IWalletRepo, WalletRepo>();

            builder.Services.AddScoped<IMenuItemRepo, MenuItemRepo>();

            
            builder.Services.AddDbContext<AppDbContext>(
                op => op.UseSqlServer(
                    builder.Configuration.GetConnectionString("con")),
                ServiceLifetime.Singleton
            );

            var app = builder.Build();

            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();

            app.MapControllers();

            app.Run();
        }
    }
}