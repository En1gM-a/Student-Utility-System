using System.Data.SqlTypes;

namespace PreLim
{
    public partial class Home : Form
    {
        public Home()
        {
            InitializeComponent();

            textBox1.TabStop = false;

            dateTime.Interval = 1000;
            dateTime.Start();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            lbldateTime.Text = System.DateTime.Now.ToString("dddd, MMMM dd yyyy HH:mm:ss");
        }

        private void StudentButton_Click(object sender, EventArgs e)
        {
            StudentInfo student = new StudentInfo();
            student.Show();
            this.Hide();
        }

        private void calcu_Click(object sender, EventArgs e)
        {
            gradeCalcu gradeCalcu = new gradeCalcu();
            gradeCalcu.Show();
            this.Hide();
        }

        private void about_Click(object sender, EventArgs e)
        {
            about About = new about();
            About.Show();
            this.Hide();
        }

        private void lbldateTime_Click(object sender, EventArgs e)
        {

        }
    }
}
