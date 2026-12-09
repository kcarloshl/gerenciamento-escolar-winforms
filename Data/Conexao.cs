using MySqlConnector;
using System;

namespace GerenciamentoEscolar.Data;

public class Conexao
{
    private readonly string stringConexao =
        "Server=localhost;" +
        "Port=3306;" +
        "Database=GerenciamentoEscolar;" +
        "User ID=app_gerenciamento;" +
        "Password=escolarlocal;";

    public MySqlConnection ObterConexao()
    {
        return new MySqlConnection(stringConexao);
    }

    public bool TestarConexao()
    {
        try
        {
            using (var conexao = ObterConexao())
            {
                conexao.Open();
                return true;
            }
        }
        catch (Exception)
        {
            return false;
        }
    }
}
