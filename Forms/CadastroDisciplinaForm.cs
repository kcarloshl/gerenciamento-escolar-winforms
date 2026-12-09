using GerenciamentoEscolar.Data;
using GerenciamentoEscolar.Models;
using MySqlConnector;

namespace GerenciamentoEscolar.Forms;

public class CadastroDisciplinaForm : FormBase
{
    private readonly DisciplinaData _disciplinaData = new();
    private int _idSelecionado;
    private bool _carregando;

    private readonly TextBox txtCodigo = new() { MaxLength = 20, TabIndex = 0 };
    private readonly TextBox txtNome = new() { MaxLength = 120, TabIndex = 1 };
    private readonly TextBox txtCarga = new() { MaxLength = 6, TabIndex = 2 };

    private readonly Button btnNovo = Estilo.Botao("Novo");
    private readonly Button btnSalvar = Estilo.Botao("Salvar", Estilo.Verde);
    private readonly Button btnExcluir = Estilo.Botao("Excluir", Estilo.Vermelho);

    private readonly TextBox txtBusca = new()
    {
        PlaceholderText = "Buscar por código ou nome...",
        Margin = new Padding(0, 0, 0, 6)
    };

    private readonly DataGridView dgvDisciplinas = new();

    private readonly Label lblStatus = new()
    {
        Text = "Nova disciplina.",
        AutoSize = true,
        ForeColor = Color.DimGray
    };

    private readonly System.Windows.Forms.Timer timerBusca = new() { Interval = 350 };

    public CadastroDisciplinaForm() : base("Disciplinas", Tela.Disciplinas)
    {
        MontarTela();
        ConectarEventos();
    }

    private void MontarTela()
    {
        Estilo.Grade(dgvDisciplinas);
        dgvDisciplinas.AutoGenerateColumns = false;
        dgvDisciplinas.Columns.AddRange(
            Estilo.Coluna("Código", nameof(Disciplina.Codigo)),
            Estilo.Coluna("Disciplina", nameof(Disciplina.Nome)),
            Estilo.Coluna("Carga horária", nameof(Disciplina.CargaHoraria), "0 \"h\""));

        var campos = Estilo.GradeCampos(
            ("Código:", txtCodigo),
            ("Nome:", txtNome),
            ("Carga horária (h):", txtCarga));

        Estilo.Empilhar(Conteudo,
            Estilo.Titulo("CADASTRO DE DISCIPLINAS"),
            campos,
            Estilo.Botoes(btnNovo, btnSalvar, btnExcluir),
            Estilo.Subtitulo("Registros cadastrados"),
            txtBusca,
            dgvDisciplinas,
            lblStatus);
    }

    private void ConectarEventos()
    {
        Load += async (_, _) =>
        {
            LimparCampos();
            await CarregarAsync();
        };

        btnNovo.Click += (_, _) => LimparCampos();
        btnSalvar.Click += BtnSalvar_Click;
        btnExcluir.Click += BtnExcluir_Click;
        dgvDisciplinas.SelectionChanged += DgvDisciplinas_SelectionChanged;

        txtBusca.TextChanged += (_, _) =>
        {
            timerBusca.Stop();
            timerBusca.Start();
        };

        timerBusca.Tick += async (_, _) =>
        {
            timerBusca.Stop();
            await CarregarAsync();
        };
    }

    private async Task CarregarAsync()
    {
        try
        {
            var lista = await _disciplinaData.ListarAsync(txtBusca.Text.Trim());

            _carregando = true;
            dgvDisciplinas.DataSource = lista;
            dgvDisciplinas.ClearSelection();
            dgvDisciplinas.CurrentCell = null;
        }
        catch (Exception)
        {
            Erro("Não foi possível carregar as disciplinas do banco de dados.");
        }
        finally
        {
            _carregando = false;
        }
    }

