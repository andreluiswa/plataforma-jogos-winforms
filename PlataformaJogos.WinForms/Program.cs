using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using PlataformaJogos.WinForms.Data;
using PlataformaJogos.WinForms.Forms;
using PlataformaJogos.WinForms.Repositories;
using PlataformaJogos.WinForms.Services;

namespace PlataformaJogos.WinForms;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        var services = new ServiceCollection();
        services.AddDbContext<AppDbContext>(opcoes =>
            opcoes.UseSqlite(DatabasePaths.ConnectionString)); // Scoped por padrão

        // Padrão Repository: interfaces e implementações de acesso a dados.
        services.AddScoped<IJogoRepository, JogoRepositoryEf>();
        services.AddScoped<ICategoriaRepository, CategoriaRepositoryEf>();
        services.AddScoped<IUsuarioRepository, UsuarioRepositoryEf>();
        services.AddScoped<IBibliotecaRepository, BibliotecaRepositoryEf>();

        // O Service concentra as regras de negócio e trabalha apenas com interfaces.
        services.AddScoped<IPlataformaService, PlataformaService>();

        // Exemplo teórico: AddTransient = nova instância a cada resolução;
        // AddSingleton = instância única por aplicação. Não são necessários aqui.
        using var provedor = services.BuildServiceProvider(new ServiceProviderOptions
        {
            ValidateScopes = true,
            ValidateOnBuild = true
        });

        try
        {
            Directory.CreateDirectory(DatabasePaths.DirectoryPath);
            using var escopo = provedor.CreateScope();
            var contexto = escopo.ServiceProvider.GetRequiredService<AppDbContext>();
            // Aplica as migrations antes de abrir a interface. Não usa EnsureCreated.
            contexto.Database.Migrate();
            // Startup síncrono mantém a thread STA até Application.Run.
            DadosIniciais.InicializarAsync(contexto).GetAwaiter().GetResult();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Não foi possível preparar o banco SQLite.\n\n{ex}",
                "Erro na inicialização",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
            return;
        }

        Application.Run(new MainForm(provedor.GetRequiredService<IServiceScopeFactory>()));
    }
}
