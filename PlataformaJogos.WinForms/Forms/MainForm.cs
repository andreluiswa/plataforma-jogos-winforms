using Microsoft.Extensions.DependencyInjection;
using PlataformaJogos.WinForms.DTOs;
using PlataformaJogos.WinForms.Services;

namespace PlataformaJogos.WinForms.Forms;

/// <summary>
/// Interface WinForms: não contém SQL nem regras de negócio.
/// A cada operação cria um escopo DI, obtém o Service e usa DTOs para exibir o resultado.
/// </summary>
public sealed class MainForm : Form
{
    private readonly IServiceScopeFactory _escopos;
    private readonly ComboBox _usuarios = new();
    private readonly TextBox _busca = new();
    private readonly ComboBox _categoriaFiltro = new();
    private readonly DataGridView _gridCatalogo;
    private readonly DataGridView _gridBiblioteca;
    private readonly DataGridView _gridAdmin;
    private readonly TextBox _detalhes = new();
    private readonly ListBox _listaCategorias = new();
    private readonly ToolStripStatusLabel _statusTexto = new("Preparando plataforma...");
    private bool _ocupado;
    private bool _preenchendoSeletores;

    public MainForm(IServiceScopeFactory escopos)
    {
        _escopos = escopos;
        Text = "Plataforma de Jogos — WinForms / EF Core";
        StartPosition = FormStartPosition.CenterScreen;
        Size = new Size(1210, 790);
        MinimumSize = new Size(990, 690);
        Font = new Font("Segoe UI", 10);
        BackColor = Color.FromArgb(245, 247, 250);

        _gridCatalogo = CriarGrade(
            ("Id", "ID", 50), ("Titulo", "Jogo", 250),
            ("Categoria", "Categoria", 130), ("Ano", "Ano", 80));
        _gridBiblioteca = CriarGrade(
            ("JogoId", "ID", 55), ("Titulo", "Jogo", 230),
            ("Categoria", "Categoria", 125),
            ("AdicionadoEm", "Adicionado", 155), ("UltimoAcessoEm", "Último acesso", 160));
        _gridAdmin = CriarGrade(
            ("Id", "ID", 55), ("Titulo", "Jogo", 240),
            ("Categoria", "Categoria", 130), ("Ano", "Ano", 70),
            ("Situacao", "Situação", 100));

        MontarInterface();
        Shown += async (_, _) => await ExecutarAsync(CarregarTudoAsync);
    }