    private void DgvDisciplinas_SelectionChanged(object? sender, EventArgs e)
    {
        if (_carregando)
            return;

        if (dgvDisciplinas.CurrentRow?.DataBoundItem is Disciplina d)
        {
            _idSelecionado = d.IdDisciplina;

            txtCodigo.Text = d.Codigo;
            txtNome.Text = d.Nome;
            txtCarga.Text = d.CargaHoraria.ToString();

            lblStatus.Text = $"Editando a disciplina {d.Codigo}.";
        }
    }

    private void LimparCampos()
    {
        _idSelecionado = 0;

        txtCodigo.Clear();
        txtNome.Clear();
        txtCarga.Clear();

        _carregando = true;
        dgvDisciplinas.ClearSelection();
        dgvDisciplinas.CurrentCell = null;
        _carregando = false;

        lblStatus.Text = "Nova disciplina.";

        txtCodigo.Focus();
    }

    private async void BtnSalvar_Click(object? sender, EventArgs e)
    {
        if (!ValidarCampos())
            return;

        var disciplina = new Disciplina
        {
            IdDisciplina = _idSelecionado,
            Codigo = txtCodigo.Text.Trim(),
            Nome = txtNome.Text.Trim(),
            CargaHoraria = int.Parse(txtCarga.Text.Trim())
        };

        bool nova = _idSelecionado == 0;

        try
        {
            if (nova)
                await _disciplinaData.CadastrarAsync(disciplina);
            else
                await _disciplinaData.AtualizarAsync(disciplina);

            Info(nova ? "Disciplina cadastrada com sucesso!" : "Disciplina atualizada com sucesso!");

            LimparCampos();
            await CarregarAsync();
        }
        catch (MySqlException ex) when (ex.Number == 1062)
        {
            Aviso("Já existe uma disciplina com esse código.");
            txtCodigo.Focus();
        }
        catch (Exception)
        {
            Erro("Ocorreu um erro ao salvar a disciplina.");
        }
    }

    private async void BtnExcluir_Click(object? sender, EventArgs e)
    {
        if (_idSelecionado == 0)
        {
            Aviso("Selecione uma disciplina na lista para excluir.");
            return;
        }

        const string msgVinculo =
            "Esta disciplina possui alunos matriculados ou professores vinculados.\n" +
            "Remova-os na tela \"Matrículas e vínculos\" antes de excluí-la.";

        try
        {
            if (await _disciplinaData.PossuiVinculosAsync(_idSelecionado))
            {
                Aviso(msgVinculo);
                return;
            }

            if (!Confirmar($"Deseja excluir a disciplina \"{txtCodigo.Text}\"?"))
                return;

            await _disciplinaData.ExcluirAsync(_idSelecionado);

            Info("Disciplina excluída com sucesso!");

            LimparCampos();
            await CarregarAsync();
        }
        catch (MySqlException ex) when (ex.Number == 1451)
        {
            Aviso(msgVinculo);
        }
        catch (Exception)
        {
            Erro("Ocorreu um erro ao excluir a disciplina.");
        }
    }

    private bool ValidarCampos()
    {
        var erros = new List<string>();
        Control? primeiro = null;

        void Invalido(string mensagem, Control campo)
        {
            erros.Add(mensagem);
            primeiro ??= campo;
        }

        if (string.IsNullOrWhiteSpace(txtCodigo.Text))
            Invalido("Código é obrigatório.", txtCodigo);

        if (string.IsNullOrWhiteSpace(txtNome.Text))
            Invalido("Nome é obrigatório.", txtNome);

        if (string.IsNullOrWhiteSpace(txtCarga.Text))
            Invalido("Carga horária é obrigatória.", txtCarga);
        else if (!int.TryParse(txtCarga.Text.Trim(), out int carga))
            Invalido("Carga horária deve ser um número inteiro.", txtCarga);
        else if (carga < 0)
            Invalido("Carga horária não pode ser negativa.", txtCarga);

        if (erros.Count == 0)
            return true;

        AvisarInvalidos(erros);
        primeiro?.Focus();
        return false;
    }
}
