namespace messages;
using Dapper;
using Microsoft.Data.SqlClient;

public class Program {
    public static void Main(string[] args) {
        var builder = WebApplication.CreateBuilder(args);
        var app = builder.Build();
        
        app.UseDefaultFiles();
        app.UseStaticFiles();
        
        var path = builder.Configuration.GetConnectionString("Messages");
        if (path == null)
            throw new InvalidOperationException("Connection string 'Messages' is missing. Set it with: dotnet user-secrets set \"ConnectionStrings:Messages\" \"<your connection string>\"");

        app.MapGet("/messages", async () =>
        {
            using var connection = new SqlConnection(path);

            var messages = await connection.QueryAsync<Message>(
                "SELECT * FROM Messages");
       
            var result = new List<MessageDTO>();
            foreach (Message message in messages)
                result.Add(new MessageDTO(message));
            return Results.Ok(result);
        });
        
        app.Run();
    }

}