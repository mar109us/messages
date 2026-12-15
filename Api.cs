using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Google;

namespace messages;

public static class Api {
    public static void MapAll(WebApplication app) {
        MapIsLoggedIn(app);
        MapUsers(app);
        MapLogin(app);
    }
    
    private static void MapUsers(WebApplication app) {
        app.MapGet("/users", async (ClaimsPrincipal userClaim) =>
        {
            if (!await IsLoggedIn(userClaim)) return Results.Unauthorized();

            var users = await Database.GetUsers();

            var result = new List<UserOut>();
            foreach (User user in users)
                result.Add(new UserOut(user));
            return Results.Ok(result);
        });
    }

    private static void MapLogin(WebApplication app) {
        app.MapGet("/login", () => Results.Challenge(
            new AuthenticationProperties { RedirectUri = "/" },
            new[] { GoogleDefaults.AuthenticationScheme }));
    }
    
    private static void MapIsLoggedIn(WebApplication app) {  
        app.MapGet("/isLoggedIn", async (ClaimsPrincipal     
            user) =>                                                 
        {                                                    
            var isLoggedIn = await IsLoggedIn(user);         
            return Results.Ok(isLoggedIn);                   
        });                                                  
    }   

    private static async Task<bool> IsLoggedIn(ClaimsPrincipal user) {
        if (user.Identity?.IsAuthenticated != true) return false;

        var googleId = user.FindFirstValue(ClaimTypes.NameIdentifier);
        return await Database.UserExists(googleId);
    }
}
