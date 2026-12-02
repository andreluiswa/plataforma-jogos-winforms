# Caderno de Estudos — Plataforma de Jogos com WinForms e EF Core

## Objetivo

Construir um protótipo inspirado na Steam, no qual a pessoa escolhe um usuário de teste, consulta jogos por título/categoria, adiciona jogos à biblioteca e aciona uma **execução simulada**. O código organiza responsabilidades em camadas e cobre a P2: Repository, DI, async/await, 1:N e N:M.

## Domínio

| Entidade | Responsabilidade | Principais propriedades |
|---|---|---|
| Categoria | Classifica jogos | Id, Nome, coleção Jogos |
| Jogo | Representa título no catálogo | Id, Titulo, Descricao, AnoLancamento?, UrlCapa?, Ativo, CategoriaId |
| Usuario | Identifica biblioteca de teste | Id, NomeExibicao |
| BibliotecaItem | Registra associação usuário-jogo | UsuarioId, JogoId, AdicionadoEmUtc, UltimoAcessoEmUtc? |

### Relacionamentos

**1:N:** uma `Categoria` tem vários `Jogo`. A FK `CategoriaId` fica no lado muitos (`Jogo`). `OnModelCreating` configura `HasOne(...).WithMany(...).HasForeignKey(...)`.

**N:M:** um usuário pode selecionar vários jogos; um mesmo jogo pode estar em várias bibliotecas. A entidade intermediária `BibliotecaItem` possui duas FKs e **chave primária composta** `UsuarioId + JogoId`. Assim, o mesmo par não é duplicado. `OnModelCreating` configura `HasKey(x => new { x.UsuarioId, x.JogoId })`.

## Fluxo de uso

1. O formulário (`MainForm`) coleta uma ação do usuário.
2. Cria um `IServiceScope`, resolve `IPlataformaService`.
3. `PlataformaService` aplica as regras: jogo ativo, usuário válido, não duplicar biblioteca.
4. Repositório EF consulta ou altera entidades usando `AppDbContext`.
5. `SaveChangesAsync` grava no SQLite. Os dados voltam como DTO para a interface.

## Padrão Repository

- **Contrato**: `IJogoRepository`, `ICategoriaRepository`, `IUsuarioRepository`, `IBibliotecaRepository`.
- **Implementação**: `JogoRepositoryEf`, etc., que dependem de `AppDbContext`.
- **Vantagem**: a camada de serviço depende de contratos, sem escrever SQL ou conhecer a implementação de persistência. Em testes, interfaces podem ser substituídas por implementações falsas.

## Injeção de dependências

Registros no `Program.cs`:

```csharp
services.AddDbContext<AppDbContext>(x => x.UseSqlite(DatabasePaths.ConnectionString));
services.AddScoped<IJogoRepository, JogoRepositoryEf>();
services.AddScoped<IPlataformaService, PlataformaService>();
```

**Scoped**: uma instância por escopo; neste WinForms, cada ação cria seu próprio escopo. **Transient**: nova instância por resolução. **Singleton**: instância única no container. Um `DbContext` não deve ser singleton, pois rastreia mudanças e não é seguro para operações simultâneas.

## Async/Await

Um exemplo real está em `JogoRepositoryEf`:

```csharp
return await query.OrderBy(x => x.Titulo).ToListAsync();
```

`async` permite trabalhar com operações assíncronas; `await` aguarda sem bloquear a thread durante a operação de I/O; `Task<T>` representa uma operação futura com resultado. No WinForms isso ajuda a manter a janela responsiva durante consultas ao banco.

## EF Core e migrations

- `DbContext` gerencia entidades, consultas e mudanças.
- `DbSet<Jogo>` representa o conjunto de jogos.
- `Add()` marca um objeto para inserção. Não grava sozinho no SQLite.
- `SaveChangesAsync()` aplica as alterações rastreadas.
- `Migration.Up()` define o que aplicar no banco; `Down()` define como reverter.
- `Add-Migration`: gera o código da mudança.
- `Update-Database`: aplica migrations pendentes. O aplicativo também as aplica na inicialização com `MigrateAsync()`.

## Regras de negócio implementadas

- Título obrigatório (2 a 150 caracteres), nome de categoria único e com 2 a 80 caracteres.
- Jogo pertence a categoria cadastrada; jogos de mesma categoria não podem repetir o título ignorando maiúsculas/minúsculas.
- Usuário precisa existir para receber um jogo na biblioteca.
- Não se pode adicionar um jogo inativo nem adicionar duas vezes a mesma combinação usuário-jogo.
- Simular jogar exige jogo na biblioteca e ativo; registra `UltimoAcessoEmUtc`.
- Desativar um jogo remove-o da vitrine, mas não apaga as bibliotecas nem o histórico.

## Como explicar na P2

1. **Domínio:** plataforma de seleção de jogos inspirada na Steam, sem execução real.
2. **1:N:** Categoria ↔ Jogo e a FK CategoriaId.
3. **N:M:** Usuario ↔ Jogo via BibliotecaItem e chave composta.
4. **Repository:** interface desacopla o Service do EF Core.
5. **DI:** `AddScoped` e escopos criados para cada ação.
6. **Async:** consultas e gravações assíncronas.
7. **Demo:** escolher usuário → pesquisar jogo → adicionar → ir à biblioteca → jogar (simulado) → fechar e reabrir → verificar persistência.

## Comparação com a API de estudos

A branch `v3-camada-servico` é um projeto ASP.NET Core Web API. Este projeto é **WinForms desktop**: a apresentação deixa de usar controllers/HTTP, mas preserva `Models`, `AppDbContext`, `Repository`, `Service`, abstrações e EF Core. Para a futura versão web, será necessário criar novamente uma camada HTTP e autenticação.
