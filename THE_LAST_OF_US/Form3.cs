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
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            Form4 formPerso = new Form4();
            formPerso.Show();

            this.Hide();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

            Form5 formLocais = new Form5();
            formLocais.Show();

            this.Hide();
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {

            Form6 formCriatura = new Form6();
            formCriatura.Show();

            this.Hide();
        }

        private void Form3_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
