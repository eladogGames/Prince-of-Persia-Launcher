using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Prince_of_Persia_Launcher
{
    public partial class POPSOT : Form
    {
        public POPSOT()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            var about = new about();
            about.ShowDialog();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            var settings = new Settings();
            settings.ShowDialog();
        }
        private void POPSOT_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }

    }
}
