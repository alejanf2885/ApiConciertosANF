using ApiConciertosANF.Data;
using ApiConciertosANF.Repositories;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddScoped<CategoriaRepository>();
builder.Services.AddScoped<EventoRepository>();

builder.Services.AddControllers();
builder.Services.AddOpenApi();

builder.Services.AddDbContext<ConciertosContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("Conciertos"))
);

builder.Services.AddCors(o =>
    o.AddPolicy("todos", p => p.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod())
);

var app = builder.Build();

app.MapOpenApi();
app.MapScalarApiReference();
app.MapGet(
    "/",
    context =>
    {
        context.Response.Redirect("/scalar");
        return Task.CompletedTask;
    }
);
app.UseHttpsRedirection();
app.UseCors("todos");
app.UseAuthorization();
app.MapControllers();
app.Run();