    private void MontarInterface()
    {
        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 3, ColumnCount = 1 };
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 76));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 28));
        Controls.Add(layout);

        var cabecalho = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill, Padding = new Padding(16, 13, 12, 4),
            FlowDirection = FlowDirection.LeftToRight, WrapContents = false,
            BackColor = Color.FromArgb(25, 37, 64)
        };
        layout.Controls.Add(cabecalho, 0, 0);
        cabecalho.Controls.Add(new Label
        {
            Text = "PLATAFORMA DE JOGOS",
            Width = 310, Height = 46,
            ForeColor = Color.White, Font = new Font("Segoe UI", 17, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleLeft
        });
        cabecalho.Controls.Add(new Label
        {
            Text = "Usuário ativo:",
            ForeColor = Color.White,
            Width = 112, Height = 45,
            TextAlign = ContentAlignment.MiddleRight
        });
        _usuarios.DropDownStyle = ComboBoxStyle.DropDownList;
        _usuarios.Width = 230;
        _usuarios.Margin = new Padding(8, 9, 8, 0);
        _usuarios.SelectedIndexChanged += async (_, _) =>
        {
            if (!_preenchendoSeletores)
                await ExecutarAsync(CarregarBibliotecaAsync);
        };
        cabecalho.Controls.Add(_usuarios);
        cabecalho.Controls.Add(Botao("Novo usuário", async () => await CriarUsuarioAsync(), 128));
        cabecalho.Controls.Add(new Label
        {
            Text = "Catálogo acadêmico • execução simulada",
            ForeColor = Color.Gainsboro, Height = 45, Width = 275,
            TextAlign = ContentAlignment.MiddleLeft
        });

        var tabs = new TabControl { Dock = DockStyle.Fill, Padding = new Point(16, 8) };
        tabs.TabPages.Add(CriarPaginaCatalogo());
        tabs.TabPages.Add(CriarPaginaBiblioteca());
        tabs.TabPages.Add(CriarPaginaAdministracao());
        layout.Controls.Add(tabs, 0, 1);

        var status = new StatusStrip { Dock = DockStyle.Fill, SizingGrip = false };
        status.Items.Add(_statusTexto);
        layout.Controls.Add(status, 0, 2);
    }

    private TabPage CriarPaginaCatalogo()
    {
        var pagina = new TabPage("Catálogo") { Padding = new Padding(12), BackColor = Color.White };
        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 2 };
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 64));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        pagina.Controls.Add(layout);

        var barra = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = false, Padding = new Padding(4, 8, 4, 4) };
        _busca.Width = 300;
        _busca.PlaceholderText = "Pesquisar por título...";
        _busca.Margin = new Padding(2, 5, 12, 4);
        _busca.KeyDown += async (_, e) =>
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                await ExecutarAsync(CarregarCatalogoAsync);
            }
        };
        _categoriaFiltro.Width = 220;
        _categoriaFiltro.DropDownStyle = ComboBoxStyle.DropDownList;
        _categoriaFiltro.Margin = new Padding(3, 5, 12, 4);
        barra.Controls.Add(_busca);
        barra.Controls.Add(_categoriaFiltro);
        barra.Controls.Add(Botao("Pesquisar", async () => await CarregarCatalogoAsync(), 120));
        barra.Controls.Add(Botao("Limpar filtros", async () =>
        {
            _busca.Clear();
            _categoriaFiltro.SelectedIndex = 0;
            await CarregarCatalogoAsync();
        }, 132));
        layout.Controls.Add(barra, 0, 0);

        var conteudo = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1 };
        conteudo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 64));
        conteudo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 36));
        conteudo.Controls.Add(_gridCatalogo, 0, 0);
        layout.Controls.Add(conteudo, 0, 1);

        var lateral = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 3, Padding = new Padding(15, 0, 0, 0) };
        lateral.RowStyles.Add(new RowStyle(SizeType.Absolute, 43));
        lateral.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        lateral.RowStyles.Add(new RowStyle(SizeType.Absolute, 90));
        lateral.Controls.Add(new Label
        {
            Text = "DETALHES DO JOGO", Font = new Font(Font, FontStyle.Bold),
            Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft
        }, 0, 0);
        _detalhes.Dock = DockStyle.Fill;
        _detalhes.Multiline = true;
        _detalhes.ReadOnly = true;
        _detalhes.ScrollBars = ScrollBars.Vertical;
        _detalhes.BackColor = Color.FromArgb(247, 249, 252);
        _detalhes.BorderStyle = BorderStyle.FixedSingle;
        _detalhes.Font = new Font("Consolas", 10);
        lateral.Controls.Add(_detalhes, 0, 1);
        var acoes = new FlowLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(0, 10, 0, 0) };
        acoes.Controls.Add(Botao("Adicionar à biblioteca", async () => await AdicionarBibliotecaAsync(), 205));
        acoes.Controls.Add(Botao("Atualizar catálogo", async () => await CarregarCatalogoAsync(), 165));
        lateral.Controls.Add(acoes, 0, 2);
        conteudo.Controls.Add(lateral, 1, 0);

        _gridCatalogo.SelectionChanged += async (_, _) =>
        {
            if (!_ocupado)
                await ExecutarAsync(AtualizarDetalhesAsync);
        };
        return pagina;
    }

    private TabPage CriarPaginaBiblioteca()
    {
        var pagina = new TabPage("Minha biblioteca") { Padding = new Padding(12), BackColor = Color.White };
        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 3 };
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 50));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 80));
        pagina.Controls.Add(layout);
        layout.Controls.Add(new Label
        {
            Text = "Jogos adicionados pelo usuário selecionado no topo da janela",
            Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft,
            Font = new Font(Font, FontStyle.Bold)
        }, 0, 0);
        layout.Controls.Add(_gridBiblioteca, 0, 1);
        var botoes = new FlowLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(0, 13, 0, 0) };
        botoes.Controls.Add(Botao("Jogar (simulação)", async () => await ExecutarJogoAsync(), 195));
        botoes.Controls.Add(Botao("Remover da biblioteca", async () => await RemoverBibliotecaAsync(), 205));
        botoes.Controls.Add(Botao("Atualizar biblioteca", async () => await CarregarBibliotecaAsync(), 180));
        layout.Controls.Add(botoes, 0, 2);
        return pagina;
    }

    private TabPage CriarPaginaAdministracao()
    {
        var pagina = new TabPage("Administração") { Padding = new Padding(12), BackColor = Color.White };
        var painel = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2 };
        painel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 72));
        painel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 28));
        pagina.Controls.Add(painel);

        var jogos = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 3, Padding = new Padding(0, 0, 12, 0) };
        jogos.RowStyles.Add(new RowStyle(SizeType.Absolute, 45));
        jogos.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        jogos.RowStyles.Add(new RowStyle(SizeType.Absolute, 90));
        jogos.Controls.Add(new Label
        {
            Text = "GERENCIAMENTO DE JOGOS (inclui inativos)",
            Dock = DockStyle.Fill, Font = new Font(Font, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleLeft
        }, 0, 0);
        jogos.Controls.Add(_gridAdmin, 0, 1);
        var botoesJogo = new FlowLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(0, 10, 0, 0) };
        botoesJogo.Controls.Add(Botao("Novo jogo", async () => await EditarJogoAsync(novo: true), 125));
        botoesJogo.Controls.Add(Botao("Editar selecionado", async () => await EditarJogoAsync(novo: false), 160));
        botoesJogo.Controls.Add(Botao("Desativar jogo", async () => await DesativarJogoAsync(), 150));
        botoesJogo.Controls.Add(Botao("Atualizar lista", async () => await CarregarAdministracaoAsync(), 140));
        jogos.Controls.Add(botoesJogo, 0, 2);
        painel.Controls.Add(jogos, 0, 0);

        var categorias = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 4 };
        categorias.RowStyles.Add(new RowStyle(SizeType.Absolute, 45));
        categorias.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        categorias.RowStyles.Add(new RowStyle(SizeType.Absolute, 65));
        categorias.RowStyles.Add(new RowStyle(SizeType.Absolute, 100));
        categorias.Controls.Add(new Label
        {
            Text = "CATEGORIAS", Font = new Font(Font, FontStyle.Bold),
            Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft
        }, 0, 0);
        _listaCategorias.Dock = DockStyle.Fill;
        _listaCategorias.IntegralHeight = false;
        categorias.Controls.Add(_listaCategorias, 0, 1);
        categorias.Controls.Add(Botao("Cadastrar categoria", async () => await CriarCategoriaAsync(), 185), 0, 2);
        categorias.Controls.Add(new Label
        {
            Text = "P2: Repository + Service + DI + async/await + relacionamentos EF Core.",
            ForeColor = Color.DimGray, Dock = DockStyle.Fill, AutoSize = false
        }, 0, 3);
        painel.Controls.Add(categorias, 1, 0);
        return pagina;
    }

    private static DataGridView CriarGrade(params (string Campo, string Titulo, int Largura)[] colunas)
    {
        var grade = new DataGridView
        {
            Dock = DockStyle.Fill,
            ReadOnly = true,
            MultiSelect = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            AllowUserToResizeRows = false,
            AutoGenerateColumns = false,
            RowHeadersVisible = false,
            BackgroundColor = Color.White,
            BorderStyle = BorderStyle.FixedSingle,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            RowTemplate = { Height = 34 }
        };
        foreach (var coluna in colunas)
        {
            grade.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = coluna.Campo,
                HeaderText = coluna.Titulo,
                MinimumWidth = Math.Min(55, coluna.Largura),
                FillWeight = coluna.Largura,
                SortMode = DataGridViewColumnSortMode.NotSortable
            });
        }
        return grade;
    }

    private Button Botao(string texto, Func<Task> acao, int largura)
    {
        var botao = new Button
        {
            Text = texto, Width = largura, Height = 36,
            Margin = new Padding(3, 2, 9, 3),
            FlatStyle = FlatStyle.System
        };
        botao.Click += async (_, _) => await ExecutarAsync(acao);
        return botao;
    }

    private async Task<T> ConsultarAsync<T>(Func<IPlataformaService, Task<T>> acao)
    {
        using var escopo = _escopos.CreateScope();
        var servico = escopo.ServiceProvider.GetRequiredService<IPlataformaService>();
        return await acao(servico);
    }

    private async Task ComandarAsync(Func<IPlataformaService, Task> acao)
    {
        using var escopo = _escopos.CreateScope();
        var servico = escopo.ServiceProvider.GetRequiredService<IPlataformaService>();
        await acao(servico);
    }

    private async Task ExecutarAsync(Func<Task> operacao)
    {
        if (_ocupado)
            return;
        _ocupado = true;
        UseWaitCursor = true;
        try
        {
            await operacao();
        }
        catch (RegraDeNegocioException ex)
        {
            MessageBox.Show(this, ex.Message, "Regra de negócio",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            _statusTexto.Text = ex.Message;
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.ToString(), "Erro inesperado",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
            _statusTexto.Text = "Erro inesperado: consulte a mensagem exibida.";
        }
        finally
        {
            UseWaitCursor = false;
            _ocupado = false;
        }
    }

    private int? UsuarioId => (_usuarios.SelectedItem as UsuarioDto)?.Id;
    private int? JogoCatalogoId => (_gridCatalogo.CurrentRow?.DataBoundItem as JogoResumoDto)?.Id;
    private int? JogoBibliotecaId => (_gridBiblioteca.CurrentRow?.DataBoundItem as BibliotecaDto)?.JogoId;
    private int? JogoAdminId => (_gridAdmin.CurrentRow?.DataBoundItem as JogoResumoDto)?.Id;

    private int ExigirUsuarioId() => UsuarioId
        ?? throw new RegraDeNegocioException("Selecione um usuário no topo da janela.");

    private async Task CarregarTudoAsync()
    {
        await CarregarUsuariosAsync();
        await CarregarCategoriasAsync();
        await CarregarCatalogoAsync();
        await CarregarBibliotecaAsync();
        await CarregarAdministracaoAsync();
        _statusTexto.Text = "Banco conectado • Catálogo disponível • Dados salvos automaticamente no SQLite";
    }

    private async Task CarregarUsuariosAsync(int? selecionarId = null)
    {
        var lista = await ConsultarAsync(s => s.ListarUsuariosAsync());
        var idAnterior = selecionarId ?? UsuarioId;
        _preenchendoSeletores = true;
        try
        {
            _usuarios.DataSource = null;
            _usuarios.DisplayMember = nameof(UsuarioDto.NomeExibicao);
            _usuarios.DataSource = lista;
            _usuarios.SelectedItem = lista.FirstOrDefault(x => x.Id == idAnterior)
                ?? lista.FirstOrDefault();
        }
        finally
        {
            _preenchendoSeletores = false;
        }
    }

    private async Task CarregarCategoriasAsync()
    {
        var lista = await ConsultarAsync(s => s.ListarCategoriasAsync());
        var anterior = (_categoriaFiltro.SelectedItem as FiltroCategoria)?.Id;
        _preenchendoSeletores = true;
        try
        {
            _categoriaFiltro.Items.Clear();
            _categoriaFiltro.Items.Add(new FiltroCategoria(null, "Todas as categorias"));
            foreach (var categoria in lista)
                _categoriaFiltro.Items.Add(new FiltroCategoria(categoria.Id, categoria.Nome));
            _categoriaFiltro.SelectedItem = _categoriaFiltro.Items.Cast<FiltroCategoria>()
                .FirstOrDefault(x => x.Id == anterior) ?? _categoriaFiltro.Items[0];
            _listaCategorias.DisplayMember = nameof(CategoriaDto.Nome);
            _listaCategorias.DataSource = null;
            _listaCategorias.DataSource = lista;
        }
        finally
        {
            _preenchendoSeletores = false;
        }
    }

    private async Task CarregarCatalogoAsync()
    {
        var categoria = (_categoriaFiltro.SelectedItem as FiltroCategoria)?.Id;
        var lista = await ConsultarAsync(s => s.PesquisarJogosAsync(_busca.Text, categoria));
        _gridCatalogo.DataSource = lista;
        await AtualizarDetalhesAsync();
        _statusTexto.Text = $"Catálogo atualizado: {lista.Count} jogo(s) encontrado(s).";
    }

    private async Task AtualizarDetalhesAsync()
    {
        if (JogoCatalogoId is not int id)
        {
            _detalhes.Text = "Selecione um jogo no catálogo.";
            return;
        }
        var jogo = await ConsultarAsync(s => s.ObterJogoAsync(id));
        _detalhes.Text = jogo is null ? "Jogo indisponível." :
            $"JOGO: {jogo.Titulo}{Environment.NewLine}{Environment.NewLine}" +
            $"Categoria: {jogo.Categoria}{Environment.NewLine}" +
            $"Ano: {jogo.AnoLancamento?.ToString() ?? "Não informado"}{Environment.NewLine}" +
            $"Status: {(jogo.Ativo ? "Disponível" : "Inativo")}{Environment.NewLine}{Environment.NewLine}" +
            $"Descrição:{Environment.NewLine}{jogo.Descricao}{Environment.NewLine}{Environment.NewLine}" +
            $"Capa (URL):{Environment.NewLine}{jogo.UrlCapa ?? "Não informada"}";
    }

    private async Task CarregarBibliotecaAsync()
    {
        if (UsuarioId is not int id)
        {
            _gridBiblioteca.DataSource = null;
            return;
        }
        var lista = await ConsultarAsync(s => s.ListarBibliotecaAsync(id));
        _gridBiblioteca.DataSource = lista;
        _statusTexto.Text = $"Biblioteca carregada: {lista.Count} jogo(s).";
    }

    private async Task CarregarAdministracaoAsync()
    {
        var lista = await ConsultarAsync(s => s.PesquisarJogosAsync(null, null, apenasAtivos: false));
        _gridAdmin.DataSource = lista;
    }

    private async Task CriarUsuarioAsync()
    {
        using var formulario = new TextoForm("Novo usuário", "Nome de exibição:");
        if (formulario.ShowDialog(this) != DialogResult.OK)
            return;
        var usuario = await ConsultarAsync(s => s.CriarUsuarioAsync(formulario.Valor));
        await CarregarUsuariosAsync(usuario.Id);
        await CarregarBibliotecaAsync();
        _statusTexto.Text = $"Usuário '{usuario.NomeExibicao}' cadastrado.";
    }

    private async Task CriarCategoriaAsync()
    {
        using var formulario = new TextoForm("Nova categoria", "Nome da categoria:");
        if (formulario.ShowDialog(this) != DialogResult.OK)
            return;
        var categoria = await ConsultarAsync(s => s.CriarCategoriaAsync(formulario.Valor));
        await CarregarCategoriasAsync();
        _statusTexto.Text = $"Categoria '{categoria.Nome}' cadastrada.";
    }

    private async Task EditarJogoAsync(bool novo)
    {
        JogoDetalheDto? existente = null;
        if (!novo)
        {
            var id = JogoAdminId ?? throw new RegraDeNegocioException("Selecione um jogo na administração.");
            existente = await ConsultarAsync(s => s.ObterJogoAsync(id));
            if (existente is null)
                throw new RegraDeNegocioException("O jogo selecionado não foi encontrado.");
        }
        var categorias = await ConsultarAsync(s => s.ListarCategoriasAsync());
        using var formulario = new JogoEditorForm(categorias, existente);
        if (formulario.ShowDialog(this) != DialogResult.OK || formulario.Resultado is null)
            return;
        var entrada = formulario.Resultado;
        var idAtual = existente?.Id;
        var salvo = await ConsultarAsync(s => s.SalvarJogoAsync(entrada, idAtual));
        await CarregarAdministracaoAsync();
        await CarregarCatalogoAsync();
        await CarregarBibliotecaAsync();
        _statusTexto.Text = $"Jogo '{salvo.Titulo}' salvo com sucesso.";
    }

    private async Task DesativarJogoAsync()
    {
        var id = JogoAdminId ?? throw new RegraDeNegocioException("Selecione um jogo na administração.");
        if (MessageBox.Show(this, "Desativar este jogo no catálogo? Ele continuará registrado no banco.",
            "Confirmar desativação", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            return;
        await ComandarAsync(s => s.DesativarJogoAsync(id));
        await CarregarAdministracaoAsync();
        await CarregarCatalogoAsync();
        _statusTexto.Text = "Jogo desativado.";
    }

    private async Task AdicionarBibliotecaAsync()
    {
        var usuarioId = ExigirUsuarioId();
        var jogoId = JogoCatalogoId ?? throw new RegraDeNegocioException("Selecione um jogo no catálogo.");
        await ComandarAsync(s => s.AdicionarNaBibliotecaAsync(usuarioId, jogoId));
        await CarregarBibliotecaAsync();
        MessageBox.Show(this, "Jogo adicionado à biblioteca do usuário.", "Biblioteca",
            MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private async Task RemoverBibliotecaAsync()
    {
        var usuarioId = ExigirUsuarioId();
        var jogoId = JogoBibliotecaId ?? throw new RegraDeNegocioException("Selecione um jogo na biblioteca.");
        await ComandarAsync(s => s.RemoverDaBibliotecaAsync(usuarioId, jogoId));
        await CarregarBibliotecaAsync();
        _statusTexto.Text = "Jogo removido da biblioteca.";
    }

    private async Task ExecutarJogoAsync()
    {
        var usuarioId = ExigirUsuarioId();
        var jogoId = JogoBibliotecaId ?? throw new RegraDeNegocioException("Selecione um jogo na biblioteca.");
        var mensagem = await ConsultarAsync(s => s.ExecutarSimuladoAsync(usuarioId, jogoId));
        await CarregarBibliotecaAsync();
        MessageBox.Show(this, mensagem, "Jogar — simulação",
            MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private sealed record FiltroCategoria(int? Id, string Nome)
    {
        public override string ToString() => Nome;
    }
}
