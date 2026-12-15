using System.Security.Claims;
using Microsoft.AspNetCore.Authentication.Cookies;

namespace messages;

public static class CheckAuth {
    public static void AddLogin(WebApplicationBuilder builder) {
        builder.Services
            .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
            .AddCookie()
            .AddGoogle(options =>
            {
                options.ClientId = builder.Configuration["Authentication:Google:ClientId"]!;
                options.ClientSecret = builder.Configuration["Authentication:Google:ClientSecret"]!;

                options.Events.OnTicketReceived = async context =>
                {
                    var googleId = context.Principal!.FindFirstValue(ClaimTypes.NameIdentifier);
                    var email = context.Principal.FindFirstValue(ClaimTypes.Email);
                    var name = context.Principal.FindFirstValue(ClaimTypes.Name);

                    await Database.AddUserIfNew(googleId, email, name);
                };
            });
    }
}
