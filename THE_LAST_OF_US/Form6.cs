using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;



namespace THE_LAST_OF_US
{
    public partial class Form6 : Form
    {
        MySqlConnection conexao;
        MySqlCommand comando;
        MySqlDataAdapter da;
        MySqlDataReader dr;
        string strSQL;
        public Form6()
        {
            InitializeComponent();
        }

        private void Form6_Load(object sender, EventArgs e)
        {
            dvgDados.BackgroundColor = ColorTranslator.FromHtml("#9d7053");
            dvgDados.DefaultCellStyle.BackColor = ColorTranslator.FromHtml("#9d7053");
            dvgDados.DefaultCellStyle.ForeColor = Color.White;

            dvgDados.ColumnHeadersDefaultCellStyle.BackColor = ColorTranslator.FromHtml("#7f5a41");
            dvgDados.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dvgDados.EnableHeadersVisualStyles = false;

            BtnNovo.BackColor = ColorTranslator.FromHtml("#9d7053");
            BtnEditar.BackColor = ColorTranslator.FromHtml("#9d7053");
            BtnExibir.BackColor = ColorTranslator.FromHtml("#9d7053");
            BtnExcluir.BackColor = ColorTranslator.FromHtml("#9d7053");
            BtnConsul.BackColor = ColorTranslator.FromHtml("#9d7053");
            button1.BackColor = ColorTranslator.FromHtml("#9d7053");
            button2.BackColor = ColorTranslator.FromHtml("#9d7053");


            label2.BackColor = ColorTranslator.FromHtml("#9d7053");
            label3.BackColor = ColorTranslator.FromHtml("#9d7053");
            label4.BackColor = ColorTranslator.FromHtml("#9d7053");
            label5.BackColor = ColorTranslator.FromHtml("#9d7053");
            label6.BackColor = ColorTranslator.FromHtml("#9d7053");

            try
            {
                conexao = new MySqlConnection("Server=localhost;Database=tlou;Uid=root;Pwd=;");
                MySqlDataAdapter da = new MySqlDataAdapter("SELECT id, nome FROM local", conexao);
                DataTable dt = new DataTable();
                da.Fill(dt);

                comblocal.DataSource = dt;
                comblocal.DisplayMember = "nome";
                comblocal.ValueMember = "id";

               
                comblocal.SelectedIndex = -1;
                comblocal.Text = "";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar locais: " + ex.Message);
            }
        

    }

        private void button1_Click(object sender, EventArgs e)
        {
            Form3 formAnterior = new Form3(); 
            formAnterior.Show();             
            this.Hide();

        }

        private void BtnNovo_Click(object sender, EventArgs e)
        {
            try
            {
                conexao = new MySqlConnection("Server=localhost;Database=tlou;Uid=root;Pwd=;");
                strSQL = "INSERT INTO Infectado (nome, estagio, comportamento, local_id) VALUES (@NOME, @ESTAGIO, @COMPORTAMENTO, @LOCAL_ID)";
                comando = new MySqlCommand(strSQL, conexao);
                comando.Parameters.AddWithValue("@NOME", txtNome.Text);
                comando.Parameters.AddWithValue("@ESTAGIO", combestagio.SelectedItem);
                comando.Parameters.AddWithValue("@COMPORTAMENTO", txtcomp.Text);
                comando.Parameters.AddWithValue("@LOCAL_ID", comblocal.SelectedValue);

                conexao.Open();
                comando.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                conexao.Close();
                conexao = null;
                comando = null;
            }
        }

        private void BtnEditar_Click(object sender, EventArgs e)
        {
            try
            {
                conexao = new MySqlConnection("Server=localhost;Database=tlou;Uid=root;Pwd=;");
                strSQL = "UPDATE Infectado SET nome = @NOME, estagio = @ESTAGIO, comportamento = @COMPORTAMENTO, local_id = @LOCAL_ID WHERE id = @ID";

                comando = new MySqlCommand(strSQL, conexao);
                comando.Parameters.AddWithValue("@ID", txtID.Text);
                comando.Parameters.AddWithValue("@NOME", txtNome.Text);
                comando.Parameters.AddWithValue("@ESTAGIO", combestagio.SelectedItem);
                comando.Parameters.AddWithValue("@COMPORTAMENTO", txtcomp.Text); 
                comando.Parameters.AddWithValue("@LOCAL_ID", comblocal.SelectedValue); 

                conexao.Open();
                comando.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                conexao.Close();
                conexao = null;
                comando = null;
            }

        }

        private void BtnExibir_Click(object sender, EventArgs e)
        {

            try
            {
                conexao = new MySqlConnection("Server=localhost;Database=tlou;Uid=root;Pwd=;");
                strSQL = "SELECT * FROM Infectado";

                da = new MySqlDataAdapter(strSQL, conexao);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dvgDados.DataSource = dt;

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                conexao.Close();
                conexao = null;
                comando = null;
            }
        }

        private void BtnExcluir_Click(object sender, EventArgs e)
        {
            try
            {
                conexao = new MySqlConnection("Server=localhost;Database=tlou;Uid=root;Pwd=;");
                strSQL = "DELETE FROM Infectado WHERE ID = @ID ";
                comando = new MySqlCommand(strSQL, conexao);
                comando.Parameters.AddWithValue("@ID", txtID.Text);


                conexao.Open();
                comando.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                conexao.Close();
                conexao = null;
                comando = null;
            }
        }

        private void BtnConsul_Click(object sender, EventArgs e)
        {
            try
            {
                conexao = new MySqlConnection("Server=localhost;Database=tlou;Uid=root;Pwd=;");
                strSQL = "SELECT * FROM Infectado WHERE ID = @ID";
                comando = new MySqlCommand(strSQL, conexao);
                comando.Parameters.AddWithValue("@ID", txtID.Text);

                conexao.Open();
                dr = comando.ExecuteReader();

                if (dr.Read())
                {
                    txtNome.Text = dr["nome"].ToString();
                    combestagio.SelectedItem = dr["estagio"].ToString();
                    txtcomp.Text = dr["comportamento"].ToString();
                    comblocal.SelectedValue = dr["local_id"]; 
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                conexao.Close();
                conexao = null;
                comando = null;
            }

        }

        private void button2_Click(object sender, EventArgs e)
        {
            txtNome.Text = "";
            txtcomp.Text = "";
            txtID.Text = "";
            combestagio.SelectedIndex = -1;
            combestagio.SelectedValue = null;
            combestagio.Text = "";
          
        }

        private void comblocal_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void dvgDados_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
