using TheVerificationTrap.Bot;
using TheVerificationTrap.Data;
using TheVerificationTrap.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddSingleton<LabDataStore>();
builder.Services.AddSingleton<SessionStore>();
builder.Services.AddSingleton<AdminBotQueue>();
builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<LabService>();
builder.Services.AddHostedService<AdminBotService>();

var app = builder.Build();

app.UseDefaultFiles();
app.UseStaticFiles();
app.UseMiddleware<SessionMiddleware>();
app.MapControllers();

app.Run();
