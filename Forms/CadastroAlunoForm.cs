using GerenciamentoEscolar.Data;
using GerenciamentoEscolar.Models;
using MySqlConnector;

namespace GerenciamentoEscolar.Forms;

public partial class CadastroAlunoForm : FormBase
{
    private readonly AlunoData _alunoData = new();
    private int _idSelecionado;
    private bool _carregando;

    public CadastroAlunoForm() : base("Alunos", Tela.Alunos)
    {
        MontarTela();
        ConectarEventos();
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
        dgvAlunos.SelectionChanged += DgvAlunos_SelectionChanged;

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
            var lista = await _alunoData.ListarAsync(txtBusca.Text.Trim());

            _carregando = true;
            dgvAlunos.DataSource = lista;
            dgvAlunos.ClearSelection();
            dgvAlunos.CurrentCell = null;
        }
        catch (Exception)
        {
            Erro("Não foi possível carregar os alunos do banco de dados.");
        }
        finally
        {
            _carregando = false;
        }
    }

    private void DgvAlunos_SelectionChanged(object? sender, EventArgs e)
    {
        if (_carregando)
            return;

        if (dgvAlunos.CurrentRow?.DataBoundItem is Aluno aluno)
            Preencher(aluno);
    }

    private void Preencher(Aluno aluno)
    {
        _idSelecionado = aluno.IdAluno;

        txtMatricula.Text = aluno.Matricula;
        txtNome.Text = aluno.Nome;
        dtpDataNascimento.Value = aluno.DataNascimento;
        txtEmail.Text = aluno.Email;

        lblStatus.Text = $"Editando o aluno {aluno.Nome}.";
    }

    private void LimparCampos()
    {
        _idSelecionado = 0;

        txtMatricula.Clear();
        txtNome.Clear();
        txtEmail.Clear();

        dtpDataNascimento.Value = DateTime.Today;

        _carregando = true;
        dgvAlunos.ClearSelection();
        dgvAlunos.CurrentCell = null;
        _carregando = false;

        lblStatus.Text = "Novo aluno.";

        txtMatricula.Focus();
    }

    private async void BtnSalvar_Click(object? sender, EventArgs e)
    {
        if (!ValidarCampos())
            return;

        var aluno = new Aluno
        {
            IdAluno = _idSelecionado,
            Matricula = txtMatricula.Text.Trim(),
            Nome = txtNome.Text.Trim(),
            DataNascimento = dtpDataNascimento.Value.Date,
            Email = txtEmail.Text.Trim()
        };

        bool novo = _idSelecionado == 0;

        try
        {
            if (novo)
                await _alunoData.CadastrarAsync(aluno);
            else
                await _alunoData.AtualizarAsync(aluno);

            Info(novo ? "Aluno cadastrado com sucesso!" : "Aluno atualizado com sucesso!");

            LimparCampos();
            await CarregarAsync();
        }
        catch (MySqlException ex) when (ex.Number == 1062)
        {
            Aviso("Essa matrícula já está cadastrada.");
            txtMatricula.Focus();
        }
        catch (Exception)
        {
            Erro("Ocorreu um erro ao salvar o aluno.");
        }
    }

    private async void BtnExcluir_Click(object? sender, EventArgs e)
    {
        if (_idSelecionado == 0)
        {
            Aviso("Selecione um aluno na lista para excluir.");
            return;
        }

        const string msgVinculo =
            "Este aluno está matriculado em uma ou mais disciplinas.\n" +
            "Remova as matrículas na tela \"Matrículas e vínculos\" antes de excluí-lo.";

        try
        {
            if (await _alunoData.PossuiMatriculasAsync(_idSelecionado))
            {
                Aviso(msgVinculo);
                return;
            }

            if (!Confirmar($"Deseja excluir o aluno \"{txtNome.Text}\"?"))
                return;

            await _alunoData.ExcluirAsync(_idSelecionado);

            Info("Aluno excluído com sucesso!");

            LimparCampos();
            await CarregarAsync();
        }
        catch (MySqlException ex) when (ex.Number == 1451)
        {
            Aviso(msgVinculo);
        }
        catch (Exception)
        {
            Erro("Ocorreu um erro ao excluir o aluno.");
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

        if (string.IsNullOrWhiteSpace(txtMatricula.Text))
            Invalido("Matrícula é obrigatória.", txtMatricula);

        if (string.IsNullOrWhiteSpace(txtNome.Text))
            Invalido("Nome é obrigatório.", txtNome);

        if (dtpDataNascimento.Value.Date > DateTime.Today)
            Invalido("Data de nascimento não pode ser futura.", dtpDataNascimento);

        if (string.IsNullOrWhiteSpace(txtEmail.Text))
            Invalido("E-mail é obrigatório.", txtEmail);
        else if (!Validacao.EmailValido(txtEmail.Text))
            Invalido("E-mail inválido (exemplo: nome@dominio.com).", txtEmail);

        if (erros.Count == 0)
            return true;

        AvisarInvalidos(erros);
        primeiro?.Focus();
        return false;
    }
}
