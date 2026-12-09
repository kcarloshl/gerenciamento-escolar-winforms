using System.Data;
using MySqlConnector;

namespace GerenciamentoEscolar.Data;

public class RelatorioData
{
    private readonly Conexao conexaoBD = new Conexao();

    private const string SqlAlunosPorDisciplina = @"
        SELECT CONCAT(d.Codigo, ' - ', d.Nome) AS `Disciplina`,
               a.Matricula AS `Matrícula`,
               a.Nome AS `Aluno`,
               a.Email AS `E-mail`
        FROM MatriculaAluno m
        JOIN Aluno a ON a.IdAluno = m.IdAluno
        JOIN Disciplina d ON d.IdDisciplina = m.IdDisciplina
        WHERE (@IdDisciplina = 0 OR d.IdDisciplina = @IdDisciplina)
        ORDER BY d.Codigo, a.Nome";

    private const string SqlProfessoresPorDisciplina = @"
        SELECT CONCAT(d.Codigo, ' - ', d.Nome) AS `Disciplina`,
               p.IdentificacaoFuncional AS `ID funcional`,
               p.Nome AS `Professor`,
               p.AreaAtuacao AS `Área`,
               p.Email AS `E-mail`
        FROM VinculoProfessor v
        JOIN Professor p ON p.IdProfessor = v.IdProfessor
        JOIN Disciplina d ON d.IdDisciplina = v.IdDisciplina
        WHERE (@IdDisciplina = 0 OR d.IdDisciplina = @IdDisciplina)
        ORDER BY d.Codigo, p.Nome";

    private const string SqlResumoDisciplinas = @"
        SELECT d.Codigo AS `Código`,
               d.Nome AS `Disciplina`,
               d.CargaHoraria AS `Carga horária (h)`,
               (SELECT COUNT(*) FROM MatriculaAluno m WHERE m.IdDisciplina = d.IdDisciplina) AS `Alunos`,
               (SELECT COUNT(*) FROM VinculoProfessor v WHERE v.IdDisciplina = d.IdDisciplina) AS `Professores`
        FROM Disciplina d
        WHERE (@IdDisciplina = 0 OR d.IdDisciplina = @IdDisciplina)
        ORDER BY d.Codigo";

    /// <param name="tipo">0 = alunos por disciplina; 1 = professores por disciplina; 2 = resumo das disciplinas.</param>
    /// <param name="idDisciplina">0 = todas as disciplinas.</param>
    public async Task<DataTable> GerarAsync(int tipo, int idDisciplina)
    {
        string sql = tipo switch
        {
            0 => SqlAlunosPorDisciplina,
            1 => SqlProfessoresPorDisciplina,
            _ => SqlResumoDisciplinas
        };

        using var conexao = conexaoBD.ObterConexao();
        await conexao.OpenAsync();

        using var comando = new MySqlCommand(sql, conexao);
        comando.Parameters.Add("@IdDisciplina", MySqlDbType.Int32).Value = idDisciplina;

        using var reader = await comando.ExecuteReaderAsync();

        var tabela = new DataTable();
        tabela.Load(reader);

        return tabela;
    }

    public async Task<(int Alunos, int Professores, int Disciplinas)> ObterTotaisAsync()
    {
        string sql = @"SELECT (SELECT COUNT(*) FROM Aluno),
                              (SELECT COUNT(*) FROM Professor),
                              (SELECT COUNT(*) FROM Disciplina)";

        using var conexao = conexaoBD.ObterConexao();
        await conexao.OpenAsync();

        using var comando = new MySqlCommand(sql, conexao);
        using var reader = await comando.ExecuteReaderAsync();

        await reader.ReadAsync();

        return (Convert.ToInt32(reader.GetValue(0)),
                Convert.ToInt32(reader.GetValue(1)),
                Convert.ToInt32(reader.GetValue(2)));
    }
}
