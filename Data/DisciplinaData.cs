using MySqlConnector;
using GerenciamentoEscolar.Models;

namespace GerenciamentoEscolar.Data;

public class DisciplinaData
{
    private readonly Conexao conexaoBD = new Conexao();

    public async Task<List<Disciplina>> ListarAsync(string filtro = "")
    {
        string sql = @"SELECT IdDisciplina, Codigo, Nome, CargaHoraria
                       FROM Disciplina
                       WHERE @Filtro = ''
                          OR Codigo LIKE @Like
                          OR Nome LIKE @Like
                       ORDER BY Codigo";

        var lista = new List<Disciplina>();

        using var conexao = conexaoBD.ObterConexao();
        await conexao.OpenAsync();

        using var comando = new MySqlCommand(sql, conexao);
        comando.Parameters.Add("@Filtro", MySqlDbType.VarChar).Value = filtro;
        comando.Parameters.Add("@Like", MySqlDbType.VarChar).Value = $"%{filtro}%";

        using var reader = await comando.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            lista.Add(new Disciplina
            {
                IdDisciplina = reader.GetInt32("IdDisciplina"),
                Codigo = reader.GetString("Codigo"),
                Nome = reader.GetString("Nome"),
                CargaHoraria = reader.GetInt32("CargaHoraria")
            });
        }

        return lista;
    }

    /// <summary>Lista no formato "CODIGO - Nome", para ComboBox.</summary>
    public async Task<List<ItemLista>> ListarItensAsync()
    {
        var itens = new List<ItemLista>();

        using var conexao = conexaoBD.ObterConexao();
        await conexao.OpenAsync();

        using var comando = new MySqlCommand(
            "SELECT IdDisciplina, CONCAT(Codigo, ' - ', Nome) FROM Disciplina ORDER BY Codigo", conexao);

        using var reader = await comando.ExecuteReaderAsync();

        while (await reader.ReadAsync())
            itens.Add(new ItemLista(reader.GetInt32(0), reader.GetString(1)));

        return itens;
    }

    public async Task CadastrarAsync(Disciplina disciplina)
    {
        string sql = @"INSERT INTO Disciplina (Codigo, Nome, CargaHoraria)
                       VALUES (@Codigo, @Nome, @CargaHoraria)";

        using var conexao = conexaoBD.ObterConexao();
        await conexao.OpenAsync();

        using var comando = new MySqlCommand(sql, conexao);
        PreencherParametros(comando, disciplina);

        await comando.ExecuteNonQueryAsync();
    }

    public async Task AtualizarAsync(Disciplina disciplina)
    {
        string sql = @"UPDATE Disciplina
                       SET Codigo = @Codigo,
                           Nome = @Nome,
                           CargaHoraria = @CargaHoraria
                       WHERE IdDisciplina = @IdDisciplina";

        using var conexao = conexaoBD.ObterConexao();
        await conexao.OpenAsync();

        using var comando = new MySqlCommand(sql, conexao);
        PreencherParametros(comando, disciplina);
        comando.Parameters.Add("@IdDisciplina", MySqlDbType.Int32).Value = disciplina.IdDisciplina;

        await comando.ExecuteNonQueryAsync();
    }

    public async Task ExcluirAsync(int idDisciplina)
    {
        using var conexao = conexaoBD.ObterConexao();
        await conexao.OpenAsync();

        using var comando = new MySqlCommand(
            "DELETE FROM Disciplina WHERE IdDisciplina = @IdDisciplina", conexao);
        comando.Parameters.Add("@IdDisciplina", MySqlDbType.Int32).Value = idDisciplina;

        await comando.ExecuteNonQueryAsync();
    }

    /// <summary>Verdadeiro se há alunos matriculados ou professores vinculados.</summary>
    public async Task<bool> PossuiVinculosAsync(int idDisciplina)
    {
        string sql = @"SELECT
                         (SELECT COUNT(*) FROM MatriculaAluno WHERE IdDisciplina = @IdDisciplina) +
                         (SELECT COUNT(*) FROM VinculoProfessor WHERE IdDisciplina = @IdDisciplina)";

        using var conexao = conexaoBD.ObterConexao();
        await conexao.OpenAsync();

        using var comando = new MySqlCommand(sql, conexao);
        comando.Parameters.Add("@IdDisciplina", MySqlDbType.Int32).Value = idDisciplina;

        return Convert.ToInt32(await comando.ExecuteScalarAsync()) > 0;
    }

    private static void PreencherParametros(MySqlCommand comando, Disciplina disciplina)
    {
        comando.Parameters.Add("@Codigo", MySqlDbType.VarChar).Value = disciplina.Codigo;
        comando.Parameters.Add("@Nome", MySqlDbType.VarChar).Value = disciplina.Nome;
        comando.Parameters.Add("@CargaHoraria", MySqlDbType.Int32).Value = disciplina.CargaHoraria;
    }
}
