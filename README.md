# Plataforma de Jogos — WinForms + Entity Framework Core 11

Projeto acadêmico em **C# / .NET 11**, criado no **Windows Forms** com persistência **SQLite** por **Entity Framework Core 11**. Inspirado no catálogo e na biblioteca de jogos da Steam, sem download ou execução real de títulos.

**Objetivo da P2:** implementar e explicar o padrão Repository, injeção de dependências, `async/await` e relacionamentos **1:N** e **N:M**.

> **Nota:** a aplicação é WinForms, não uma API ASP.NET Core. O Form substitui a camada de apresentação HTTP. As camadas Service, Repository e EF Core seguem a abordagem da [API de estudos v3](https://github.com/navarrowebapi/Aula01_API/tree/v3-camada-servico).

## Como executar no Visual Studio

Pré-requisitos: **Windows**, **Visual Studio 2026 (18+)** com a carga de trabalho **Desenvolvimento para desktop com .NET** e **SDK .NET 11**.

1. Clone o repositório com `git clone https://github.com/andreluiswa/plataforma-jogos-winforms.git` ou use **Code → Download ZIP**.
2. Abra o arquivo `PlataformaJogos.sln` no Visual Studio.
3. Aguarde a restauração das dependências NuGet.
4. Defina `PlataformaJogos.WinForms` como projeto de inicialização e pressione **F5**.

Alternativamente, execute `VALIDAR_COMPILACAO.bat` para compilar ou `INICIAR_PLATAFORMA.bat` para compilar e abrir o programa.

A aplicação usa `Database.Migrate()` no `Program.cs` para aplicar a migration inicial e criar as tabelas no primeiro uso. O `DadosIniciais` insere cinco jogos e dois usuários de teste caso o banco esteja vazio.

**Banco local:** `%LOCALAPPDATA%\PlataformaJogos\plataforma-jogos.db`. Não envie esse arquivo ao GitHub.

## Funcionalidades

- **Catálogo:** pesquisar títulos, filtrar por categoria e visualizar detalhes.
- **Biblioteca pessoal:** selecionar um usuário, adicionar e remover jogos, impedindo duplicações.
- **Jogar (simulado):** registra data e hora do último acesso sem abrir um jogo real.
- **Administração:** cadastrar categorias e usuários de teste, cadastrar/editar/desativar jogos.
- **Persistência:** EF Core 11 + SQLite com migrations.

## Organização do projeto

| Pasta | Responsabilidade |
|---|---|
| `Models/` | Entidades `Jogo`, `Categoria`, `Usuario` e `BibliotecaItem` |
| `DTOs/` | Modelos de entrada e saída utilizados pela interface |
| `Data/` | `AppDbContext`, configuração SQLite, migrations e dados iniciais |
| `Repositories/` | Interfaces e implementações EF Core de acesso aos dados |
| `Services/` | Regras de negócio e operações assíncronas |
| `Forms/` | Interface gráfica: catálogo, biblioteca e administração |

**Fluxo:** Form → Service → Repository → AppDbContext → SQLite.

### Relacionamentos

**1:N** — uma `Categoria` possui vários `Jogo`; a chave estrangeira `CategoriaId` fica em `Jogo`.

**N:M** — `Usuario` pode possuir vários `Jogo`, e o mesmo jogo pode constar de várias bibliotecas. `BibliotecaItem` é a tabela intermediária com chave composta `(UsuarioId, JogoId)`.

### Injeção de dependências

O `Program.cs` registra `AppDbContext`, repositórios e `IPlataformaService` usando `AddScoped`. No WinForms, a cada operação do Form é criado um escopo por `IServiceScopeFactory`; diferente do ASP.NET Core, a interface desktop não cria escopos HTTP automaticamente.

- **Scoped:** instância compartilhada no mesmo escopo.
- **Transient:** nova instância em cada resolução.
- **Singleton:** uma instância para todo o contêiner.

### Async/Await e Repository

`JogoRepositoryEf.cs` possui consultas `ToListAsync` e `FirstOrDefaultAsync`; os demais repositórios usam `AnyAsync`, `SaveChangesAsync` etc. O `PlataformaService` depende das interfaces dos repositórios, não do EF Core diretamente.

## Como estudar para a P2

Leia `docs/CADERNO_P2.md` e execute a sequência de testes em `docs/TESTES_MANUAIS.md`. Durante a apresentação, mostre `Program.cs`, `Repositories/Contratos.cs`, `PlataformaService.cs` e `AppDbContext.cs`.

## Limitações

Projeto para demonstração acadêmica: não possui autenticação real, pagamentos, loja, API HTTP ou execução de jogos. As capas são armazenadas como URLs textuais.

**Validação:** a estrutura foi revisada estaticamente; a compilação WinForms depende do ambiente Windows. Confirme o resultado pela ação **Compilar WinForms no Windows** e/ou pelo Visual Studio antes da apresentação.
