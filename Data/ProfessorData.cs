using MySqlConnector;
using GerenciamentoEscolar.Models;

namespace GerenciamentoEscolar.Data;

public class ProfessorData
{
    private readonly Conexao conexaoBD = new Conexao();

    public async Task<List<Professor>> ListarAsync(string filtro = "")
    {
        string sql = @"SELECT IdProfessor, IdentificacaoFuncional, Nome, Email, AreaAtuacao
                       FROM Professor
                       WHERE @Filtro = ''
                          OR IdentificacaoFuncional LIKE @Like
                          OR Nome LIKE @Like
                          OR Email LIKE @Like
                          OR AreaAtuacao LIKE @Like
                       ORDER BY Nome";

        var lista = new List<Professor>();

        using var conexao = conexaoBD.ObterConexao();
        await conexao.OpenAsync();

        using var comando = new MySqlCommand(sql, conexao);
        comando.Parameters.Add("@Filtro", MySqlDbType.VarChar).Value = filtro;
        comando.Parameters.Add("@Like", MySqlDbType.VarChar).Value = $"%{filtro}%";

        using var reader = await comando.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            lista.Add(new Professor
            {
                IdProfessor = reader.GetInt32("IdProfessor"),
                IdentificacaoFuncional = reader.GetString("IdentificacaoFuncional"),
                Nome = reader.GetString("Nome"),
                Email = reader.GetString("Email"),
                AreaAtuacao = reader.GetString("AreaAtuacao")
            });
        }

        return lista;
    }

    public async Task CadastrarAsync(Professor professor)
    {
        string sql = @"INSERT INTO Professor
                       (IdentificacaoFuncional, Nome, Email, AreaAtuacao)
                       VALUES
                       (@IdentificacaoFuncional, @Nome, @Email, @AreaAtuacao)";

        using var conexao = conexaoBD.ObterConexao();
        await conexao.OpenAsync();

        using var comando = new MySqlCommand(sql, conexao);
        PreencherParametros(comando, professor);

        await comando.ExecuteNonQueryAsync();
    }

    public async Task AtualizarAsync(Professor professor)
    {
        string sql = @"UPDATE Professor
                       SET IdentificacaoFuncional = @IdentificacaoFuncional,
                           Nome = @Nome,
                           Email = @Email,
                           AreaAtuacao = @AreaAtuacao
                       WHERE IdProfessor = @IdProfessor";

        using var conexao = conexaoBD.ObterConexao();
        await conexao.OpenAsync();

        using var comando = new MySqlCommand(sql, conexao);
        PreencherParametros(comando, professor);
        comando.Parameters.Add("@IdProfessor", MySqlDbType.Int32).Value = professor.IdProfessor;

        await comando.ExecuteNonQueryAsync();
    }

    public async Task ExcluirAsync(int idProfessor)
    {
        using var conexao = conexaoBD.ObterConexao();
        await conexao.OpenAsync();

        using var comando = new MySqlCommand(
            "DELETE FROM Professor WHERE IdProfessor = @IdProfessor", conexao);
        comando.Parameters.Add("@IdProfessor", MySqlDbType.Int32).Value = idProfessor;

        await comando.ExecuteNonQueryAsync();
    }

    public async Task<bool> PossuiVinculosAsync(int idProfessor)
    {
        using var conexao = conexaoBD.ObterConexao();
        await conexao.OpenAsync();

        using var comando = new MySqlCommand(
            "SELECT COUNT(*) FROM VinculoProfessor WHERE IdProfessor = @IdProfessor", conexao);
        comando.Parameters.Add("@IdProfessor", MySqlDbType.Int32).Value = idProfessor;

        return Convert.ToInt32(await comando.ExecuteScalarAsync()) > 0;
    }

    private static void PreencherParametros(MySqlCommand comando, Professor professor)
    {
        comando.Parameters.Add("@IdentificacaoFuncional", MySqlDbType.VarChar).Value = professor.IdentificacaoFuncional;
        comando.Parameters.Add("@Nome", MySqlDbType.VarChar).Value = professor.Nome;
        comando.Parameters.Add("@Email", MySqlDbType.VarChar).Value = professor.Email;
        comando.Parameters.Add("@AreaAtuacao", MySqlDbType.VarChar).Value = professor.AreaAtuacao;
    }
}
