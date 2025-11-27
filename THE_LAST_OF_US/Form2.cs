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
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {

            if (progressBar1.Value >= 100)
            {
                timer1.Stop();
               

                button1.Enabled = true;


                Form3 formTemp = new Form3();
                formTemp.Show();

                this.Hide();
            }
            else
            {
                progressBar1.Value += 1;
                label2.Text = progressBar1.Value.ToString() + "%";
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            progressBar1.Value = 0;
            label2.Text = "0%";
            progressBar1.Visible = true;
            label2.Visible = true;
            label1.Visible = true;
            timer1.Start();

            button1.Enabled = false;
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}
