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
    public partial class Form4 : Form
    {
        MySqlConnection conexao;
        MySqlCommand comando;
        MySqlDataAdapter da;
        MySqlDataReader dr;
        string strSQL;

        public Form4()
        {
            InitializeComponent();
        }

        private void Form4_Load(object sender, EventArgs e)
        {
            dvgDados.BackgroundColor = ColorTranslator.FromHtml("#3b2f35");
            dvgDados.DefaultCellStyle.BackColor = ColorTranslator.FromHtml("#3b2f35");
            dvgDados.DefaultCellStyle.ForeColor = Color.White;
            dvgDados.DefaultCellStyle.SelectionBackColor = ColorTranslator.FromHtml("#5a4048");
            dvgDados.DefaultCellStyle.SelectionForeColor = Color.White;
            dvgDados.ColumnHeadersDefaultCellStyle.BackColor = ColorTranslator.FromHtml("#2b1f24");
            dvgDados.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dvgDados.EnableHeadersVisualStyles = false;
            dvgDados.BorderStyle = BorderStyle.None;
            label6.BackColor = ColorTranslator.FromHtml("#3b2f35");
            BtnNovo.BackColor = ColorTranslator.FromHtml("#3b2f35");
            BtnEditar.BackColor = ColorTranslator.FromHtml("#3b2f35");
            BtnExibir.BackColor = ColorTranslator.FromHtml("#3b2f35");
            BtnExcluir.BackColor = ColorTranslator.FromHtml("#3b2f35");
            BtnConsul.BackColor = ColorTranslator.FromHtml("#3b2f35");
            button1.BackColor = ColorTranslator.FromHtml("#3b2f35");
            button2.BackColor = ColorTranslator.FromHtml("#3b2f35");
            label2.BackColor = ColorTranslator.FromHtml("#3b2f35");
            label3.BackColor = ColorTranslator.FromHtml("#3b2f35");
            label4.BackColor = ColorTranslator.FromHtml("#3b2f35");
            label5.BackColor = ColorTranslator.FromHtml("#3b2f35");
            label6.BackColor = ColorTranslator.FromHtml("#3b2f35");
            dvgDados.BackColor = ColorTranslator.FromHtml("#3b2f35");




        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            
        }

        private void BtnNovo_Click(object sender, EventArgs e)
        {
            try
            {
                conexao = new MySqlConnection("Server=localhost;Database=tlou;Uid=root;Pwd=;");
                strSQL = "INSERT INTO personagem (nome, idade, status, papel) VALUES (@NOME, @IDADE, @STATUS, @PAPEL)";
                comando = new MySqlCommand(strSQL, conexao);
                comando.Parameters.AddWithValue("@NOME", txtNome.Text);
                comando.Parameters.AddWithValue("@IDADE", txtIdade.Text);
                comando.Parameters.AddWithValue("@STATUS", combStatus.SelectedItem);
                comando.Parameters.AddWithValue("@PAPEL", combPapel.SelectedItem);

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

        private void combStatus_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void txtNome_TextChanged(object sender, EventArgs e)
        {

        }

        private void BtnEditar_Click(object sender, EventArgs e)
        {
            try
            {
                conexao = new MySqlConnection("Server=localhost;Database=tlou;Uid=root;Pwd=;");
                strSQL = "UPDATE personagem SET nome = @NOME, idade = @IDADE, status = @STATUS, papel = @PAPEL WHERE id = @ID";
                comando = new MySqlCommand(strSQL, conexao);
                comando.Parameters.AddWithValue("@ID", txtID.Text);
                comando.Parameters.AddWithValue("@NOME", txtNome.Text);
                comando.Parameters.AddWithValue("@IDADE", txtIdade.Text);
                comando.Parameters.AddWithValue("@STATUS", combStatus.SelectedItem);
                comando.Parameters.AddWithValue("@PAPEL", combPapel.SelectedItem);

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

        private void txtID_TextChanged(object sender, EventArgs e)
        {

        }

        private void BtnExcluir_Click(object sender, EventArgs e)
        {
            try
            {
                conexao = new MySqlConnection("Server=localhost;Database=tlou;Uid=root;Pwd=;");
                strSQL = "DELETE FROM personagem WHERE ID = @ID ";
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

        private void BtnExibir_Click(object sender, EventArgs e)
        {
            try
            {
                conexao = new MySqlConnection("Server=localhost;Database=tlou;Uid=root;Pwd=;");
                strSQL = "SELECT * FROM personagem";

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

        private void BtnConsul_Click(object sender, EventArgs e)
        {
            try
            {
                conexao = new MySqlConnection("Server=localhost;Database=tlou;Uid=root;Pwd=;");
                strSQL = "SELECT * FROM personagem WHERE ID = @ID ";
                comando = new MySqlCommand(strSQL, conexao);
                comando.Parameters.AddWithValue("@ID", txtID.Text);


                conexao.Open();
                dr = comando.ExecuteReader();

                while (dr.Read())
                {
                    txtNome.Text = Convert.ToString(dr["nome"]);
                    txtIdade.Text = dr["idade"].ToString();
                    combStatus.SelectedItem = dr["status"].ToString();
                    combPapel.SelectedItem = dr["papel"].ToString();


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

        private void button1_Click(object sender, EventArgs e)
        {
            Form3 formAnterior = new Form3();
            formAnterior.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            txtNome.Text = "";
            txtIdade.Text = "";
            txtID.Text = "";
            combPapel.SelectedIndex = -1;
            combPapel.SelectedValue = null;
            combPapel.Text = "";
            combStatus.SelectedIndex = -1;
            combStatus.SelectedValue = null;
            combStatus.Text = "";

        }
    }
}
