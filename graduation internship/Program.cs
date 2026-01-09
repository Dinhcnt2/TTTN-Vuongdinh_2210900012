using graduation_internship.Models;
using Microsoft.EntityFrameworkCore;

namespace graduation_internship
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services
            builder.Services.AddControllersWithViews();

            var connectionString = builder.Configuration.GetConnectionString("BookStoreOnlineConnection");
            builder.Services.AddDbContext<BookStoreOnlineContext>(options =>
                options.UseSqlServer(connectionString));

            var app = builder.Build();

            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

            app.UseAuthorization();

            // 🔥 AREA ROUTE - PHẢI ĐỂ TRƯỚC
            app.MapControllerRoute(
                name: "areas",
                pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}"
            );

            // ROUTE MẶC ĐỊNH
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}"
            );

            app.Run();
        }
    }
}
