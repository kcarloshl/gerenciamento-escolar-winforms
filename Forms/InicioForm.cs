using GerenciamentoEscolar.Data;

namespace GerenciamentoEscolar.Forms;

public partial class InicioForm : FormBase
{
    private readonly RelatorioData _relatorioData = new();

    public InicioForm() : base("Início", Tela.Inicio)
    {
        MontarTela();
        Load += async (_, _) => await VerificarBancoAsync();
    }

    private async Task VerificarBancoAsync()
    {
        bool conectado = await Task.Run(() => new Conexao().TestarConexao());

        if (!conectado)
        {
            lblConexao.ForeColor = Color.Firebrick;
            lblConexao.Text =
                "Não foi possível conectar ao banco de dados. Verifique se o MySQL está em execução, " +
                "se o script de criação foi executado e se a string de conexão (Data/Conexao.cs) está correta.";
            return;
        }

        lblConexao.ForeColor = Color.SeaGreen;
        lblConexao.Text = "Conexão com o banco de dados estabelecida.";

        try
        {
            var (alunos, professores, disciplinas) = await _relatorioData.ObterTotaisAsync();

            lblAlunos.Text = alunos.ToString();
            lblProfessores.Text = professores.ToString();
            lblDisciplinas.Text = disciplinas.ToString();
        }
        catch (Exception)
        {
            lblConexao.ForeColor = Color.Firebrick;
            lblConexao.Text = "Conectado, mas não foi possível ler os totais. Confira se as tabelas foram criadas.";
        }
    }
}
