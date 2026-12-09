using MySqlConnector;
using GerenciamentoEscolar.Models;

namespace GerenciamentoEscolar.Data;

public class AlunoData
{
    private readonly Conexao conexaoBD = new Conexao();

    public async Task<List<Aluno>> ListarAsync(string filtro = "")
    {
        string sql = @"SELECT IdAluno, Matricula, Nome, DataNascimento, Email
                       FROM Aluno
                       WHERE @Filtro = ''
                          OR Matricula LIKE @Like
                          OR Nome LIKE @Like
                          OR Email LIKE @Like
                       ORDER BY Nome";

        var lista = new List<Aluno>();

        using var conexao = conexaoBD.ObterConexao();
        await conexao.OpenAsync();

        using var comando = new MySqlCommand(sql, conexao);
        comando.Parameters.Add("@Filtro", MySqlDbType.VarChar).Value = filtro;
        comando.Parameters.Add("@Like", MySqlDbType.VarChar).Value = $"%{filtro}%";

        using var reader = await comando.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            lista.Add(new Aluno
            {
                IdAluno = reader.GetInt32("IdAluno"),
                Matricula = reader.GetString("Matricula"),
                Nome = reader.GetString("Nome"),
                DataNascimento = reader.GetDateTime("DataNascimento"),
                Email = reader.GetString("Email")
            });
        }

        return lista;
    }

    public async Task CadastrarAsync(Aluno aluno)
    {
        string sql = @"INSERT INTO Aluno
                       (Matricula, Nome, DataNascimento, Email)
                       VALUES
                       (@Matricula, @Nome, @DataNascimento, @Email)";

        using var conexao = conexaoBD.ObterConexao();

        await conexao.OpenAsync();

        using var comando = new MySqlCommand(sql, conexao);

        comando.Parameters.Add("@Matricula", MySqlDbType.VarChar).Value = aluno.Matricula;
        comando.Parameters.Add("@Nome", MySqlDbType.VarChar).Value = aluno.Nome;
        comando.Parameters.Add("@DataNascimento", MySqlDbType.Date).Value = aluno.DataNascimento.Date;
        comando.Parameters.Add("@Email", MySqlDbType.VarChar).Value = aluno.Email;

        await comando.ExecuteNonQueryAsync();
    }

    public async Task AtualizarAsync(Aluno aluno)
    {
        string sql = @"UPDATE Aluno
                       SET Matricula = @Matricula,
                           Nome = @Nome,
                           DataNascimento = @DataNascimento,
                           Email = @Email
                       WHERE IdAluno = @IdAluno";

        using var conexao = conexaoBD.ObterConexao();
        await conexao.OpenAsync();

        using var comando = new MySqlCommand(sql, conexao);

        comando.Parameters.Add("@Matricula", MySqlDbType.VarChar).Value = aluno.Matricula;
        comando.Parameters.Add("@Nome", MySqlDbType.VarChar).Value = aluno.Nome;
        comando.Parameters.Add("@DataNascimento", MySqlDbType.Date).Value = aluno.DataNascimento.Date;
        comando.Parameters.Add("@Email", MySqlDbType.VarChar).Value = aluno.Email;
        comando.Parameters.Add("@IdAluno", MySqlDbType.Int32).Value = aluno.IdAluno;

        await comando.ExecuteNonQueryAsync();
    }

    public async Task ExcluirAsync(int idAluno)
    {
        using var conexao = conexaoBD.ObterConexao();
        await conexao.OpenAsync();

        using var comando = new MySqlCommand("DELETE FROM Aluno WHERE IdAluno = @IdAluno", conexao);
        comando.Parameters.Add("@IdAluno", MySqlDbType.Int32).Value = idAluno;

        await comando.ExecuteNonQueryAsync();
    }

    public async Task<bool> PossuiMatriculasAsync(int idAluno)
    {
        using var conexao = conexaoBD.ObterConexao();
        await conexao.OpenAsync();

        using var comando = new MySqlCommand(
            "SELECT COUNT(*) FROM MatriculaAluno WHERE IdAluno = @IdAluno", conexao);
        comando.Parameters.Add("@IdAluno", MySqlDbType.Int32).Value = idAluno;

        return Convert.ToInt32(await comando.ExecuteScalarAsync()) > 0;
    }
}
