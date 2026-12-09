namespace GerenciamentoEscolar.Forms;

public partial class InicioForm
{
    private readonly Label lblAlunos = Estilo.Numero();
    private readonly Label lblProfessores = Estilo.Numero();
    private readonly Label lblDisciplinas = Estilo.Numero();

    private readonly Label lblConexao = new()
    {
        Text = "Verificando conexão com o banco de dados...",
        AutoSize = true,
        ForeColor = Color.DimGray,
        Margin = new Padding(0, 16, 0, 0)
    };

    private void MontarTela()
    {
        var cartoes = new FlowLayoutPanel { AutoSize = true };
        cartoes.Controls.Add(Cartao("ALUNOS", lblAlunos));
        cartoes.Controls.Add(Cartao("PROFESSORES", lblProfessores));
        cartoes.Controls.Add(Cartao("DISCIPLINAS", lblDisciplinas));

        var atalhos = new FlowLayoutPanel { AutoSize = true };
        atalhos.Controls.Add(Atalho("Novo aluno", Tela.Alunos));
        atalhos.Controls.Add(Atalho("Novo professor", Tela.Professores));
        atalhos.Controls.Add(Atalho("Nova disciplina", Tela.Disciplinas));
        atalhos.Controls.Add(Atalho("Gerenciar matrículas", Tela.Matriculas));
        atalhos.Controls.Add(Atalho("Emitir relatório", Tela.Relatorios));

        Estilo.Empilhar(Conteudo,
            Estilo.Titulo("GERENCIAMENTO ESCOLAR"),
            Estilo.Subtitulo("Visão geral"),
            cartoes,
            Estilo.Subtitulo("Acesso rápido"),
            atalhos,
            lblConexao);
    }

    private static Panel Cartao(string titulo, Label valor)
    {
        var painel = new Panel
        {
            Size = new Size(180, 90),
            BackColor = Estilo.AzulClaro,
            Margin = new Padding(0, 0, 14, 10)
        };

        var rotulo = new Label
        {
            Text = titulo,
            AutoSize = true,
            ForeColor = Color.DimGray,
            Font = new Font("Segoe UI", 9),
            Location = new Point(12, 10)
        };

        valor.Location = new Point(12, 34);

        painel.Controls.Add(rotulo);
        painel.Controls.Add(valor);

        return painel;
    }

    private static Button Atalho(string texto, Tela destino)
    {
        var botao = Estilo.Botao(texto);
        botao.Margin = new Padding(0, 0, 10, 10);
        botao.Click += (_, _) => NavegacaoContext.Ir(destino);
        return botao;
    }
}
