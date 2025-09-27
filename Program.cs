var builder = WebApplication.CreateBuilder(args);

// Configure to listen on both localhost and all interfaces
builder.WebHost.ConfigureKestrel(options =>
{
    options.ListenAnyIP(5000); // Public access on port 5000
});

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // Removed HSTS for HTTP access
}

// Removed HTTPS redirection for public HTTP access
app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<BlazorShadTest.App>()
    .AddInteractiveServerRenderMode();

app.Run();