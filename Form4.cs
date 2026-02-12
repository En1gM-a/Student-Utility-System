using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PreLim
{
    public partial class about : Form
    {
        public about()
        {
            InitializeComponent();

            timer1.Interval = 1000;
            timer1.Start();
        }

        private void homeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Home home = new Home();
            home.Show();
            this.Hide();
        }

        private void exitToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            lbldateTime.Text = System.DateTime.Now.ToString("dddd, MMMM dd yyyy HH:mm:ss");
        }

        private void gradeCalcuToolStripMenuItem_Click(object sender, EventArgs e)
        {
            gradeCalcu calcu = new gradeCalcu();
            calcu.Show();
            this.Hide();
        }
    }
}
