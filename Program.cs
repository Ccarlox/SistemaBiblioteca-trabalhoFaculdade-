using Microsoft.EntityFrameworkCore;
using SistemaBiblioteca.Data;
using SistemaBiblioteca.Models;

var builder = WebApplication.CreateBuilder(args);

var connectionString = "Data Source=biblioteca.db";
builder.Services.AddDbContext<BibliotecaDbContext>(options =>
    options.UseSqlite(connectionString));

var app = builder.Build();

app.MapPost("/livros", async (BibliotecaDbContext db, Livro novoLivro) =>
{
    db.Livros.Add(novoLivro);      
    await db.SaveChangesAsync();    
    return Results.Created($"/livros/{novoLivro.Id}", novoLivro);
});

app.MapGet("/livros", async (BibliotecaDbContext db) =>
{
    var lista = await db.Livros.ToListAsync(); 
    return Results.Ok(lista);                  
});

app.MapGet("/", () => "API da Biblioteca rodando com as rotas de livros!");

app.Run();