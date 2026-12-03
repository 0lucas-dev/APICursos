using APICursos.Data;
using Microsoft.EntityFrameworkCore;
using APICursos.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<ICursoRepository, CursoRepositoryEf>();
builder.Services.AddScoped<ICursoService, CursoService>();

builder.Services.AddScoped<IAulaRepository, AulaRepositoryEf>();
builder.Services.AddScoped<IAulaService, AulaService>();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.MapControllers();

app.Run();
