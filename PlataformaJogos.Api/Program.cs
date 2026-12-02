using Microsoft.EntityFrameworkCore;
using PlataformaJogos.WinForms.Data;
using PlataformaJogos.WinForms.Repositories;
using PlataformaJogos.WinForms.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddOpenApi();

// Reutiliza o mesmo SQLite e camadas do projeto WinForms
builder.Services.AddDbContext<AppDbContext>(opcoes =>
    opcoes.UseSqlite(DatabasePaths.ConnectionString));

builder.Services.AddScoped<IJogoRepository, JogoRepositoryEf>();
builder.Services.AddScoped<IBibliotecaRepository, BibliotecaRepositoryEf>();
builder.Services.AddScoped<ICategoriaRepository, CategoriaRepositoryEf>();
builder.Services.AddScoped<IUsuarioRepository, UsuarioRepositoryEf>();
builder.Services.AddScoped<IPlataformaService, PlataformaService>();

var app = builder.Build();

// Garante que o banco e os dados iniciais existam ao subir a API
using (var escopo = app.Services.CreateScope())
{
    var contexto = escopo.ServiceProvider.GetRequiredService<AppDbContext>();
    contexto.Database.Migrate();
    await DadosIniciais.InicializarAsync(contexto);
}

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
