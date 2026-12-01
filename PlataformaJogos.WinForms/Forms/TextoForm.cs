namespace PlataformaJogos.WinForms.Forms;

/// <summary>Diálogo simples para criar usuário ou categoria.</summary>
public sealed class TextoForm : Form
{
    private readonly TextBox _texto = new() { Dock = DockStyle.Top, MaxLength = 80 };

    public string Valor => _texto.Text.Trim();

    public TextoForm(string titulo, string rotulo)
    {
        Text = titulo;
        Font = new Font("Segoe UI", 10);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ClientSize = new Size(420, 165);

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(18),
            RowCount = 3,
            ColumnCount = 1
        };
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 35));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 45));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        Controls.Add(layout);
        layout.Controls.Add(new Label { Text = rotulo, Dock = DockStyle.Fill }, 0, 0);
        layout.Controls.Add(_texto, 0, 1);
        var rodape = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft };
        var salvar = new Button { Text = "Salvar", Width = 105, Height = 34 };
        var cancelar = new Button { Text = "Cancelar", Width = 100, Height = 34, DialogResult = DialogResult.Cancel };
        salvar.Click += (_, _) =>
        {
            if (Valor.Length < 2)
            {
                MessageBox.Show(this, "Informe ao menos 2 caracteres.", "Validação",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            DialogResult = DialogResult.OK;
            Close();
        };
        rodape.Controls.Add(salvar);
        rodape.Controls.Add(cancelar);
        layout.Controls.Add(rodape, 0, 2);
        AcceptButton = salvar;
        CancelButton = cancelar;
    }
}
