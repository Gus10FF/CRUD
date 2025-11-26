using System.Data;
using System.Data.SqlClient;

namespace CRUD
{
    internal class banco
    {
        private string stringConexao = "Data Source=localhost; Initial Catalog=eletiva; User ID=Gus; password=123qwe; language=Portuguese;";

        private SqlConnection cn;

        private void conexao()
        {
            cn = new SqlConnection(stringConexao);
        }

        public SqlConnection abrirConexao()
        {
            try
            {

                conexao();
                cn.Open();

                return cn;
            }
            catch (Exception ex)
            {

                return null;
            }
        }

        public void fecharConexao()
        {
            try
            {
                if (cn != null && cn.State == ConnectionState.Open)
                    cn.Close();
            }
            catch (Exception ex)
            {
                return;
            }
        }

        public bool executarComando(string sql)
        {
            try
            {
                abrirConexao();

                SqlCommand command = new SqlCommand(sql, cn);
                command.ExecuteNonQuery();

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("ERRO!!!" + ex.Message);
                return false;
            }
            finally
            {
                fecharConexao();
            }

        }

        public DataTable executarConsulta(string sql)
        {
            try
            {
                abrirConexao();

                SqlCommand comand = new SqlCommand(sql, cn);
                SqlDataAdapter da = new SqlDataAdapter(comand);

                DataTable dt = new DataTable();
                da.Fill(dt);

                return dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao executar a consulta via SQL" + ex.Message);
                return null;
            }
            finally
            {
                fecharConexao();
            }
        }
    }
}

