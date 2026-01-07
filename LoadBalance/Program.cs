var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

// Endpoint duy nhất của ứng dụng
app.MapGet("/", () =>
{
    // Lấy ID của server từ biến môi trường (sẽ cấu hình trong Docker sau)
    // Nếu không có thì mặc định là "Unknown"
    string serverId = Environment.GetEnvironmentVariable("SERVER_ID") ?? "Unknown";

    // Lấy thêm IP để nhìn cho nguy hiểm (tùy chọn)
    string hostName = System.Net.Dns.GetHostName();

    Console.WriteLine($"--> Request handled by: {serverId}"); // Log ra màn hình console

    return Results.Ok(new
    {
        Message = "Hello from ASP.NET Core!",
        ServerID = serverId,
        HostContainer = hostName
    });
});

app.Run();