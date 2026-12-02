# Guia de Fluxo — Plataforma de Jogos (.NET 11 / P2)

**Versão:** 02/12/2026  
**Fonte:** `PlataformaJogos_WinForms_NET11.zip`, incluindo os projetos `PlataformaJogos.Api` e `PlataformaJogos.WinForms`.  
**Objetivo:** explicar a ordem real de funcionamento do sistema, do pedido do usuário até o banco SQLite e a resposta.

## 1. Visão geral: dois caminhos de entrada

**A aplicação tem duas entradas distintas, que usam as mesmas regras e dados.**

```text
ENTRADA WEB (HTTP)                              ENTRADA WINDOWS (WINFORMS)
Cliente / arquivo .http                         Clique em MainForm
          |                                             |
          v                                             v
JogosController, BibliotecaController etc.    MainForm (via IPlataformaService)
          |                                             |
          +--------------------+------------------------+
                               |
                               v
                IPlataformaService -> PlataformaService
                               |
                               v
           IJogoRepository -> JogoRepositoryEf (ou outro Repository)
                               |
                               v
                     AppDbContext (EF Core)
                               |
                               v
                         Banco SQLite
                               |
                  resposta pelo caminho inverso
```

**Controller** recebe pedidos HTTP e devolve códigos como 200, 201, 204 e 404. **MainForm** recebe cliques e exibe resultados na interface. Nenhum dos dois deveria escrever SQL ou concentrar regras de negócio.

## 2. Antes das requisições: o que acontece no Program.cs?

A configuração é feita **antes** de o programa aceitar ações do usuário. No projeto ASP.NET Core (`PlataformaJogos.Api/Program.cs`):

```csharp
builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddDbContext<AppDbContext>(opcoes =>
    opcoes.UseSqlite(DatabasePaths.ConnectionString));
builder.Services.AddScoped<IJogoRepository, JogoRepositoryEf>();
builder.Services.AddScoped<IPlataformaService, PlataformaService>();
```

- `AddControllers()` habilita os Controllers HTTP.
- `AddOpenApi()` registra os serviços de documentação da API. Em desenvolvimento, `MapOpenApi()` disponibiliza o documento OpenAPI; **isso não instala automaticamente a interface Swagger UI**.
- `AddDbContext<AppDbContext>()` registra o contexto, configurado para SQLite. Por padrão, tem ciclo de vida **Scoped**.
- `AddScoped<Interface, Implementacao>()` informa ao .NET qual classe instanciar quando alguém solicitar determinada interface.
- Outras interfaces de repositório (`IBibliotecaRepository`, `ICategoriaRepository`, `IUsuarioRepository`) também são registradas.

Na inicialização, a API abre um escopo, chama `contexto.Database.Migrate()` e `DadosIniciais.InicializarAsync(contexto)`: cria/atualiza as tabelas pelas migrations e insere exemplos quando necessário.

No **WinForms** (`PlataformaJogos.WinForms/Program.cs`), a configuração é parecida, mas usa `new ServiceCollection()`. Como não existem requisições HTTP, o `MainForm` cria seu escopo com `_escopos.CreateScope()` antes de resolver `IPlataformaService`.

### Três tempos de vida da injeção de dependências

| Registro | Significado | Exemplo didático |
|---|---|---|
| `AddScoped` | Uma instância no mesmo escopo | `AppDbContext`, Repository, Service |
| `AddTransient` | Nova instância a cada resolução | Serviço leve e sem estado |
| `AddSingleton` | Uma instância compartilhada pelo contêiner | Configuração imutável ou cache apropriado |

**Importante:** não registrar um `AppDbContext` como Singleton: ele rastreia entidades e não é seguro para uso concorrente. No ASP.NET Core, um escopo normalmente corresponde a uma requisição; no WinForms, é criado para cada operação.

## 3. Exemplo A — Consultar jogos: do Controller ao banco e de volta

**Pedido de exemplo:** `GET /api/jogos?busca=Nebula`

**Passo 1 — Controller.** O método `JogosController.Get(...)` recebe os filtros `busca`, `categoriaId` e `apenasAtivos`. O Controller recebe `IPlataformaService` no construtor (injeção de dependências).

```csharp
var jogos = await service.PesquisarJogosAsync(busca, categoriaId, apenasAtivos);
return Ok(jogos);
```

**Passo 2 — Service.** `PlataformaService.PesquisarJogosAsync()` solicita a busca ao repositório e converte os resultados para `JogoResumoDto`. O DTO contém os campos apropriados para a resposta, sem expor necessariamente todas as propriedades do Model.

**Passo 3 — Repository.** `JogoRepositoryEf.PesquisarAsync()` monta a consulta com LINQ. Exemplo extraído do código:

```csharp
var query = db.Jogos.AsNoTracking()
    .Include(x => x.Categoria).AsQueryable();
// ... filtros Where() / EF.Functions.Like()
return await query.OrderBy(x => x.Titulo).ToListAsync();
```

