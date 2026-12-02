using API.Config;

var builder = WebApplication.CreateBuilder(args);

builder.Services.Configure<RouteOptions>(opt => opt.LowercaseUrls = true);

builder.Services.AddControllers();

builder.Services.AddSwaggerGen();

builder.Services.AddDIConfig();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapControllers();

app.Run();

