using Microsoft.AspNetCore.Authentication.Cookies;

namespace SecureNotes
{
    internal class Program
    {
        static void Main(string[] args)
        {
            WebApplicationBuilder builder = WebApplication.CreateBuilder(args);
            builder.Services.AddRazorPages();
            builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
                .AddCookie(CookieSettings);
            builder.Services.AddAuthorization();
            builder.Services.AddAntiforgery(AntiforgerySettings);

            Database.Initialize();
            WebApplication app = builder.Build();
            if (app.Configuration.GetValue<bool>("Hosting:HttpsTerminatedAtProxy"))
            {
                // Enable only when all requests arrive through an HTTPS-only ingress.
                app.Use((context, next) =>
                {
                    context.Request.Scheme = "https";
                    return next(context);
                });
            }
            else
            {
                app.UseHttpsRedirection();
            }
            app.UseAuthentication();
            app.UseAuthorization();
            app.MapRazorPages();
            app.Run();
        }
        //------------------------------------------------------------------------
        static void CookieSettings(CookieAuthenticationOptions options)
        {
            //Cookie security
            options.LoginPath = "/Login";
            options.Cookie.HttpOnly = true;
            options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
            options.Cookie.SameSite = SameSiteMode.Lax;
            options.ExpireTimeSpan = TimeSpan.FromMinutes(20);
            options.SlidingExpiration = false;
        }
        //------------------------------------------------------------------------
        static void AntiforgerySettings(Microsoft.AspNetCore.Antiforgery.AntiforgeryOptions options)
        {
            options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
        }
    }
}
