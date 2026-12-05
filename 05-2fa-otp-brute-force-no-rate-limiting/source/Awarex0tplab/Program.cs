using AwarexOtpLab.LabStorage;
using AwarexOtpLab.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddSingleton<LabData>();
builder.Services.AddSingleton<OtpService>();
builder.Services.AddSingleton<DemoEmailService>();

var app = builder.Build();

app.UseDefaultFiles();
app.UseStaticFiles();

app.MapControllers();

app.Run();
