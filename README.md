# Plataforma de Jogos — WinForms + API ASP.NET Core + EF Core 11

Projeto acadêmico em **C# / .NET 11**, inspirado na Steam, com catálogo de jogos, filtros, biblioteca pessoal e **execução simulada**. Criado para a P2, demonstrando Repository, Service, injeção de dependências, `async/await`, ORM e relacionamentos 1:N e N:M.

## Dois projetos na mesma solução

| Projeto | Propósito |
|---|---|
| `PlataformaJogos.WinForms` | Interface gráfica Windows (catálogo, administração, biblioteca, execução simulada) |
| `PlataformaJogos.Api` | API ASP.NET Core, com Controllers REST para os mesmos recursos |

**Ambos usam os Services, Repositories, DTOs e o `AppDbContext` definidos no projeto WinForms**, e acessam o mesmo arquivo SQLite local. A API referencia o projeto WinForms; isso atende à demonstração acadêmica, mas numa evolução futura convém extrair domínio e persistência para uma biblioteca de classes independente da interface gráfica.

## Executar no Visual Studio 2026

Requisitos: Windows, Visual Studio 2026 com desenvolvimento .NET Desktop / ASP.NET Core e SDK .NET 11.

1. Abra `PlataformaJogos.sln` e restaure os pacotes NuGet.
2. Para usar o **WinForms**, defina `PlataformaJogos.WinForms` como projeto de inicialização e pressione **F5**.
3. Para usar a **API**, defina `PlataformaJogos.Api` como projeto de inicialização e pressione **F5**. O perfil HTTP local usa `http://localhost:5275`.
4. O `Program.cs` de cada projeto aplica migrations pendentes (`Database.Migrate()`) e carrega dados fictícios quando a tabela correspondente está vazia.

Também é possível testar no terminal:

```powershell
dotnet restore .\PlataformaJogos.sln
dotnet build .\PlataformaJogos.sln -c Debug
# API
dotnet run --project .\PlataformaJogos.Api\PlataformaJogos.Api.csproj --launch-profile http
# Em outro terminal, para o WinForms:
dotnet run --project .\PlataformaJogos.WinForms\PlataformaJogos.WinForms.csproj
```

Em desenvolvimento, o projeto API expõe o **documento OpenAPI** por `MapOpenApi()`, normalmente em `/openapi/v1.json`. **Swagger UI não foi incluído** no ZIP; testes também podem ser realizados pelo arquivo `PlataformaJogos.Api/PlataformaJogos.Api.http` ou por cliente REST.

## Endpoints principais

| Método | Rota | Função |
|---|---|---|
| `GET` | `/api/jogos?busca=&categoriaId=` | Consultar e filtrar o catálogo |
| `GET` | `/api/jogos/{id}` | Ver detalhes |
| `POST` | `/api/jogos` | Cadastrar jogo |
| `PUT` | `/api/jogos/{id}` | Editar jogo |
| `DELETE` | `/api/jogos/{id}` | Desativar título (exclusão lógica) |
| `GET/POST` | `/api/categorias` | Listar/criar categorias |
| `GET/POST` | `/api/usuarios` | Listar/criar usuários de teste |
| `GET` | `/api/usuarios/{usuarioId}/biblioteca` | Consultar biblioteca |
| `POST` | `/api/usuarios/{usuarioId}/biblioteca/{jogoId}` | Adicionar jogo |
| `DELETE` | `/api/usuarios/{usuarioId}/biblioteca/{jogoId}` | Remover jogo |
| `POST` | `/api/usuarios/{usuarioId}/biblioteca/{jogoId}/jogar` | Registrar execução simulada |

## Arquitetura e conceitos da P2

```text
Cliente HTTP -> Controller --\
                             -> IPlataformaService / PlataformaService
WinForms UI  -> MainForm ---/             |
                                            v
                                 IRepository / RepositoryEf
                                            |
                                            v
                                   AppDbContext (EF Core)
                                            |
                                            v
                                         SQLite
```

- **Repository:** contratos em `Repositories/Contratos.cs` e implementações em `*RepositoryEf.cs` isolam acesso aos dados.
- **Injeção de dependências:** registrada nos arquivos `Program.cs` com `AddScoped` e `AddDbContext`. No WinForms, o escopo é criado por operação da interface.
- **Async/Await:** consultas e gravações assíncronas com `ToListAsync()`, `FirstOrDefaultAsync()`, `SaveChangesAsync()`.
- **1:N:** `Categoria` possui muitos `Jogo`, cuja FK é `CategoriaId`.
- **N:M:** `Usuario` possui muitos `Jogo`, intermediados por `BibliotecaItem`, com chave composta `(UsuarioId, JogoId)`.

O banco SQLite fica em `%LOCALAPPDATA%\PlataformaJogos\plataforma-jogos.db`. Esse arquivo e as pastas de compilação **não devem ser publicados**.

## Guias para a apresentação

- [Guia de Fluxo Atualizado (Controller até o Banco)](docs/GUIA_FLUXO_ATUALIZADO.md): roteiro completo do funcionamento e perguntas da P2.
- [Caderno da P2](docs/CADERNO_P2.md): entidades, relacionamentos e arquitetura.
- [Testes manuais](docs/TESTES_MANUAIS.md): roteiro para validar a interface.

### Limitações acadêmicas

A versão atual não implementa autenticação ou autorização real; não deve ser exposta na internet nem usada como serviço de produção. O nome “Jogar” significa **simulação**, não instalação, download ou execução de um jogo real. Não foram realizados testes de compilação neste ambiente Linux; confira a compilação no Visual Studio ou no GitHub Actions.
