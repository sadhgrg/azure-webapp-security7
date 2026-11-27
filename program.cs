
var builder = WebApplication.CreateBuilder(args);

var app = builder.Build();

app.UseHttpsRedirection();

app.MapGet("/", () => Results.Content("""
<!DOCTYPE html>
<html>
<head>
    <title>Azure Security Project</title>
</head>
<body>
    <h1>Welcome to our Azure Web Application!</h1>
    <p>Successfully deployed using GitHub Actions.</p>
    <p>Hosted on Azure App Service - Windows.</p>
    <p>Framework: ASP.NET Core .NET 11</p>
</body>
</html>
""", "text/html"));

app.Run();
