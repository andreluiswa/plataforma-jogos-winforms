using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace PlataformaJogos.WinForms.Data;

/// <summary>Permite rodar Add-Migration pelo Console do Gerenciador de Pacotes.</summary>
public sealed class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    public AppDbContext CreateDbContext(string[] args)
    {
        Directory.CreateDirectory(DatabasePaths.DirectoryPath);
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(DatabasePaths.ConnectionString)
            .Options;
        return new AppDbContext(options);
    }
}
