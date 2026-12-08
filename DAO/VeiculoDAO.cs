using CRUDVEICULOS.Configs;
using CRUDVEICULOS.Model;
using MySql.Data.MySqlClient;

namespace CRUDVEICULOS.DAO
{
    public class VeiculoDAO
    {
        private readonly Conexao _conexao;

        public VeiculoDAO(Conexao conexao)
        {
            _conexao = conexao;
        }

        public List<Veiculo> ListarTodos()
        {
            var lista = new List<Veiculo>();

            using var conn = _conexao.GetConnection();
            using var comando = _conexao.CreateCommand("SELECT * FROM veiculo;", conn);
            using var leitor = (MySqlDataReader)comando.ExecuteReader();

            while (leitor.Read())
            {
                lista.Add(MapearVeiculo(leitor));
            }
            return lista;
        }

        public Veiculo? BuscarPorId(int id)
        {
            using var con = _conexao.GetConnection();

            const string sql = @"SELECT ID, Placa, Marca, Modelo, Ano, Cor,
                                        Combustivel, Quilometragem, Valor
                                 FROM veiculo
                                 WHERE ID = @id";

            using var comando = con.CreateCommand();
            comando.CommandText = sql;
            comando.Parameters.AddWithValue("@id", id);

            using var leitor = comando.ExecuteReader();

            if (!leitor.Read())
            {
                return null;
            }

            return MapearVeiculo(leitor);
        }

        public void Inserir(Veiculo veiculo)
        {
            using var con = _conexao.GetConnection();

            const string sql = @"INSERT INTO veiculo
                (Placa, Marca, Modelo, Ano, Cor, Combustivel, Quilometragem, Valor)
                VALUES
                (@placa, @marca, @modelo, @ano, @cor, @combustivel, @quilometragem, @valor)";

            using var comando = con.CreateCommand();
            comando.CommandText = sql;
            comando.Parameters.AddWithValue("@placa", veiculo.Placa);
            comando.Parameters.AddWithValue("@marca", veiculo.Marca);
            comando.Parameters.AddWithValue("@modelo", veiculo.Modelo);
            comando.Parameters.AddWithValue("@ano", veiculo.Ano!.Value);
            comando.Parameters.AddWithValue("@cor", veiculo.Cor);
            comando.Parameters.AddWithValue("@combustivel", veiculo.Combustivel);
            comando.Parameters.AddWithValue("@quilometragem", veiculo.Quilometragem!.Value);
            comando.Parameters.AddWithValue("@valor", veiculo.Valor!.Value);

            comando.ExecuteNonQuery();
        }

        public void Atualizar(Veiculo veiculo)
        {
            using var con = _conexao.GetConnection();

            const string sql = @"UPDATE veiculo
                                 SET Placa = @placa,
                                     Marca = @marca,
                                     Modelo = @modelo,
                                     Ano = @ano,
                                     Cor = @cor,
                                     Combustivel = @combustivel,
                                     Quilometragem = @quilometragem,
                                     Valor = @valor
                                 WHERE ID = @id";

            using var comando = con.CreateCommand();
            comando.CommandText = sql;
            comando.Parameters.AddWithValue("@placa", veiculo.Placa);
            comando.Parameters.AddWithValue("@marca", veiculo.Marca);
            comando.Parameters.AddWithValue("@modelo", veiculo.Modelo);
            comando.Parameters.AddWithValue("@ano", veiculo.Ano!.Value);
            comando.Parameters.AddWithValue("@cor", veiculo.Cor);
            comando.Parameters.AddWithValue("@combustivel", veiculo.Combustivel);
            comando.Parameters.AddWithValue("@quilometragem", veiculo.Quilometragem!.Value);
            comando.Parameters.AddWithValue("@valor", veiculo.Valor!.Value);
            comando.Parameters.AddWithValue("@id", veiculo.Id);

            comando.ExecuteNonQuery();
        }

        public void Excluir(int id)
        {
            using var con = _conexao.GetConnection();

            const string sql = "DELETE FROM veiculo WHERE ID = @id";

            using var comando = con.CreateCommand();
            comando.CommandText = sql;
            comando.Parameters.AddWithValue("@id", id);

            comando.ExecuteNonQuery();
        }

        private static Veiculo MapearVeiculo(MySqlDataReader leitor)
        {
            return new Veiculo
            {
                Id = leitor.GetInt32("ID"),
                Placa = DAOHelper.GetString(leitor, "Placa"),
                Marca = DAOHelper.GetString(leitor, "Marca"),
                Modelo = DAOHelper.GetString(leitor, "Modelo"),
                Ano = DAOHelper.GetInt32(leitor, "Ano"),
                Cor = DAOHelper.GetString(leitor, "Cor"),
                Combustivel = DAOHelper.GetString(leitor, "Combustivel"),
                Quilometragem = DAOHelper.GetInt32(leitor, "Quilometragem"),
                Valor = DAOHelper.GetDecimal(leitor, "Valor")
            };
        }
    }
}