- `db` é o nome da variável de `AppDbContext` **nesse arquivo**. É equivalente ao `_context` do desenho ou de outros exemplos. O nome não altera sua função.
- `DbSet<Jogo> Jogos` representa o conjunto de entidades `Jogo` acessado pelo EF Core.
- `AsNoTracking()` evita rastrear entidades numa consulta de leitura.
- `Include()` busca a categoria relacionada, necessária para montar o DTO.
- `Where()` e `Like()` filtram registros; `ToListAsync()` executa a consulta assincronamente.

**Passo 4 — ORM e banco.** O **Entity Framework Core** traduz a expressão LINQ para comandos SQL e consulta o banco **SQLite**. O `AppDbContext` administra essa operação.

**Passo 5 — Resposta.** SQLite → Repository (entidades) → Service (DTOs) → Controller (`200 OK` em JSON) → cliente. No WinForms, a lista volta ao `MainForm` e é apresentada no catálogo.

## 4. Exemplo B — Adicionar à biblioteca: onde os dados são gravados

**Pedido:** `POST /api/usuarios/1/biblioteca/5`

1. **BibliotecaController.Adicionar()** recebe `usuarioId = 1` e `jogoId = 5`.
2. **PlataformaService.AdicionarNaBibliotecaAsync()** verifica se o usuário existe, se o jogo existe e está ativo, e se ainda não integra a biblioteca.
3. **BibliotecaRepositoryEf.Adicionar()** executa `db.BibliotecaItens.Add(item)`. O EF Core passa a **acompanhar** a inclusão, mas a alteração ainda não está gravada no arquivo SQLite.
4. **BibliotecaRepositoryEf.SalvarAsync()** executa `await db.SaveChangesAsync()`. Agora o EF Core envia a gravação ao banco.
5. **Controller** responde com a confirmação, se não houver erro.

**Diferença mais importante da P2:**

```csharp
// 1) Marca o objeto para inclusão no rastreamento do EF Core
db.BibliotecaItens.Add(item);
// 2) Persiste as alterações pendentes no SQLite
await db.SaveChangesAsync();
```

O **Service** é quem decide **se pode** adicionar; o **Repository** decide **como acessar** os dados; o **EF Core** coordena as operações com o banco.

## 5. Exemplo C — Jogar: execução simulada

**Pedido:** `POST /api/usuarios/1/biblioteca/5/jogar`

`BibliotecaController.Jogar()` chama `PlataformaService.ExecutarSimuladoAsync()`. O Service procura o par usuário/jogo, confirma que o jogo está ativo, define `UltimoAcessoEmUtc = DateTime.UtcNow` e pede `biblioteca.SalvarAsync()`.

**Nenhum jogo real é aberto.** A operação comprova validação, persistência de um campo atualizado e resposta HTTP.

## 6. Entidades, DbSet e relacionamentos

As classes ficam em `PlataformaJogos.WinForms/Models/`. O arquivo `Data/AppDbContext.cs` contém:

```csharp
public DbSet<Jogo> Jogos => Set<Jogo>();
public DbSet<Categoria> Categorias => Set<Categoria>();
public DbSet<Usuario> Usuarios => Set<Usuario>();
public DbSet<BibliotecaItem> BibliotecaItens => Set<BibliotecaItem>();
```

- **Model (`Jogo`)**: classe de domínio com propriedades como `Id`, `Titulo`, `CategoriaId`.
- **DbSet**: porta de acesso ao conjunto de entidades em consultas e operações de gravação; normalmente mapeado a uma tabela.
- **AppDbContext**: contexto do EF Core que coordena consultas, rastreamento e `SaveChangesAsync()`.
- **SQLite**: arquivo que contém os registros persistidos.

**1:N — Categoria → Jogo.** Uma categoria pode conter vários jogos; cada jogo tem `CategoriaId` (chave estrangeira no lado muitos). O `OnModelCreating()` usa `HasOne(...).WithMany(...).HasForeignKey(x => x.CategoriaId)`.

**N:M — Usuario ↔ Jogo.** Um usuário pode selecionar muitos jogos e um mesmo jogo pode estar em muitas bibliotecas. A entidade intermediária `BibliotecaItem` usa a **chave composta** `(UsuarioId, JogoId)`, configurada com `HasKey(...)`, impedindo duplicação do mesmo par.

## 7. Interfaces, Repository e inversão de dependência

Os contratos estão em `Repositories/Contratos.cs`: `IJogoRepository`, `IBibliotecaRepository`, `ICategoriaRepository` e `IUsuarioRepository`. As implementações `*RepositoryEf.cs` fazem as consultas com EF Core.

`PlataformaService` depende das **interfaces**, não cria `new JogoRepositoryEf()`. O contêiner de DI fornece a implementação cadastrada no `Program.cs`.

**Por que isso importa?** Permite trocar implementação e testar regras de negócio sem acoplar toda a aplicação ao banco. Separar responsabilidades também ajuda na manutenção (SRP/DIP, princípios SOLID).

## 8. Async/Await: o que é e onde aparece

- `Task<T>`: representa uma operação assíncrona que produzirá um valor.
- `async`: permite usar `await` dentro do método.
- `await`: aguarda a operação sem bloquear a thread enquanto o trabalho assíncrono de I/O está pendente.
- Exemplos: `ToListAsync()`, `FirstOrDefaultAsync()`, `AnyAsync()` e `SaveChangesAsync()`.

