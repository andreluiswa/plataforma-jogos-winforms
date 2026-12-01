using Microsoft.Data.Sqlite;

namespace PlataformaJogos.WinForms.Data;

public static class DatabasePaths
{
    public static string DirectoryPath => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "PlataformaJogos");

    public static string DatabaseFile => Path.Combine(DirectoryPath, "plataforma-jogos.db");

    public static string ConnectionString => new SqliteConnectionStringBuilder
    {
        DataSource = DatabaseFile
    }.ToString();
}
