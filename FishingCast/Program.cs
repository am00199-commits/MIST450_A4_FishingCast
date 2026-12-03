using FishingCast.Data;
using FishingCast.Services;
using Microsoft.EntityFrameworkCore;

namespace FishingCast
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();

            var connectionString = builder.Configuration.GetConnectionString
                ("DefaultConnection"); //Talk to the config(appsettings.json) file and get the connection string from there. The name of the connection string is DefaultConnection.
                                       //This is the same name that we used in the appsettings.json file.

            builder.Services.AddDbContext<FishingDbContext> (options => options.UseSqlServer(connectionString));
            //tells the compiler to use the DbContext file, along with the SqlServer, and use the connection string that we got from the appsettings.json file.

            builder.Services.AddHttpClient<NoaaWeatherService>(client =>
            {
                client.DefaultRequestHeaders.UserAgent.ParseAdd("FishingCast/1.0 (student project)");
                client.DefaultRequestHeaders.Accept.ParseAdd("application/geo+json");
                client.Timeout = TimeSpan.FromSeconds(12);
            });
            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseRouting();

            app.UseAuthorization();

            app.MapStaticAssets();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();

            app.Run();
        }
    }
}
