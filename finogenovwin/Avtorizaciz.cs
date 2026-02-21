using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace finogenovwin
{
    public partial class Avtorizaciz : Form
    {
        public Avtorizaciz()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Hide();
           MainForm zov=new MainForm();
            zov.ShowDialog();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
          this.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {

        }
    }
}
