using Reveal.Sdk;

var builder = WebApplication.CreateBuilder(args);

// Enable the Reveal server.
builder.Services.AddControllers().AddReveal(reveal => reveal.AddSettings(settings =>
{
    settings.LocalFileStoragePath = Path.Combine(builder.Environment.ContentRootPath, "Data");

    var license = builder.Configuration["REVEAL_LICENSE_KEY"];
    if (!string.IsNullOrEmpty(license))
    {
        settings.License = license;
    }
}));

var app = builder.Build();

app.MapControllers();

if (app.Environment.IsDevelopment())
{
    app.UseViteDevServer();
}
else
{
    // Serve the client that "dotnet publish" put in the wwwroot folder.
    app.UseDefaultFiles();
    app.UseStaticFiles();
}

app.Run();
