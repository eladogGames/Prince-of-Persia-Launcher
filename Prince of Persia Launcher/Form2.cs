using Prince_of_Persia_Launcher.Resources;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Prince_of_Persia_Launcher
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void Form2_Load(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            Hide();
            var POP2 = new POP2();
            POP2.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Hide();
            var POP1 = new POP1();
            POP1.Show();
        }

        private void button1_MouseClick(object sender, MouseEventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            Hide();
            var POPSOT = new POPSOT();
            POPSOT.Show();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            var about = new about();
            about.ShowDialog();

        }

        internal static void close()
        {
        }
    }
}
