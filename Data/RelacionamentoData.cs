using MySqlConnector;
using GerenciamentoEscolar.Models;

namespace GerenciamentoEscolar.Data;

/// <summary>Matrículas de alunos (MatriculaAluno) e vínculos de professores (VinculoProfessor).</summary>
public class RelacionamentoData
{
    private readonly Conexao conexaoBD = new Conexao();

    // ---------- Alunos ----------

    public Task<List<ItemLista>> AlunosMatriculadosAsync(int idDisciplina) => ConsultarAsync(
        @"SELECT a.IdAluno, CONCAT(a.Nome, ' - ', a.Matricula)
          FROM Aluno a
          JOIN MatriculaAluno m ON m.IdAluno = a.IdAluno
          WHERE m.IdDisciplina = @IdDisciplina
          ORDER BY a.Nome", idDisciplina);

    public Task<List<ItemLista>> AlunosDisponiveisAsync(int idDisciplina) => ConsultarAsync(
        @"SELECT a.IdAluno, CONCAT(a.Nome, ' - ', a.Matricula)
          FROM Aluno a
          WHERE NOT EXISTS (SELECT 1 FROM MatriculaAluno m
                            WHERE m.IdAluno = a.IdAluno AND m.IdDisciplina = @IdDisciplina)
          ORDER BY a.Nome", idDisciplina);

    public Task MatricularAsync(int idAluno, int idDisciplina) => ExecutarAsync(
        "INSERT INTO MatriculaAluno (IdAluno, IdDisciplina) VALUES (@IdPessoa, @IdDisciplina)",
        idAluno, idDisciplina);

    public Task DesmatricularAsync(int idAluno, int idDisciplina) => ExecutarAsync(
        "DELETE FROM MatriculaAluno WHERE IdAluno = @IdPessoa AND IdDisciplina = @IdDisciplina",
        idAluno, idDisciplina);

    // ---------- Professores ----------

    public Task<List<ItemLista>> ProfessoresVinculadosAsync(int idDisciplina) => ConsultarAsync(
        @"SELECT p.IdProfessor, CONCAT(p.Nome, ' - ', p.IdentificacaoFuncional)
          FROM Professor p
          JOIN VinculoProfessor v ON v.IdProfessor = p.IdProfessor
          WHERE v.IdDisciplina = @IdDisciplina
          ORDER BY p.Nome", idDisciplina);

    public Task<List<ItemLista>> ProfessoresDisponiveisAsync(int idDisciplina) => ConsultarAsync(
        @"SELECT p.IdProfessor, CONCAT(p.Nome, ' - ', p.IdentificacaoFuncional)
          FROM Professor p
          WHERE NOT EXISTS (SELECT 1 FROM VinculoProfessor v
                            WHERE v.IdProfessor = p.IdProfessor AND v.IdDisciplina = @IdDisciplina)
          ORDER BY p.Nome", idDisciplina);

    public Task VincularAsync(int idProfessor, int idDisciplina) => ExecutarAsync(
        "INSERT INTO VinculoProfessor (IdProfessor, IdDisciplina) VALUES (@IdPessoa, @IdDisciplina)",
        idProfessor, idDisciplina);

    public Task DesvincularAsync(int idProfessor, int idDisciplina) => ExecutarAsync(
        "DELETE FROM VinculoProfessor WHERE IdProfessor = @IdPessoa AND IdDisciplina = @IdDisciplina",
        idProfessor, idDisciplina);

    // ---------- Auxiliares ----------

    private async Task<List<ItemLista>> ConsultarAsync(string sql, int idDisciplina)
    {
        var itens = new List<ItemLista>();

        using var conexao = conexaoBD.ObterConexao();
        await conexao.OpenAsync();

        using var comando = new MySqlCommand(sql, conexao);
        comando.Parameters.Add("@IdDisciplina", MySqlDbType.Int32).Value = idDisciplina;

        using var reader = await comando.ExecuteReaderAsync();

        while (await reader.ReadAsync())
            itens.Add(new ItemLista(reader.GetInt32(0), reader.GetString(1)));

        return itens;
    }

    private async Task ExecutarAsync(string sql, int idPessoa, int idDisciplina)
    {
        using var conexao = conexaoBD.ObterConexao();
        await conexao.OpenAsync();

        using var comando = new MySqlCommand(sql, conexao);
        comando.Parameters.Add("@IdPessoa", MySqlDbType.Int32).Value = idPessoa;
        comando.Parameters.Add("@IdDisciplina", MySqlDbType.Int32).Value = idDisciplina;

        await comando.ExecuteNonQueryAsync();
    }
}
