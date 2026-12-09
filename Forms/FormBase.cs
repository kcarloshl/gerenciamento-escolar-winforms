using System.Net.Mail;

namespace GerenciamentoEscolar.Forms;

public enum Tela
{
    Inicio,
    Alunos,
    Professores,
    Disciplinas,
    Matriculas,
    Relatorios
}

/// <summary>Controla qual tela está aberta: abre a nova e fecha a anterior.</summary>
public sealed class NavegacaoContext : ApplicationContext
{
    private static NavegacaoContext? _atual;

    public NavegacaoContext()
    {
        _atual = this;
        Abrir(Tela.Inicio);
    }

    public static void Ir(Tela tela) => _atual?.Abrir(tela);

    private void Abrir(Tela tela)
    {
        var antigo = MainForm;

        Form novo = tela switch
        {
            Tela.Alunos => new CadastroAlunoForm(),
            Tela.Professores => new CadastroProfessorForm(),
            Tela.Disciplinas => new CadastroDisciplinaForm(),
            Tela.Matriculas => new MatriculasForm(),
            Tela.Relatorios => new RelatoriosForm(),
            _ => new InicioForm()
        };

        if (antigo != null)
        {
            novo.StartPosition = FormStartPosition.Manual;
            novo.Bounds = antigo.WindowState == FormWindowState.Normal ? antigo.Bounds : antigo.RestoreBounds;

            if (antigo.WindowState == FormWindowState.Maximized)
                novo.WindowState = FormWindowState.Maximized;
        }

        MainForm = novo;
        novo.Show();
        antigo?.Close();
    }
}

/// <summary>Base de todas as telas: janela padrão + menu horizontal de navegação.</summary>
public abstract class FormBase : Form
{
    protected readonly Panel Conteudo = new()
    {
        Dock = DockStyle.Fill,
        Padding = new Padding(20, 16, 20, 16)
    };

    protected FormBase(string titulo, Tela telaAtual)
    {
        Text = $"Gerenciamento Escolar - {titulo}";
        Font = new Font("Segoe UI", 10F);
        ClientSize = new Size(1000, 650);
        MinimumSize = new Size(900, 600);
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Color.White;

        Controls.Add(Conteudo);
        Controls.Add(CriarBarra(telaAtual));
    }

    private static FlowLayoutPanel CriarBarra(Tela telaAtual)
    {
        var barra = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 52,
            BackColor = Estilo.Azul,
            Padding = new Padding(12, 10, 12, 0),
            WrapContents = false
        };

        var itens = new (Tela Tela, string Nome)[]
        {
            (Tela.Inicio, "Início"),
            (Tela.Alunos, "Alunos"),
            (Tela.Professores, "Professores"),
            (Tela.Disciplinas, "Disciplinas"),
            (Tela.Matriculas, "Matrículas e vínculos"),
            (Tela.Relatorios, "Relatórios")
        };

        foreach (var (tela, nome) in itens)
        {
            bool atual = tela == telaAtual;

            var botao = new Button
            {
                Text = nome,
                AutoSize = true,
                MinimumSize = new Size(90, 32),
                FlatStyle = FlatStyle.Flat,
                BackColor = atual ? Color.White : Estilo.Azul,
                ForeColor = atual ? Estilo.Azul : Color.White,
                Margin = new Padding(0, 0, 6, 0),
                Cursor = Cursors.Hand,
                UseVisualStyleBackColor = false
            };

            botao.FlatAppearance.BorderSize = 0;
            botao.Click += (_, _) =>
            {
                if (tela != telaAtual)
                    NavegacaoContext.Ir(tela);
            };

            barra.Controls.Add(botao);
        }

