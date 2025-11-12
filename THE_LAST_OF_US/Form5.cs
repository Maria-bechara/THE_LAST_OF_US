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
    public partial class Form5 : Form
    {
        public Form5()
        {
            InitializeComponent();
        }

        private void BtnExibir_Click(object sender, EventArgs e)
        {

        }

        private void BtnNovo_Click(object sender, EventArgs e)
        {

        }

        private void BtnEditar_Click(object sender, EventArgs e)
        {

        }

        private void BtnExcluir_Click(object sender, EventArgs e)
        {

        }

        private void BtnConsul_Click(object sender, EventArgs e)
        {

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
            label2.BackColor = ColorTranslator.FromHtml("#495861");
            label3.BackColor = ColorTranslator.FromHtml("#495861");
            label4.BackColor = ColorTranslator.FromHtml("#495861");
            label5.BackColor = ColorTranslator.FromHtml("#495861");
            label6.BackColor = ColorTranslator.FromHtml("#495861");
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form3 formAnterior = new Form3();
            formAnterior.Show();
            this.Hide();
        }
    }
}
