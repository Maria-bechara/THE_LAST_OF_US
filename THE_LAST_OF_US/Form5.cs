using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace THE_LAST_OF_US
{
    public partial class Form5 : Form
    {
        MySqlConnection conexao;
        MySqlCommand comando;
        MySqlDataAdapter da;
        MySqlDataReader dr;
        string strSQL;
        public Form5()
        {
            InitializeComponent();
        }

        private void BtnExibir_Click(object sender, EventArgs e)
        {
            try
            {
                conexao = new MySqlConnection("Server=localhost;Database=tlou;Uid=root;Pwd=;");
                strSQL = "SELECT * FROM Local";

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

        private void BtnNovo_Click(object sender, EventArgs e)
        {
            try
            {
                conexao = new MySqlConnection("Server=localhost;Database=tlou;Uid=root;Pwd=;");
                strSQL = "INSERT INTO Local (nome, tipo, descricao) VALUES (@NOME, @TIPO, @DESCRICAO)";
                comando = new MySqlCommand(strSQL, conexao);
                comando.Parameters.AddWithValue("@NOME", txtNome.Text);
                comando.Parameters.AddWithValue("@TIPO", combtipo.SelectedItem);
                comando.Parameters.AddWithValue("@DESCRICAO", txtdescri.Text);
               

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
                strSQL = "UPDATE local SET nome = @NOME, tipo = @TIPO, descricao = @DESCRICAO WHERE id = @ID";

                comando = new MySqlCommand(strSQL, conexao);
                comando.Parameters.AddWithValue("@ID", txtID.Text);
                comando.Parameters.AddWithValue("@NOME", txtNome.Text);
                comando.Parameters.AddWithValue("@TIPO", combtipo.SelectedItem);
                comando.Parameters.AddWithValue("@DESCRICAO", txtdescri.Text);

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

        private void BtnExcluir_Click(object sender, EventArgs e)
        {
            try
            {
                conexao = new MySqlConnection("Server=localhost;Database=tlou;Uid=root;Pwd=;");
                strSQL = "DELETE FROM Local WHERE ID = @ID ";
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
                strSQL = "SELECT * FROM Local WHERE ID = @ID ";
                comando = new MySqlCommand(strSQL, conexao);
                comando.Parameters.AddWithValue("@ID", txtID.Text);


                conexao.Open();
                dr = comando.ExecuteReader();

                while (dr.Read())
                {
                    txtNome.Text = Convert.ToString(dr["nome"]);
                    txtdescri.Text = dr["descricao"].ToString();
                    combtipo.SelectedItem = dr["tipo"].ToString();
                    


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

        private void dvgDados_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void Form5_Load(object sender, EventArgs e)
        {
            dvgDados.BackgroundColor = ColorTranslator.FromHtml("#495861");
            dvgDados.DefaultCellStyle.BackColor = ColorTranslator.FromHtml("#495861");
            dvgDados.DefaultCellStyle.ForeColor = Color.White;
            dvgDados.ColumnHeadersDefaultCellStyle.BackColor = ColorTranslator.FromHtml("#3b4750");
            dvgDados.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dvgDados.EnableHeadersVisualStyles = false;
            BtnNovo.BackColor = ColorTranslator.FromHtml("#495861");
            BtnEditar.BackColor = ColorTranslator.FromHtml("#495861");
            BtnExibir.BackColor = ColorTranslator.FromHtml("#495861");
            BtnExcluir.BackColor = ColorTranslator.FromHtml("#495861");
            BtnConsul.BackColor = ColorTranslator.FromHtml("#495861");
            button1.BackColor = ColorTranslator.FromHtml("#495861");
            button2.BackColor = ColorTranslator.FromHtml("#495861");
            label2.BackColor = ColorTranslator.FromHtml("#495861");
            lblnome.BackColor = ColorTranslator.FromHtml("#495861");
            lbltipo.BackColor = ColorTranslator.FromHtml("#495861");
            lbldescri.BackColor = ColorTranslator.FromHtml("#495861");
            label6.BackColor = ColorTranslator.FromHtml("#495861");
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form3 formAnterior = new Form3();
            formAnterior.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            txtNome.Text = "";
            txtdescri.Text = "";
            txtID.Text = "";
            combtipo.SelectedIndex = -1;
            combtipo.SelectedValue = null;
            combtipo.Text = "";
           
        }
    }
}
