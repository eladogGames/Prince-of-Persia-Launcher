using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Threading;
using System.Diagnostics;
using System.Runtime.InteropServices;

namespace Prince_of_Persia_Launcher
{
    public partial class Form1 : Form
    {
        public string sdlpop;

        public Form1()
        {
            InitializeComponent();
        }



        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            var settings = new Settings();
            settings.ShowDialog();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            var about = new about();
            about.ShowDialog();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Process.Start(Properties.Settings.Default.SDLPOP);
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
            var about = new Form2();
            about.Show();
        }
    }
}
