using backend.Models;
using backend.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers(options =>
{
    options.Filters.Add<AppExceptionFilter>();
});
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddSingleton<IApplicationService, ApplicationService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapControllers();

app.MapGet("/health", () => Results.Ok("Healthy"));

app.MapGet("/info", (IHostEnvironment env) => Results.Ok(new InfoResponse
{
    Name = "Платформа автоматизации HR-процессов",
    Environment = env.EnvironmentName,
    Note = "ЛР7"
}));

app.Run();
