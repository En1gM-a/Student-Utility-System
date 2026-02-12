using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static PreLim.StudentInfo;

namespace PreLim
{
   

    public partial class StudentInfo : Form
    {
        public StudentInfo()
        {
            InitializeComponent();

            timer1.Interval = 1000;
            timer1.Start();
        }

        public class Student
        {
            public string StudentId { get; set; }
            public string FirstName { get; set; }
            public string MidName { get; set; }
            public string LastName { get; set; }
            public string gender { get; set; }
            public string BirthDate { get; set; }
            public string Course { get; set; }
            public string YearLevel { get; set; }
            public string Section { get; set; }
            public string Grades { get; set; } = "N/A";
        }

        public static class SharedStudentData
        {
            public static List<Student> sharedData { get; } = new List<Student>();
        }

        private List<Student> students = new List<Student>();

        private void calcuToolStripMenuItem_Click(object sender, EventArgs e)
        {
            gradeCalcu calcu = new gradeCalcu();
            calcu.Show();
            this.Hide();
        }

        private void homeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Home home = new Home();
            home.Show();
            this.Hide();
        }

        private void aboutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            about about = new about();
            about.Show();
            this.Hide();
        }

        private void exitToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void tabPage1_Click(object sender, EventArgs e)
        {

        }

        public void DisplayStudents()
        {
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = SharedStudentData.sharedData;

            dataGridView1.Columns["StudentId"].HeaderText = "Student ID";
            dataGridView1.Columns["FirstName"].HeaderText = "First Name";
            dataGridView1.Columns["MidName"].HeaderText = "Middle Name";
            dataGridView1.Columns["LastName"].HeaderText = "Last Name";
            dataGridView1.Columns["gender"].HeaderText = "Gender";
            dataGridView1.Columns["BirthDate"].HeaderText = "Birthdate";
            dataGridView1.Columns["Course"].HeaderText = "Course";
            dataGridView1.Columns["YearLevel"].HeaderText = "Year Level";
            dataGridView1.Columns["Section"].HeaderText = "Section";
            dataGridView1.Columns["Grades"].HeaderText = "Grade";

            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void StudentInfo_Load(object sender, EventArgs e)
        {

            DisplayStudents();

            comboBox1.Items.AddRange(new string[] {
                        "BSIT",
                        "BSCS",
                        "BSIS",
                        "BSCpE",
                        "BSSE",
                        "BSCE",
                        "BSME",
                        "BSEE",
                        "BSECE",
                        "BSIE",
                        "BSBA - Marketing",
                        "BSBA - HRM",
                        "BSBA - Finance",
                        "BSA",
                        "BSE",
                        "BSN",
                        "BSP",
                        "BSMT",
                        "BSPH",
                        "BSRT",
                        "BS Psych",
                        "AB Comm",
                        "AB PolSci",
                        "AB English",
                        "BSHM",
                        "BSTM",
                        "BSHRM"
                    });



            comboBox2.Items.AddRange(new string[]
            {
                "1st Year",
                "2nd Year",
                "3rd Year",
                "4th Year",
                "5th Year"
            });



            comboBox3.Items.AddRange(new string[]
            {
                "H1",
                "H2",
                "H3"
            });
        }

        private void button2_Click(object sender, EventArgs e)
        {
            studentId.Clear();
            firstName.Clear();
            midName.Clear();
            lastName.Clear();
            radFemale.Checked = false;
            radMale.Checked = false;
            dateTimePicker1.Value = DateTime.Today;
            comboBox1.Text = "";
            comboBox2.Text = "";
            comboBox3.Text = "";
        }

        private void lbldateTime_Click(object sender, EventArgs e)
        {

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            dateTime.Text = System.DateTime.Now.ToString("dddd, MMMM dd yyyy HH:mm:ss");
        }

        public void clearEntries ()
        {
            studentId.Clear();
            firstName.Clear();
            midName.Clear();
            lastName.Clear();
            radFemale.Checked = false;
            radMale.Checked = false;
            dateTimePicker1.Value = DateTime.Today;
            comboBox1.Text = "";
            comboBox2.Text = "";
            comboBox3.Text = "";
        }


        
        private void button1_Click(object sender, EventArgs e)
        {
            Student studentAdd = new Student()
            {
                StudentId = studentId.Text,
                FirstName = firstName.Text,
                MidName = midName.Text,
                LastName = lastName.Text,
                gender = radMale.Checked ? "Male" : radFemale.Checked ? "Female" : "",
                BirthDate = dateTimePicker1.Text,
                Course = comboBox1.Text,
                YearLevel = comboBox2.Text,
                Section = comboBox3.Text,
            };

            students.Add(studentAdd);
            SharedStudentData.sharedData.Add(studentAdd);
            DisplayStudents();
            MessageBox.Show("Student Added");
            clearEntries();
            
        }
    }
}
