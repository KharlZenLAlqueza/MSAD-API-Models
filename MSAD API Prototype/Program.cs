

using Microsoft.EntityFrameworkCore;
using MSAD_API_Prototype;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);


// Add services to the container.
builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();


builder.Services.AddDbContext<AppDBContext>(options =>
options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();

app.UseAuthorization();

// NOTE: Restricted to local React dev servers for the prototype.
// Before deployment, replace these with the live frontend domain (e.g., https://citswapspot.com)
// and add .AllowCredentials() once JWT cookies or SignalR hubs are wired up.
app.UseCors(policy => policy
    .WithOrigins("http://localhost:5173", "http://localhost:3000")
    .AllowAnyMethod()
    .AllowAnyHeader());



app.MapControllers();                                                               

app.MapControllers();

app.Run();
