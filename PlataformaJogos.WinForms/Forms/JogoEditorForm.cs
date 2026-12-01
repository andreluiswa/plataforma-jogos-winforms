using PlataformaJogos.WinForms.DTOs;

namespace PlataformaJogos.WinForms.Forms;

/// <summary>Janela de cadastro/edição de jogo, criada em código (sem arquivos Designer).</summary>
public sealed class JogoEditorForm : Form
{
    private readonly TextBox _titulo = new();
    private readonly TextBox _descricao = new();
    private readonly TextBox _urlCapa = new();
    private readonly NumericUpDown _ano = new();
    private readonly ComboBox _categorias = new();
    private readonly CheckBox _ativo = new();

    public JogoEntradaDto? Resultado { get; private set; }

    public JogoEditorForm(List<CategoriaDto> categorias, JogoDetalheDto? jogo = null)
    {
        Text = jogo is null ? "Cadastrar jogo" : "Editar jogo";
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(580, 480);
        MinimumSize = new Size(530, 480);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Font = new Font("Segoe UI", 10);

        var tabela = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(18),
            RowCount = 8,
            ColumnCount = 2
        };
        tabela.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 155));
        tabela.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        tabela.RowStyles.Add(new RowStyle(SizeType.Absolute, 46));
        tabela.RowStyles.Add(new RowStyle(SizeType.Absolute, 104));
        tabela.RowStyles.Add(new RowStyle(SizeType.Absolute, 46));
        tabela.RowStyles.Add(new RowStyle(SizeType.Absolute, 46));
        tabela.RowStyles.Add(new RowStyle(SizeType.Absolute, 46));
        tabela.RowStyles.Add(new RowStyle(SizeType.Absolute, 44));
        tabela.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        tabela.RowStyles.Add(new RowStyle(SizeType.Absolute, 54));
        Controls.Add(tabela);

        _titulo.Dock = DockStyle.Fill;
        _titulo.MaxLength = 150;
        _descricao.Multiline = true;
        _descricao.ScrollBars = ScrollBars.Vertical;
        _descricao.MaxLength = 2000;
        _descricao.Dock = DockStyle.Fill;
        _ano.Minimum = 0;
        _ano.Maximum = 2100;
        _ano.Dock = DockStyle.Fill;
        _urlCapa.Dock = DockStyle.Fill;
        _urlCapa.MaxLength = 500;
        _categorias.DropDownStyle = ComboBoxStyle.DropDownList;
        _categorias.Dock = DockStyle.Fill;
        _categorias.DisplayMember = nameof(CategoriaDto.Nome);
        // Adiciona os itens diretamente para que a coleção já esteja disponível
        // antes de selecionar o primeiro índice (o DataSource pode ser aplicado
        // somente quando o ComboBox cria seu handle no WinForms).
        _categorias.Items.AddRange(categorias.Cast<object>().ToArray());
        _ativo.Checked = true;
        _ativo.Text = "Exibir no catálogo";
        _ativo.AutoSize = true;

        AdicionarLinha(tabela, 0, "Título *", _titulo);
        AdicionarLinha(tabela, 1, "Descrição", _descricao);
        AdicionarLinha(tabela, 2, "Ano (0 = vazio)", _ano);
        AdicionarLinha(tabela, 3, "Categoria *", _categorias);
        AdicionarLinha(tabela, 4, "URL da capa", _urlCapa);
        AdicionarLinha(tabela, 5, "Disponibilidade", _ativo);

        var aviso = new Label
        {
            Text = "A imagem da capa fica como URL informativa; não é necessário baixar imagens.",
            ForeColor = Color.DimGray,
            AutoSize = true,
            Dock = DockStyle.Fill
        };
        tabela.Controls.Add(aviso, 0, 6);
        tabela.SetColumnSpan(aviso, 2);

        var botoes = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft };
        var salvar = new Button { Text = "Salvar jogo", Width = 126, Height = 36 };
        var cancelar = new Button { Text = "Cancelar", Width = 110, Height = 36, DialogResult = DialogResult.Cancel };
        salvar.Click += (_, _) => Confirmar();
        botoes.Controls.Add(salvar);
        botoes.Controls.Add(cancelar);
        tabela.Controls.Add(botoes, 0, 7);
        tabela.SetColumnSpan(botoes, 2);
        AcceptButton = salvar;
        CancelButton = cancelar;

        if (jogo is not null)
        {
            _titulo.Text = jogo.Titulo;
            _descricao.Text = jogo.Descricao;
            _ano.Value = jogo.AnoLancamento ?? 0;
            _urlCapa.Text = jogo.UrlCapa ?? string.Empty;
            _ativo.Checked = jogo.Ativo;
            _categorias.SelectedItem = categorias.FirstOrDefault(x => x.Id == jogo.CategoriaId);
        }
        else if (categorias.Count > 0)
        {
            _categorias.SelectedIndex = 0;
        }
    }

    private static void AdicionarLinha(TableLayoutPanel layout, int indice, string titulo, Control controle)
    {
        var label = new Label
        {
            Text = titulo,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft,
            AutoSize = false
        };
        layout.Controls.Add(label, 0, indice);
        layout.Controls.Add(controle, 1, indice);
        controle.Margin = new Padding(3, 4, 3, 5);
    }

    private void Confirmar()
    {
        if (string.IsNullOrWhiteSpace(_titulo.Text))
        {
            MessageBox.Show(this, "Informe o título do jogo.", "Validação",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            _titulo.Focus();
            return;
        }
        if (_categorias.SelectedItem is not CategoriaDto categoria)
        {
            MessageBox.Show(this, "Cadastre uma categoria antes de cadastrar um jogo.",
                "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        Resultado = new JogoEntradaDto(
            _titulo.Text, _descricao.Text, _ano.Value == 0 ? null : (int)_ano.Value,
            _urlCapa.Text, categoria.Id, _ativo.Checked);
        DialogResult = DialogResult.OK;
        Close();
    }
}
