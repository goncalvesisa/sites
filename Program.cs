using Microsoft.EntityFrameworkCore;
using spotifyy.Context;

var builder = WebApplication.CreateBuilder(args);

// DB (SQL Server) - ajustar connection string em appsettings.json
builder.Services.AddDbContext<SpotifyContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Aumentar limite de multipart (se precisar)
builder.Services.Configure<Microsoft.AspNetCore.Http.Features.FormOptions>(options =>
{
    options.MultipartBodyLengthLimit = 200_000_000; // 200 MB (ajuste conforme necessidade)
});

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// CORS (permite front-end no localhost)
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowLocal", p => p
        .AllowAnyOrigin() // em produção restrinja para seu domínio
        .AllowAnyMethod()
        .AllowAnyHeader());
});

var app = builder.Build();

app.UseCors("AllowLocal");
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapControllers();
app.Run();
