using Microsoft.AspNetCore.Authentication.Cookies;
using ProcurementAssistant.Services;

namespace ProcurementAssistant;

public class Program
{
    public static void Main(string[] args)
    {
        // creating the application builder
        // adding services to the builder
        WebApplicationBuilder builder = WebApplication.CreateBuilder(args)
            .AddServices();
        // building the application
        WebApplication app = builder.Build();
        // using the services in the application
        // running the application
        app.RegisteringServices()
            .Run();
    }
}

public static class Extensions
{
    
    public static WebApplicationBuilder AddServices(this WebApplicationBuilder builder)
    {
        builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
            .AddCookie(CookieAuthenticationDefaults.AuthenticationScheme,
                options => builder.Configuration.Bind("CookieSettings", options));

        builder.Services.AddDbConnectionFactory();
        builder.Services.AddUserService();
        builder.Services.AddItemService();
        builder.Services.AddSupplierService();
        builder.Services.AddProcurementRequestService();
        builder.Services.AddShoppingListService();
        builder.Services.AddSingleton(TimeProvider.System);
        builder.Services.AddControllersWithViews();
        return builder;
    }

    // Set up the builder

    public static WebApplication RegisteringServices(this WebApplication app)
    {
        // Configure the HTTP request pipeline.
        if (!app.Environment.IsDevelopment())
        {
            app.UseExceptionHandler("/Home/Error");
            // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
            app.UseHsts();
        }

        app.UseHttpsRedirection();
        app.UseRouting();

        app.UseAuthentication(); // 1. Identifies the user
        app.UseAuthorization(); // 2. Enforce roles/policies

        app.MapStaticAssets();
        app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
            .WithStaticAssets();

        return app;
    }
}

// creating the application builder
// adding services to the builder
// building the application
// using the services in the application
// running the application