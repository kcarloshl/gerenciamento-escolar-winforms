using GerenciamentoEscolar.Models;

namespace GerenciamentoEscolar.Forms;

public partial class CadastroAlunoForm
{
    private readonly TextBox txtMatricula = new() { MaxLength = 20, TabIndex = 0 };

    private readonly TextBox txtNome = new() { MaxLength = 120, TabIndex = 1 };

    private readonly DateTimePicker dtpDataNascimento = new()
    {
        Format = DateTimePickerFormat.Custom,
        CustomFormat = "dd/MM/yyyy",
        TabIndex = 2
    };

    private readonly TextBox txtEmail = new() { MaxLength = 150, TabIndex = 3 };

    private readonly Button btnNovo = Estilo.Botao("Novo");
    private readonly Button btnSalvar = Estilo.Botao("Salvar", Estilo.Verde);
    private readonly Button btnExcluir = Estilo.Botao("Excluir", Estilo.Vermelho);

    private readonly TextBox txtBusca = new()
    {
        PlaceholderText = "Buscar por matrícula, nome ou e-mail...",
        Margin = new Padding(0, 0, 0, 6)
    };

    private readonly DataGridView dgvAlunos = new();

    private readonly Label lblStatus = new()
    {
        Text = "Novo aluno.",
        AutoSize = true,
        ForeColor = Color.DimGray
    };

    private readonly System.Windows.Forms.Timer timerBusca = new() { Interval = 350 };

    private void MontarTela()
    {
        Estilo.Grade(dgvAlunos);
        dgvAlunos.AutoGenerateColumns = false;
        dgvAlunos.Columns.AddRange(
            Estilo.Coluna("Matrícula", nameof(Aluno.Matricula)),
            Estilo.Coluna("Aluno", nameof(Aluno.Nome)),
            Estilo.Coluna("Nascimento", nameof(Aluno.DataNascimento), "dd/MM/yyyy"),
            Estilo.Coluna("E-mail", nameof(Aluno.Email)));

        var campos = Estilo.GradeCampos(
            ("Matrícula:", txtMatricula),
            ("Nome:", txtNome),
            ("Data de nascimento:", dtpDataNascimento),
            ("E-mail:", txtEmail));

        Estilo.Empilhar(Conteudo,
            Estilo.Titulo("CADASTRO DE ALUNOS"),
            campos,
            Estilo.Botoes(btnNovo, btnSalvar, btnExcluir),
            Estilo.Subtitulo("Registros cadastrados"),
            txtBusca,
            dgvAlunos,
            lblStatus);
    }
}
