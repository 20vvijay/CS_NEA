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
        builder.Services.AddControllersWithViews(options =>
            // Replaces "The value '' is invalid." when a number is left blank.
            options.ModelBindingMessageProvider.SetValueMustNotBeNullAccessor(_ => "Enter a value."));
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

        // Shows the error page for responses such as 404 that have no page of their own.
        // The API is left out because its callers expect JSON, not a web page.
        app.UseWhen(
            context => !context.Request.Path.StartsWithSegments("/api"),
            pages => pages.UseStatusCodePagesWithReExecute("/Home/Error/{0}"));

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