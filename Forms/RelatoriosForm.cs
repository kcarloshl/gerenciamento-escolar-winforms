using System.Data;
using System.Drawing.Printing;
using System.Text;
using GerenciamentoEscolar.Data;
using GerenciamentoEscolar.Models;

namespace GerenciamentoEscolar.Forms;

public class RelatoriosForm : FormBase
{
    private readonly RelatorioData _relatorioData = new();
    private readonly DisciplinaData _disciplinaData = new();

    private DataTable? _tabela;
    private string _titulo = "";
    private int _linhaImpressao;

    private readonly ComboBox cmbRelatorio = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 280 };
    private readonly ComboBox cmbDisciplina = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 280 };

    private readonly Button btnGerar = Estilo.Botao("Gerar", Estilo.Verde);
    private readonly Button btnImprimir = Estilo.Botao("Imprimir");
    private readonly Button btnExportar = Estilo.Botao("Exportar");

    private readonly Label lblPrevia = Estilo.Subtitulo("Pré-visualização");
    private readonly DataGridView dgvRelatorio = new();

    private readonly Label lblStatus = new()
    {
        Text = "Selecione o relatório e clique em Gerar.",
        AutoSize = true,
        ForeColor = Color.DimGray
    };

    public RelatoriosForm() : base("Relatórios", Tela.Relatorios)
    {
        MontarTela();
        ConectarEventos();
    }

    private void MontarTela()
    {
        cmbRelatorio.Items.AddRange(new object[]
        {
            "Alunos por disciplina",
            "Professores por disciplina",
            "Disciplinas: código e carga horária"
        });
        cmbRelatorio.SelectedIndex = 0;

        Estilo.Grade(dgvRelatorio);
        dgvRelatorio.AutoGenerateColumns = true;

        var filtros = new FlowLayoutPanel { AutoSize = true };
        filtros.Controls.Add(Rotulo("Relatório:"));
        filtros.Controls.Add(cmbRelatorio);
        filtros.Controls.Add(Rotulo("Disciplina:", 16));
        filtros.Controls.Add(cmbDisciplina);

        cmbRelatorio.Margin = new Padding(0, 4, 0, 4);
        cmbDisciplina.Margin = new Padding(0, 4, 0, 4);

        Estilo.Empilhar(Conteudo,
            Estilo.Titulo("RELATÓRIOS"),
            Estilo.Subtitulo("Selecione o relatório"),
            filtros,
            Estilo.Botoes(btnGerar, btnImprimir, btnExportar),
            lblPrevia,
            dgvRelatorio,
            lblStatus);
    }

    private static Label Rotulo(string texto, int margemEsquerda = 0) => new()
    {
        Text = texto,
        AutoSize = true,
        Margin = new Padding(margemEsquerda, 10, 8, 0)
    };

    private void ConectarEventos()
    {
        Load += async (_, _) => await CarregarDisciplinasAsync();
        btnGerar.Click += BtnGerar_Click;
        btnImprimir.Click += (_, _) => Imprimir();
        btnExportar.Click += (_, _) => Exportar();
    }

    private async Task CarregarDisciplinasAsync()
    {
        try
        {
            var itens = await _disciplinaData.ListarItensAsync();
            itens.Insert(0, new ItemLista(0, "Todas as disciplinas"));

            cmbDisciplina.DataSource = itens;
            cmbDisciplina.SelectedIndex = 0;
        }
        catch (Exception)
        {
            Erro("Não foi possível carregar as disciplinas do banco de dados.");
        }
    }

    private async void BtnGerar_Click(object? sender, EventArgs e)
    {
        if (cmbRelatorio.SelectedIndex < 0)
        {
            Aviso("Selecione o relatório que deseja gerar.");
            return;
        }

        if (cmbDisciplina.SelectedItem is not ItemLista filtro)
        {
            Aviso("Selecione uma disciplina ou \"Todas as disciplinas\".");
            return;
        }

        try
        {
            _tabela = await _relatorioData.GerarAsync(cmbRelatorio.SelectedIndex, filtro.Id);
            _titulo = filtro.Id == 0
                ? cmbRelatorio.Text
                : $"{cmbRelatorio.Text} - {filtro.Texto}";

            dgvRelatorio.DataSource = _tabela;
            lblPrevia.Text = $"Pré-visualização · {_titulo}";

            lblStatus.Text = _tabela.Rows.Count == 0
                ? "Nenhum registro encontrado para este relatório."
                : $"{_tabela.Rows.Count} registro(s) encontrado(s).";
        }
        catch (Exception)
        {
            Erro("Não foi possível gerar o relatório.");
        }
    }

    private bool TemDados()
    {
        if (_tabela == null || _tabela.Rows.Count == 0)
        {
            Aviso("Gere um relatório com ao menos um registro antes de continuar.");
            return false;
        }

        return true;
    }

    // ---------- Exportar (CSV, abre direto no Excel) ----------

    private void Exportar()
    {
        if (!TemDados())
            return;

        using var dialogo = new SaveFileDialog
        {
            Title = "Exportar relatório",
            Filter = "CSV (separado por ponto e vírgula)|*.csv",
            FileName = $"relatorio_{DateTime.Now:yyyyMMdd_HHmm}.csv"
        };

        if (dialogo.ShowDialog(this) != DialogResult.OK)
            return;

        try
        {
            var sb = new StringBuilder();

            sb.AppendLine(string.Join(";", _tabela!.Columns.Cast<DataColumn>().Select(c => Escapar(c.ColumnName))));

            foreach (DataRow linha in _tabela.Rows)
                sb.AppendLine(string.Join(";", linha.ItemArray.Select(v => Escapar(Convert.ToString(v) ?? ""))));

            File.WriteAllText(dialogo.FileName, sb.ToString(), new UTF8Encoding(true));

            Info("Relatório exportado com sucesso!");
        }
        catch (Exception)
        {
            Erro("Não foi possível salvar o arquivo. Verifique se ele não está aberto em outro programa.");
        }
    }

    private static string Escapar(string texto) =>
        texto.Contains(';') || texto.Contains('"') || texto.Contains('\n')
            ? $"\"{texto.Replace("\"", "\"\"")}\""
            : texto;

    // ---------- Imprimir (abre a pré-visualização de impressão) ----------

    private void Imprimir()
    {
        if (!TemDados())
            return;

        using var documento = new PrintDocument();
        documento.BeginPrint += (_, _) => _linhaImpressao = 0;
        documento.PrintPage += ImprimirPagina;

        using var previa = new PrintPreviewDialog
        {
            Document = documento,
            Width = 900,
            Height = 700
        };

        previa.ShowDialog(this);
    }

    private void ImprimirPagina(object? sender, PrintPageEventArgs e)
    {
        var tabela = _tabela;
        if (tabela == null)
            return;

        var g = e.Graphics!;
        var area = e.MarginBounds;

        using var fonteTitulo = new Font("Segoe UI", 14, FontStyle.Bold);
        using var fonteCabecalho = new Font("Segoe UI", 9, FontStyle.Bold);
        using var fonteTexto = new Font("Segoe UI", 9);
        using var formato = new StringFormat
        {
            Trimming = StringTrimming.EllipsisCharacter,
            FormatFlags = StringFormatFlags.NoWrap
        };

        float y = area.Top;

        g.DrawString(_titulo, fonteTitulo, Brushes.Black, area.Left, y);
        y += fonteTitulo.GetHeight(g) + 2;

        g.DrawString($"Emitido em {DateTime.Now:dd/MM/yyyy HH:mm}", fonteTexto, Brushes.Gray, area.Left, y);
        y += fonteTexto.GetHeight(g) + 14;

        var larguras = CalcularLarguras(tabela, area.Width);
        float altura = fonteTexto.GetHeight(g) + 6;

        var cabecalho = tabela.Columns.Cast<DataColumn>().Select(c => c.ColumnName).ToArray();
        DesenharLinha(g, fonteCabecalho, formato, larguras, area.Left, y, altura, cabecalho, true);
        y += altura;

        while (_linhaImpressao < tabela.Rows.Count && y + altura <= area.Bottom)
        {
            var valores = tabela.Rows[_linhaImpressao].ItemArray
                .Select(v => Convert.ToString(v) ?? "")
                .ToArray();

            DesenharLinha(g, fonteTexto, formato, larguras, area.Left, y, altura, valores, false);

            y += altura;
            _linhaImpressao++;
        }

        e.HasMorePages = _linhaImpressao < tabela.Rows.Count;
    }

    private static float[] CalcularLarguras(DataTable tabela, float larguraTotal)
    {
        int n = tabela.Columns.Count;
        var pesos = new float[n];

        for (int i = 0; i < n; i++)
        {
            int maior = tabela.Columns[i].ColumnName.Length;

            foreach (DataRow linha in tabela.Rows)
                maior = Math.Max(maior, (Convert.ToString(linha[i]) ?? "").Length);

            pesos[i] = Math.Clamp(maior, 6, 40);
        }

        float soma = pesos.Sum();
        return pesos.Select(p => larguraTotal * p / soma).ToArray();
    }

    private static void DesenharLinha(Graphics g, Font fonte, StringFormat formato, float[] larguras,
        float esquerda, float y, float altura, string[] valores, bool cabecalho)
    {
        float x = esquerda;

        for (int i = 0; i < valores.Length; i++)
        {
            g.DrawString(valores[i], fonte, Brushes.Black,
                new RectangleF(x + 2, y + 2, larguras[i] - 4, altura), formato);
            x += larguras[i];
        }

        g.DrawLine(cabecalho ? Pens.Black : Pens.LightGray, esquerda, y + altura, x, y + altura);
    }
}
