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


            label2.BackColor = ColorTranslator.FromHtml("#9d7053");
            label3.BackColor = ColorTranslator.FromHtml("#9d7053");
            label4.BackColor = ColorTranslator.FromHtml("#9d7053");
            label5.BackColor = ColorTranslator.FromHtml("#9d7053");
            label6.BackColor = ColorTranslator.FromHtml("#9d7053");
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form3 formAnterior = new Form3(); 
            formAnterior.Show();             
            this.Hide();

        }
    }
}
