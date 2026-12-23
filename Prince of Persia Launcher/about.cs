using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Prince_of_Persia_Launcher
{
    public partial class about : Form
    {
        public about()
        {
            InitializeComponent();
        }

        private void shaharpr_LinkClicked(object sender, EventArgs e)
        {
            System.Diagnostics.Process.Start("https://github.com/shaharpr");
        }

        private void eladogGames_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            System.Diagnostics.Process.Start("https://github.com/eladogGames");
        }

        private void Form2_Load(object sender, EventArgs e)
        {

        }
    }
}
