using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;


namespace CRUD
{
    public partial class Form1 : Form
    {
        private SqlConnection cn;

        public Form1()
        {
            InitializeComponent();
        }

        public void CarregarLancamentos()
        {
            banco banco = new banco();

            string filtro = filtroTxb.Text;
            string sql;

            if (filtro == "Todos")
            {
                sql = "SELECT * FROM lancamentos";
            }
            else
            {
                sql = "SELECT * FROM lancamentos WHERE tipo = @tipo";
            }

            using (SqlConnection cn = banco.abrirConexao())
            using (SqlCommand cmd = new SqlCommand(sql, cn))
            {
                if (filtro != "Todos")
                    cmd.Parameters.AddWithValue("@tipo", filtro);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                tabela.DataSource = dt;
            }
        }

        private void btnLancar_Click(object sender, EventArgs e)
        {
            banco banco = new banco();

            string descricao = descricaoTxb.Text;
            string valor = valorTxb.Text;
            string dataLancamento = dataTxb.Value.ToString("yyyy-MM-dd");
            string tipo = tipoTxb.Text;

            string sql = $@"
                INSERT INTO lancamentos (descricao, valor, dataLancamento, tipo) VALUES (@descricao, @valor, @dataLancamento, @tipo)";

            using (SqlConnection cn = banco.abrirConexao())
            using (SqlCommand cmd = new SqlCommand(sql, cn))
            {
                cmd.Parameters.AddWithValue("@descricao", descricao);
                cmd.Parameters.AddWithValue("@valor", Convert.ToDecimal(valor));
                cmd.Parameters.AddWithValue("@dataLancamento", dataTxb.Value);
                cmd.Parameters.AddWithValue("@tipo", tipo);

                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Registro Salvo!");
            CarregarLancamentos();

        }

        private void btnExcluir_Click(object sender, EventArgs e)
        {
            if (idTxb.Text == "")
            {
                MessageBox.Show("Selecione o campo desejado.");
                return;
            }

            if (MessageBox.Show("Deseja mesmo excluir esse campo?",
                "Confirmar", MessageBoxButtons.YesNo) == DialogResult.No)
            {
                return;
            }

            string sql = $"DELETE FROM lancamentos WHERE idLancamento = {idTxb.Text}";

            banco banco = new banco();


            MessageBox.Show("Campo Excluido");
            CarregarLancamentos();

            idTxb.Text = "";
            valorTxb.Text = "";
            descricaoTxb.Text = "";
            tipoTxb.Text = "";

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            CarregarLancamentos();
            tabela.AllowUserToAddRows = false;

            filtroTxb.Items.Add("Todos");
            filtroTxb.Items.Add("Entrada");
            filtroTxb.Items.Add("Saída");
            filtroTxb.SelectedIndex = 0;
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (idTxb.Text == "")
            {
                MessageBox.Show("Selecione o campo desejado para alterar.");
                return;
            }

            string descricao = descricaoTxb.Text;
            string valor = valorTxb.Text;
            string tipo = tipoTxb.Text;

            string sql = @"
        UPDATE lancamentos SET
            descricao = @descricao,
            valor = @valor,
            dataLancamento = @data,
            tipo = @tipo
        WHERE idLancamento = @id";

            banco banco = new banco();

            using (SqlConnection cn = banco.abrirConexao())
            using (SqlCommand cmd = new SqlCommand(sql, cn))
            {
                cmd.Parameters.AddWithValue("@descricao", descricao);
                cmd.Parameters.AddWithValue("@valor", Convert.ToDecimal(valor));
                cmd.Parameters.AddWithValue("@data", dataTxb.Value);
                cmd.Parameters.AddWithValue("@tipo", tipo);
                cmd.Parameters.AddWithValue("@id", idTxb.Text);

                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Campo atualizado");
            CarregarLancamentos();

        }


        private void tabela_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = tabela.Rows[e.RowIndex];

                idTxb.Text = row.Cells["idLancamento"].Value.ToString();
                descricaoTxb.Text = row.Cells["descricao"].Value.ToString();
                valorTxb.Text = row.Cells["valor"].Value.ToString();

                if (DateTime.TryParse(row.Cells["dataLancamento"].Value?.ToString(), out DateTime data))
                {
                    dataTxb.Value = data;
                }
                else
                {
                    MessageBox.Show("Data inválida no banco.");
                }

                tipoTxb.Text = row.Cells["tipo"].Value.ToString();

            }
        }
    }
}