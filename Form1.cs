using System.Data;
using System.Data.SqlClient;
namespace Banco_de_dados_local_manualmente
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void AdicionarTabela(object sender, EventArgs e)
        {
            string stringDeConexao = "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=C:\\Users\\victo\\Downloads\\TesteBanco-de-dados-Local-main\\Banco-de-dados-Local-main\\DatabaseFatec.mdf;Integrated Security=True";
            string stringDoComando = "CREATE TABLE Departamento (Id int, Nome_dep nchar(50), Bloco int)";
            SqlConnection con = null;

            try
            {
                con = new SqlConnection(stringDeConexao);
                SqlCommand sqlCommand = new SqlCommand(stringDoComando, con);
                con.Open();
                sqlCommand.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "EXCEÇAO", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            finally
            {
                if (con != null)
                {
                    con.Close();
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }
    }
}