using Microsoft.EntityFrameworkCore;
using Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

app.MapPost("/monitores", async (Monitoria monitor, AppDbContext db) =>
{
    db.Monitores.Add(monitor);
    await db.SaveChangesAsync();
    return Results.Created($"/monitores/{monitor.IdMonitor}", monitor);
});

app.MapPost("/horarios", async (Horario horario, AppDbContext db) =>
{
    if (!await db.Monitores.AnyAsync(m => m.IdMonitor == horario.IdMonitor))
        return Results.NotFound("Monitor não encontrado");

    db.Horarios.Add(horario);
    await db.SaveChangesAsync();
    return Results.Created($"/horarios/{horario.IdHorario}", horario);
});

app.MapGet("/monitores", async (AppDbContext db) =>
    await db.Monitores.ToListAsync());

app.MapGet("/monitores/{apelido}", async (string apelido, AppDbContext db) =>
{
    var monitor = await db.Monitores
        .Include(m => m.Horarios)
        .FirstOrDefaultAsync(m => m.Apelido == apelido);

    return monitor is not null ? Results.Ok(monitor) : Results.NotFound();
});

app.MapPut("/monitores/{id}", async (int id, Monitoria updated, AppDbContext db) =>
{
    var monitor = await db.Monitores.FindAsync(id);
    if (monitor is null) return Results.NotFound();

    monitor.Nome = updated.Nome;
    monitor.RA = updated.RA;
    monitor.Apelido = updated.Apelido;

    await db.SaveChangesAsync();
    return Results.Ok(monitor);
});

app.MapPut("/horarios/{id}", async (int id, Horario updated, AppDbContext db) =>
{
    var horario = await db.Horarios.FindAsync(id);
    if (horario is null) return Results.NotFound();

    horario.DiaSemana = updated.DiaSemana;
    horario.HorarioAtendimento = updated.HorarioAtendimento;
    await db.SaveChangesAsync();

    return Results.Ok(horario);
});

app.MapDelete("/monitores/{id}", async (int id, AppDbContext db) =>
{
    var monitor = await db.Monitores
        .Include(m => m.Horarios)
        .FirstOrDefaultAsync(m => m.IdMonitor == id);

    if (monitor is null)
        return Results.NotFound();

    if (monitor.Horarios.Any())
        return Results.BadRequest("Não é possível excluir: monitor possui horários associados.");

    db.Monitores.Remove(monitor);
    await db.SaveChangesAsync();
    return Results.Ok();
});

app.MapDelete("/horarios/{id}", async (int id, AppDbContext db) =>
{
    var horario = await db.Horarios.FindAsync(id);
    if (horario is null) return Results.NotFound();

    db.Horarios.Remove(horario);
    await db.SaveChangesAsync();
    return Results.Ok();
});

app.Run();