        return barra;
    }

    protected void Info(string mensagem) =>
        MessageBox.Show(this, mensagem, "Informação", MessageBoxButtons.OK, MessageBoxIcon.Information);

    protected void Aviso(string mensagem) =>
        MessageBox.Show(this, mensagem, "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);

    protected void Erro(string mensagem) =>
        MessageBox.Show(this, mensagem, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);

    protected bool Confirmar(string mensagem) =>
        MessageBox.Show(this, mensagem, "Confirmação", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;

    protected void AvisarInvalidos(List<string> erros) =>
        Aviso("Corrija os dados abaixo:\n\n• " + string.Join("\n• ", erros));
}

/// <summary>Cores e construtores de controles para manter as telas com a mesma aparência.</summary>
internal static class Estilo
{
    public static readonly Color Azul = Color.FromArgb(31, 78, 121);
    public static readonly Color AzulClaro = Color.FromArgb(221, 235, 247);
    public static readonly Color Verde = Color.FromArgb(226, 239, 218);
    public static readonly Color Vermelho = Color.FromArgb(252, 228, 228);

    public static Label Titulo(string texto) => new()
    {
        Text = texto,
        Font = new Font("Segoe UI", 18, FontStyle.Bold),
        ForeColor = Azul,
        AutoSize = true,
        Margin = new Padding(0, 0, 0, 10)
    };

    public static Label Subtitulo(string texto) => new()
    {
        Text = texto,
        Font = new Font("Segoe UI", 11, FontStyle.Bold),
        ForeColor = Azul,
        AutoSize = true,
        Margin = new Padding(0, 10, 0, 6)
    };

    public static Label Numero() => new()
    {
        Text = "-",
        Font = new Font("Segoe UI", 22, FontStyle.Bold),
        ForeColor = Azul,
        AutoSize = true
    };

    public static Button Botao(string texto, Color? fundo = null)
    {
        var b = new Button
        {
            Text = texto,
            AutoSize = true,
            MinimumSize = new Size(96, 34),
            FlatStyle = FlatStyle.Flat,
            BackColor = fundo ?? AzulClaro,
            ForeColor = Color.FromArgb(30, 30, 30),
            Margin = new Padding(0, 0, 8, 0),
            Padding = new Padding(10, 2, 10, 2),
            Cursor = Cursors.Hand,
            UseVisualStyleBackColor = false
        };

        b.FlatAppearance.BorderColor = Azul;
        return b;
    }

    public static FlowLayoutPanel Botoes(params Button[] botoes)
    {
        var painel = new FlowLayoutPanel { AutoSize = true, Margin = new Padding(0, 8, 0, 4) };
        painel.Controls.AddRange(botoes);
        return painel;
    }

    /// <summary>Campos em duas colunas de rótulo + controle.</summary>
    public static TableLayoutPanel GradeCampos(params (string Rotulo, Control Campo)[] itens)
    {
        var t = new TableLayoutPanel { AutoSize = true, ColumnCount = 4 };

        t.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        t.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        t.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        t.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));

        int linhas = (itens.Length + 1) / 2;
        for (int i = 0; i < linhas; i++)
            t.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        for (int i = 0; i < itens.Length; i++)
        {
            int coluna = (i % 2) * 2;
            int linha = i / 2;

            var rotulo = new Label
            {
                Text = itens[i].Rotulo,
                AutoSize = true,
                Anchor = AnchorStyles.Left,
                Margin = new Padding(0, 6, 8, 6)
            };

            var campo = itens[i].Campo;
            campo.Dock = DockStyle.Fill;
            campo.Margin = new Padding(0, 4, 18, 4);

            t.Controls.Add(rotulo, coluna, linha);
            t.Controls.Add(campo, coluna + 1, linha);
        }

        return t;
    }

    /// <summary>Empilha os controles verticalmente; DataGridView (ou Tag = "preencher") ocupa o espaço restante.</summary>
    public static void Empilhar(Control host, params Control[] controles)
    {
        var t = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = controles.Length
        };

        t.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

        foreach (var c in controles)
        {
            bool preencher = c is DataGridView || (c.Tag as string) == "preencher";

            t.RowStyles.Add(preencher ? new RowStyle(SizeType.Percent, 100) : new RowStyle(SizeType.AutoSize));
            c.Dock = DockStyle.Fill;
            t.Controls.Add(c);
        }

        host.Controls.Add(t);
    }

    public static void Grade(DataGridView g)
    {
        g.ReadOnly = true;
        g.AllowUserToAddRows = false;
        g.AllowUserToDeleteRows = false;
        g.AllowUserToResizeRows = false;
        g.MultiSelect = false;
        g.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        g.RowHeadersVisible = false;
        g.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        g.BackgroundColor = Color.White;
        g.BorderStyle = BorderStyle.FixedSingle;
        g.EnableHeadersVisualStyles = false;
        g.ColumnHeadersDefaultCellStyle.BackColor = Azul;
        g.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        g.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
        g.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        g.ColumnHeadersHeight = 32;
        g.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 248, 252);
        g.Margin = new Padding(0, 0, 0, 8);
    }

    public static DataGridViewTextBoxColumn Coluna(string cabecalho, string propriedade, string? formato = null)
    {
        var c = new DataGridViewTextBoxColumn
        {
            HeaderText = cabecalho,
            DataPropertyName = propriedade,
            SortMode = DataGridViewColumnSortMode.NotSortable
        };

        if (formato != null)
            c.DefaultCellStyle.Format = formato;

        return c;
    }
}

internal static class Validacao
{
    public static bool EmailValido(string texto)
    {
        try
        {
            string email = texto.Trim();
            var m = new MailAddress(email);
            return m.Address == email && m.Host.Contains('.');
        }
        catch (FormatException)
        {
            return false;
        }
    }
}
