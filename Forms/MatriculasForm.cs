using GerenciamentoEscolar.Data;
using GerenciamentoEscolar.Models;
using MySqlConnector;

namespace GerenciamentoEscolar.Forms;

/// <summary>Bloco reutilizável: combo de seleção + Incluir + lista + Remover.</summary>
internal sealed class PainelRelacao : GroupBox
{
    private readonly string _titulo;

    public ComboBox Selecao { get; } = new()
    {
        DropDownStyle = ComboBoxStyle.DropDown,
        AutoCompleteMode = AutoCompleteMode.SuggestAppend,
        AutoCompleteSource = AutoCompleteSource.ListItems,
        Dock = DockStyle.Fill
    };

    public Button Incluir { get; } = Estilo.Botao("Incluir", Estilo.Verde);

    public ListBox Lista { get; } = new() { Dock = DockStyle.Fill, IntegralHeight = false };

    public Button Remover { get; } = Estilo.Botao("Remover selecionado", Estilo.Vermelho);

    public PainelRelacao(string titulo, string rotuloSelecao)
    {
        _titulo = titulo;
        Text = titulo;
        Padding = new Padding(10);

        Incluir.Margin = new Padding(8, 0, 0, 0);
        Remover.Margin = new Padding(0, 8, 0, 0);
        Remover.Anchor = AnchorStyles.Right;

        var t = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 4 };
        t.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        t.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        t.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        t.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        t.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        t.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        var rotulo = new Label { Text = rotuloSelecao, AutoSize = true, Margin = new Padding(0, 0, 0, 4) };

        t.Controls.Add(rotulo, 0, 0);
        t.SetColumnSpan(rotulo, 2);
        t.Controls.Add(Selecao, 0, 1);
        t.Controls.Add(Incluir, 1, 1);
        t.Controls.Add(Lista, 0, 2);
        t.SetColumnSpan(Lista, 2);
        t.Controls.Add(Remover, 0, 3);
        t.SetColumnSpan(Remover, 2);

        Controls.Add(t);
    }

    public void Carregar(List<ItemLista> disponiveis, List<ItemLista> associados)
    {
        Selecao.DataSource = disponiveis;
        Selecao.SelectedIndex = -1;
        Selecao.Text = "";

        Lista.DataSource = associados;
        Lista.SelectedIndex = -1;

        Text = $"{_titulo} ({associados.Count})";
        Enabled = true;
    }

    public void Limpar()
    {
        Selecao.DataSource = null;
        Lista.DataSource = null;
        Text = _titulo;
        Enabled = false;
    }
}

public class MatriculasForm : FormBase
{
    private readonly DisciplinaData _disciplinaData = new();
    private readonly RelacionamentoData _dados = new();
    private bool _carregando;

    private readonly ComboBox cmbDisciplina = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly PainelRelacao pnlAlunos = new("Alunos matriculados", "Adicionar aluno:");
    private readonly PainelRelacao pnlProfessores = new("Professores vinculados", "Adicionar professor:");

    private readonly Label lblStatus = new()
    {
        AutoSize = true,
        ForeColor = Color.DimGray,
        Margin = new Padding(0, 8, 0, 0)
    };

    public MatriculasForm() : base("Matrículas e vínculos", Tela.Matriculas)
    {
        MontarTela();
        ConectarEventos();
    }

    private void MontarTela()
    {
        var paineis = new TableLayoutPanel { ColumnCount = 2, RowCount = 1, Tag = "preencher" };
        paineis.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        paineis.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        paineis.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        pnlAlunos.Dock = DockStyle.Fill;
        pnlAlunos.Margin = new Padding(0, 0, 8, 0);
        pnlProfessores.Dock = DockStyle.Fill;
        pnlProfessores.Margin = new Padding(8, 0, 0, 0);

        paineis.Controls.Add(pnlAlunos, 0, 0);
        paineis.Controls.Add(pnlProfessores, 1, 0);

        pnlAlunos.Limpar();
        pnlProfessores.Limpar();

        Estilo.Empilhar(Conteudo,
            Estilo.Titulo("MATRÍCULAS E VÍNCULOS"),
            Estilo.Subtitulo("Disciplina selecionada"),
            cmbDisciplina,
            paineis,
            lblStatus);
    }

    private void ConectarEventos()
    {
        Load += async (_, _) => await CarregarDisciplinasAsync();

        cmbDisciplina.SelectedIndexChanged += async (_, _) =>
        {
            if (!_carregando)
                await RecarregarAsync();
        };

        pnlAlunos.Incluir.Click += async (_, _) => await IncluirAlunoAsync();
        pnlAlunos.Remover.Click += async (_, _) => await RemoverAlunoAsync();
        pnlProfessores.Incluir.Click += async (_, _) => await IncluirProfessorAsync();
        pnlProfessores.Remover.Click += async (_, _) => await RemoverProfessorAsync();
    }

