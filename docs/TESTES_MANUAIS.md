# Roteiro de validação no Visual Studio (Windows)

## Ambiente

- Visual Studio 2026 (18+) + desenvolvimento desktop .NET.
- .NET SDK 11.
- NuGet online para restaurar pacotes na primeira execução.

## Checklist

- [ ] Abrir `PlataformaJogos.sln`, restaurar NuGet e executar F5.
- [ ] Janela abre com 2 usuários de teste, 5 jogos e categorias cadastradas.
- [ ] Pesquisar `Nebula` mostra apenas `Nebula Drift`.
- [ ] Filtrar categoria `RPG` mostra `Crônicas de Valoria`.
- [ ] Selecionar `Jogador 1`, adicionar `Nebula Drift` à biblioteca.
- [ ] Adicionar o mesmo jogo novamente: mensagem de duplicidade.
- [ ] Abrir `Minha biblioteca`: jogo aparece para Jogador 1.
- [ ] Trocar para Jogador 2: a biblioteca é diferente/vazia.
- [ ] Voltar para Jogador 1, clicar `Jogar (simulação)` e conferir `Último acesso`.
- [ ] Criar uma nova categoria pela aba Administração.
- [ ] Criar novo jogo na categoria cadastrada e conferir sua exibição no Catálogo.
- [ ] Editar jogo criado, salvar e verificar informações.
- [ ] Desativar um jogo e confirmar que ele some do catálogo e permanece no banco.
- [ ] Remover um jogo da biblioteca e confirmar que o vínculo desapareceu.
- [ ] Fechar e reabrir a aplicação: categorias, jogos, usuários e bibliotecas persistem.
- [ ] Examinar `%LOCALAPPDATA%\PlataformaJogos\plataforma-jogos.db` com DB Browser for SQLite, se disponível.

## Observações

Não rode `Drop-Database` durante a avaliação: isso exclui os dados do banco de teste. Para um banco descartável, feche o app e remova apenas o arquivo `.db` do caminho indicado, ciente da perda de dados. Não compartilhe esse arquivo se contiver dados próprios.

**Ciclo de vida**: WinForms não cria escopos automaticamente como o ASP.NET Core. Nesta aplicação cada ação usa `IServiceScopeFactory.CreateScope()` para obter um Service + `DbContext` Scoped.
