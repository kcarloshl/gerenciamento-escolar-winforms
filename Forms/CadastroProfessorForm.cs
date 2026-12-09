using GerenciamentoEscolar.Data;
using GerenciamentoEscolar.Models;
using MySqlConnector;

namespace GerenciamentoEscolar.Forms;

public class CadastroProfessorForm : FormBase
{
    private readonly ProfessorData _professorData = new();
    private int _idSelecionado;
    private bool _carregando;

    private readonly TextBox txtIdentificacao = new() { MaxLength = 30, TabIndex = 0 };
    private readonly TextBox txtNome = new() { MaxLength = 120, TabIndex = 1 };
    private readonly TextBox txtEmail = new() { MaxLength = 150, TabIndex = 2 };
    private readonly TextBox txtArea = new() { MaxLength = 100, TabIndex = 3 };

    private readonly Button btnNovo = Estilo.Botao("Novo");
    private readonly Button btnSalvar = Estilo.Botao("Salvar", Estilo.Verde);
    private readonly Button btnExcluir = Estilo.Botao("Excluir", Estilo.Vermelho);

    private readonly TextBox txtBusca = new()
    {
        PlaceholderText = "Buscar por identificação, nome, e-mail ou área...",
        Margin = new Padding(0, 0, 0, 6)
    };

    private readonly DataGridView dgvProfessores = new();

    private readonly Label lblStatus = new()
    {
        Text = "Novo professor.",
        AutoSize = true,
        ForeColor = Color.DimGray
    };

    private readonly System.Windows.Forms.Timer timerBusca = new() { Interval = 350 };

    public CadastroProfessorForm() : base("Professores", Tela.Professores)
    {
        MontarTela();
        ConectarEventos();
    }

    private void MontarTela()
    {
        Estilo.Grade(dgvProfessores);
        dgvProfessores.AutoGenerateColumns = false;
        dgvProfessores.Columns.AddRange(
            Estilo.Coluna("ID funcional", nameof(Professor.IdentificacaoFuncional)),
            Estilo.Coluna("Professor", nameof(Professor.Nome)),
            Estilo.Coluna("Área", nameof(Professor.AreaAtuacao)),
            Estilo.Coluna("E-mail", nameof(Professor.Email)));

        var campos = Estilo.GradeCampos(
            ("Nome:", txtNome),
            ("Identificação funcional:", txtIdentificacao),
            ("E-mail:", txtEmail),
            ("Área de atuação:", txtArea));

        Estilo.Empilhar(Conteudo,
            Estilo.Titulo("CADASTRO DE PROFESSORES"),
            campos,
            Estilo.Botoes(btnNovo, btnSalvar, btnExcluir),
            Estilo.Subtitulo("Registros cadastrados"),
            txtBusca,
            dgvProfessores,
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
        dgvProfessores.SelectionChanged += DgvProfessores_SelectionChanged;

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
            var lista = await _professorData.ListarAsync(txtBusca.Text.Trim());

            _carregando = true;
            dgvProfessores.DataSource = lista;
            dgvProfessores.ClearSelection();
            dgvProfessores.CurrentCell = null;
        }
        catch (Exception)
        {
            Erro("Não foi possível carregar os professores do banco de dados.");
        }
        finally
        {
            _carregando = false;
        }
    }

    private void DgvProfessores_SelectionChanged(object? sender, EventArgs e)
    {
        if (_carregando)
            return;

        if (dgvProfessores.CurrentRow?.DataBoundItem is Professor p)
        {
            _idSelecionado = p.IdProfessor;

            txtIdentificacao.Text = p.IdentificacaoFuncional;
            txtNome.Text = p.Nome;
            txtEmail.Text = p.Email;
            txtArea.Text = p.AreaAtuacao;

            lblStatus.Text = $"Editando o professor {p.Nome}.";
        }
    }

    private void LimparCampos()
    {
        _idSelecionado = 0;

        txtIdentificacao.Clear();
        txtNome.Clear();
        txtEmail.Clear();
        txtArea.Clear();

        _carregando = true;
        dgvProfessores.ClearSelection();
        dgvProfessores.CurrentCell = null;
        _carregando = false;

        lblStatus.Text = "Novo professor.";

        txtNome.Focus();
    }

    private async void BtnSalvar_Click(object? sender, EventArgs e)
    {
        if (!ValidarCampos())
            return;

        var professor = new Professor
        {
            IdProfessor = _idSelecionado,
            IdentificacaoFuncional = txtIdentificacao.Text.Trim(),
            Nome = txtNome.Text.Trim(),
            Email = txtEmail.Text.Trim(),
            AreaAtuacao = txtArea.Text.Trim()
        };

        bool novo = _idSelecionado == 0;

        try
        {
            if (novo)
                await _professorData.CadastrarAsync(professor);
            else
                await _professorData.AtualizarAsync(professor);

            Info(novo ? "Professor cadastrado com sucesso!" : "Professor atualizado com sucesso!");

            LimparCampos();
            await CarregarAsync();
        }
        catch (MySqlException ex) when (ex.Number == 1062)
        {
            Aviso("Essa identificação funcional já está cadastrada.");
            txtIdentificacao.Focus();
        }
        catch (Exception)
        {
            Erro("Ocorreu um erro ao salvar o professor.");
        }
    }

    private async void BtnExcluir_Click(object? sender, EventArgs e)
    {
        if (_idSelecionado == 0)
        {
            Aviso("Selecione um professor na lista para excluir.");
            return;
        }

        const string msgVinculo =
            "Este professor está vinculado a uma ou mais disciplinas.\n" +
            "Remova os vínculos na tela \"Matrículas e vínculos\" antes de excluí-lo.";

        try
        {
            if (await _professorData.PossuiVinculosAsync(_idSelecionado))
            {
                Aviso(msgVinculo);
                return;
            }

            if (!Confirmar($"Deseja excluir o professor \"{txtNome.Text}\"?"))
                return;

            await _professorData.ExcluirAsync(_idSelecionado);

            Info("Professor excluído com sucesso!");

            LimparCampos();
            await CarregarAsync();
        }
        catch (MySqlException ex) when (ex.Number == 1451)
        {
            Aviso(msgVinculo);
        }
        catch (Exception)
        {
            Erro("Ocorreu um erro ao excluir o professor.");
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

        if (string.IsNullOrWhiteSpace(txtNome.Text))
            Invalido("Nome é obrigatório.", txtNome);

        if (string.IsNullOrWhiteSpace(txtIdentificacao.Text))
            Invalido("Identificação funcional é obrigatória.", txtIdentificacao);

        if (string.IsNullOrWhiteSpace(txtEmail.Text))
            Invalido("E-mail é obrigatório.", txtEmail);
        else if (!Validacao.EmailValido(txtEmail.Text))
            Invalido("E-mail inválido (exemplo: nome@dominio.com).", txtEmail);

        if (string.IsNullOrWhiteSpace(txtArea.Text))
            Invalido("Área de atuação é obrigatória.", txtArea);

        if (erros.Count == 0)
            return true;

        AvisarInvalidos(erros);
        primeiro?.Focus();
        return false;
    }
}
