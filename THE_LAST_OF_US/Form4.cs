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
    public partial class Form4 : Form
    {
        public Form4()
        {
            InitializeComponent();
        }

        private void Form4_Load(object sender, EventArgs e)
        {
            BtnNovo.BackColor = ColorTranslator.FromHtml("#3b2f35");
            BtnEditar.BackColor = ColorTranslator.FromHtml("#3b2f35");
            BtnExibir.BackColor = ColorTranslator.FromHtml("#3b2f35");
            BtnExcluir.BackColor = ColorTranslator.FromHtml("#3b2f35");
            BtnConsul.BackColor = ColorTranslator.FromHtml("#3b2f35");
            label2.BackColor = ColorTranslator.FromHtml("#3b2f35");

        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            
        }

        private void BtnNovo_Click(object sender, EventArgs e)
        {
           
        }
    }
}
