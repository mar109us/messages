namespace messages;

public class Program {
    public static void Main(string[] args) {
        var builder = WebApplication.CreateBuilder(args);

        var connectionString = builder.Configuration.GetConnectionString("Messages");
        if (connectionString == null)
            throw new InvalidOperationException("Connection string 'Messages' is missing. Set it with: dotnet user-secrets set \"ConnectionStrings:Messages\" \"<your connection string>\"");
        Database.ConnectionString = connectionString;

        CheckAuth.AddLogin(builder);

        var app = builder.Build();

        app.UseDefaultFiles();
        app.UseStaticFiles();
        app.UseAuthentication();

        Api.MapAll(app);

        app.Run();
    }
}