    private async Task CarregarDisciplinasAsync()
    {
        try
        {
            var itens = await _disciplinaData.ListarItensAsync();

            _carregando = true;
            cmbDisciplina.DataSource = itens;
            cmbDisciplina.SelectedIndex = itens.Count > 0 ? 0 : -1;
            _carregando = false;

            if (itens.Count == 0)
                Aviso("Cadastre ao menos uma disciplina antes de gerenciar matrículas e vínculos.");

            await RecarregarAsync();
        }
        catch (Exception)
        {
            _carregando = false;
            Erro("Não foi possível carregar as disciplinas do banco de dados.");
        }
    }

    private async Task RecarregarAsync()
    {
        if (cmbDisciplina.SelectedItem is not ItemLista disciplina)
        {
            pnlAlunos.Limpar();
            pnlProfessores.Limpar();
            return;
        }

        try
        {
            var alunosMatriculados = await _dados.AlunosMatriculadosAsync(disciplina.Id);
            var alunosDisponiveis = await _dados.AlunosDisponiveisAsync(disciplina.Id);
            var professoresVinculados = await _dados.ProfessoresVinculadosAsync(disciplina.Id);
            var professoresDisponiveis = await _dados.ProfessoresDisponiveisAsync(disciplina.Id);

            pnlAlunos.Carregar(alunosDisponiveis, alunosMatriculados);
            pnlProfessores.Carregar(professoresDisponiveis, professoresVinculados);
        }
        catch (Exception)
        {
            Erro("Não foi possível carregar os dados da disciplina.");
        }
    }

    private async Task ExecutarAsync(Func<Task> operacao, string sucesso, string duplicado)
    {
        try
        {
            await operacao();
            lblStatus.Text = sucesso;
        }
        catch (MySqlException ex) when (ex.Number == 1062)
        {
            Aviso(duplicado);
        }
        catch (MySqlException ex) when (ex.Number == 1452)
        {
            Aviso("O registro selecionado não existe mais. As listas serão atualizadas.");
        }
        catch (Exception)
        {
            Erro("Não foi possível concluir a operação.");
        }

        await RecarregarAsync();
    }

    private async Task IncluirAlunoAsync()
    {
        if (cmbDisciplina.SelectedItem is not ItemLista disc)
        {
            Aviso("Selecione uma disciplina.");
            return;
        }

        if (pnlAlunos.Selecao.SelectedItem is not ItemLista aluno)
        {
            Aviso("Selecione um aluno da lista para matricular.");
            return;
        }

        await ExecutarAsync(
            () => _dados.MatricularAsync(aluno.Id, disc.Id),
            $"Aluno {aluno.Texto} matriculado em {disc.Texto}.",
            "Este aluno já está matriculado nesta disciplina.");
    }

    private async Task RemoverAlunoAsync()
    {
        if (cmbDisciplina.SelectedItem is not ItemLista disc)
        {
            Aviso("Selecione uma disciplina.");
            return;
        }

        if (pnlAlunos.Lista.SelectedItem is not ItemLista aluno)
        {
            Aviso("Selecione na lista o aluno que deseja remover.");
            return;
        }

        if (!Confirmar($"Remover {aluno.Texto} da disciplina {disc.Texto}?"))
            return;

        await ExecutarAsync(
            () => _dados.DesmatricularAsync(aluno.Id, disc.Id),
            $"Aluno {aluno.Texto} removido de {disc.Texto}.",
            "");
    }

    private async Task IncluirProfessorAsync()
    {
        if (cmbDisciplina.SelectedItem is not ItemLista disc)
        {
            Aviso("Selecione uma disciplina.");
            return;
        }

        if (pnlProfessores.Selecao.SelectedItem is not ItemLista professor)
        {
            Aviso("Selecione um professor da lista para vincular.");
            return;
        }

        await ExecutarAsync(
            () => _dados.VincularAsync(professor.Id, disc.Id),
            $"Professor {professor.Texto} vinculado a {disc.Texto}.",
            "Este professor já está vinculado a esta disciplina.");
    }

    private async Task RemoverProfessorAsync()
    {
        if (cmbDisciplina.SelectedItem is not ItemLista disc)
        {
            Aviso("Selecione uma disciplina.");
            return;
        }

        if (pnlProfessores.Lista.SelectedItem is not ItemLista professor)
        {
            Aviso("Selecione na lista o professor que deseja remover.");
            return;
        }

        if (!Confirmar($"Remover {professor.Texto} da disciplina {disc.Texto}?"))
            return;

        await ExecutarAsync(
            () => _dados.DesvincularAsync(professor.Id, disc.Id),
            $"Professor {professor.Texto} removido de {disc.Texto}.",
            "");
    }
}
