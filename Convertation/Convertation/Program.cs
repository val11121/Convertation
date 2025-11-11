using Convertation.Data;
using Convertation.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddSingleton<FileDbContext>();
builder.Services.AddScoped<IConversionService, ConversionService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

var env = app.Services.GetRequiredService<IWebHostEnvironment>();
var dataDir = Path.Combine(env.ContentRootPath, "wwwroot", "data");
Directory.CreateDirectory(dataDir);

app.Run();