Na API, isso ajuda a atender requisições concorrentes sem manter threads presas em esperas de banco. No WinForms, permite que o aplicativo não bloqueie a interface durante essas esperas.

## 9. Migration, banco e respostas HTTP

As migrations estão em `PlataformaJogos.WinForms/Data/Migrations/`. O comando `Add-Migration` gera os arquivos das mudanças; `Update-Database` aplica alterações ao banco. Na inicialização do projeto, `Database.Migrate()` aplica migrations pendentes automaticamente. `Up()` descreve como aplicar a estrutura; `Down()` como revertê-la.

O banco está configurado em `Data/DatabasePaths.cs` no caminho `%LOCALAPPDATA%\PlataformaJogos\plataforma-jogos.db`.

| Requisição | Método do Controller | Resposta esperada no código enviado |
|---|---|---|
| `GET /api/jogos` | `JogosController.Get` | `200 OK` |
| `GET /api/jogos/9999` | `GetPorId` (não existe) | `404 Not Found` |
| `POST /api/jogos` | `Post` | `201 Created` |
| `PUT /api/jogos/5` | `Put` | `200 OK` |
| `DELETE /api/jogos/5` | `Delete` | `204 No Content` (desativação lógica) |
| `POST /api/usuarios/1/biblioteca/5` | `BibliotecaController.Adicionar` | `200 OK` ou `400 Bad Request` |

**Observação da versão recebida:** os Controllers retornam `400 Bad Request` para várias falhas de regra de negócio, inclusive alguns registros não encontrados. Isso é o comportamento atual do código, não uma recomendação universal de desenho de APIs. Não há autenticação de usuários; não exponha essa API publicamente sem adicionar autenticação e autorização.

## 10. Como apresentar em 60 segundos

> Minha aplicação é uma Plataforma de Jogos inspirada na Steam. Ela tem duas entradas: WinForms e uma API ASP.NET Core. Na API, o Controller recebe a requisição; no WinForms, o Form recebe o clique. Ambos chamam o Service, que concentra as regras de negócio. O Service utiliza interfaces de Repository, e o Repository acessa o SQLite por meio do AppDbContext do Entity Framework Core. No Program.cs, a injeção de dependências conecta cada interface à sua implementação usando AddScoped. As consultas e gravações são assíncronas com async/await e SaveChangesAsync. O banco tem relacionamento um-para-muitos entre Categoria e Jogo e muitos-para-muitos entre Usuario e Jogo, usando BibliotecaItem.

### Demonstração sugerida

1. Mostre `PlataformaJogos.Api/Controllers/JogosController.cs` e a rota `GET /api/jogos`.
2. Abra `PlataformaJogos.WinForms/Services/PlataformaService.cs` e localize `PesquisarJogosAsync()`.
3. Mostre `Repositories/JogoRepositoryEf.cs`, destacando `db.Jogos`, `Include` e `ToListAsync()`.
4. Abra `Data/AppDbContext.cs` para explicar `DbSet`, FK e chave composta.
5. Volte ao `Program.cs` da API para explicar `AddScoped` e `AddDbContext`.
6. Demonstre adicionar um jogo na biblioteca e simular a execução, se o programa estiver funcionando.

## 11. Perguntas e respostas rápidas da P2

**1. Por onde começa a requisição web?** Pelo Controller, que recebe o HTTP.

**2. Onde ficam as regras?** No Service, não no Controller ou Repository.

**3. Por que Repository?** Para isolar o acesso a dados e depender de interfaces.

**4. O que `_context` ou `db` representa?** Uma referência a uma instância de `AppDbContext`.

**5. DbContext é o banco?** Não. É o objeto do EF Core que gerencia a comunicação com o banco.

**6. O que é `DbSet<Jogo>`?** Conjunto de entidades Jogo com operações de consulta e persistência.

**7. `Add()` já salva?** Não. Para persistir, chama-se `SaveChanges()` ou `SaveChangesAsync()`.

**8. O que é `AddScoped`?** Uma instância compartilhada por escopo.

**9. E `AddTransient` / `AddSingleton`?** Nova instância a cada resolução / instância compartilhada pelo contêiner.

**10. Por que async/await?** Para aguardar I/O assíncrono sem bloquear a thread na espera.

**11. Onde fica a FK em 1:N?** Em `Jogo.CategoriaId`, no lado muitos.

**12. Como fazemos N:M?** Com `BibliotecaItem` e chave composta `(UsuarioId, JogoId)`.

**13. O que é ORM?** Mapeamento objeto-relacional; o EF Core converte operações sobre entidades em operações de banco.

**14. Qual diferença entre Controller e MainForm?** Controller atende HTTP; MainForm recebe eventos gráficos. Os dois usam o Service.

**15. O que `Migrate()` faz?** Aplica migrations ainda pendentes ao banco configurado.

---

**Caminho de estudo:** primeiro a explicação oral; depois localizar o método no arquivo; por último demonstrar a operação e identificar por que cada camada existe.
