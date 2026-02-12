namespace PreLim
{
    partial class StudentInfo
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(StudentInfo));
            label1 = new Label();
            dateTime = new Label();
            menuStrip1 = new MenuStrip();
            homeToolStripMenuItem = new ToolStripMenuItem();
            calcuToolStripMenuItem = new ToolStripMenuItem();
            aboutToolStripMenuItem = new ToolStripMenuItem();
            exitToolStripMenuItem1 = new ToolStripMenuItem();
            label2 = new Label();
            textBox1 = new TextBox();
            pictureBox1 = new PictureBox();
            tabControl1 = new TabControl();
            tabPage1 = new TabPage();
            button2 = new Button();
            button1 = new Button();
            AcademicInfo = new GroupBox();
            comboBox3 = new ComboBox();
            label11 = new Label();
            comboBox2 = new ComboBox();
            label10 = new Label();
            label9 = new Label();
            comboBox1 = new ComboBox();
            PersonalInfo = new GroupBox();
            dateTimePicker1 = new DateTimePicker();
            label8 = new Label();
            radFemale = new RadioButton();
            radMale = new RadioButton();
            lastName = new TextBox();
            midName = new TextBox();
            firstName = new TextBox();
            studentId = new TextBox();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            tabPage2 = new TabPage();
            dataGridView1 = new DataGridView();
            timer1 = new System.Windows.Forms.Timer(components);
            menuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            tabControl1.SuspendLayout();
            tabPage1.SuspendLayout();
            AcademicInfo.SuspendLayout();
            PersonalInfo.SuspendLayout();
            tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Maroon;
            label1.Font = new Font("Rockwell", 27.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Goldenrod;
            label1.Location = new Point(177, 34);
            label1.Name = "label1";
            label1.Size = new Size(199, 92);
            label1.TabIndex = 28;
            label1.Text = "STUDENT\r\n[INFO]";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // dateTime
            // 
            dateTime.AutoSize = true;
            dateTime.BackColor = Color.Maroon;
            dateTime.Font = new Font("Rockwell", 11.25F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            dateTime.ForeColor = Color.Goldenrod;
            dateTime.Location = new Point(403, 119);
            dateTime.Name = "dateTime";
            dateTime.Size = new Size(51, 19);
            dateTime.TabIndex = 24;
            dateTime.Text = "label3";
            dateTime.TextAlign = ContentAlignment.MiddleCenter;
            dateTime.Click += lbldateTime_Click;
            // 
            // menuStrip1
            // 
            menuStrip1.BackColor = Color.Maroon;
            menuStrip1.Font = new Font("Rockwell", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            menuStrip1.Items.AddRange(new ToolStripItem[] { homeToolStripMenuItem, calcuToolStripMenuItem, aboutToolStripMenuItem, exitToolStripMenuItem1 });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(849, 24);
            menuStrip1.TabIndex = 25;
            menuStrip1.Text = "menuStrip1";
            // 
            // homeToolStripMenuItem
            // 
            homeToolStripMenuItem.ForeColor = Color.Goldenrod;
            homeToolStripMenuItem.Name = "homeToolStripMenuItem";
            homeToolStripMenuItem.Size = new Size(54, 20);
            homeToolStripMenuItem.Text = "Home";
            homeToolStripMenuItem.Click += homeToolStripMenuItem_Click;
            // 
            // calcuToolStripMenuItem
            // 
            calcuToolStripMenuItem.ForeColor = Color.Goldenrod;
            calcuToolStripMenuItem.Name = "calcuToolStripMenuItem";
            calcuToolStripMenuItem.Size = new Size(81, 20);
            calcuToolStripMenuItem.Text = "Calculator";
            calcuToolStripMenuItem.Click += calcuToolStripMenuItem_Click;
            // 
            // aboutToolStripMenuItem
            // 
            aboutToolStripMenuItem.ForeColor = Color.Goldenrod;
            aboutToolStripMenuItem.Name = "aboutToolStripMenuItem";
            aboutToolStripMenuItem.Size = new Size(54, 20);
            aboutToolStripMenuItem.Text = "About";
            aboutToolStripMenuItem.Click += aboutToolStripMenuItem_Click;
            // 
            // exitToolStripMenuItem1
            // 
            exitToolStripMenuItem1.ForeColor = Color.Goldenrod;
            exitToolStripMenuItem1.Name = "exitToolStripMenuItem1";
            exitToolStripMenuItem1.Size = new Size(42, 20);
            exitToolStripMenuItem1.Text = "Exit";
            exitToolStripMenuItem1.Click += exitToolStripMenuItem1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Maroon;
            label2.Font = new Font("Rockwell", 21.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.Goldenrod;
            label2.Location = new Point(390, 34);
            label2.Name = "label2";
            label2.Size = new Size(433, 72);
            label2.TabIndex = 22;
            label2.Text = " Cebu Institute of Technology\r\nUniversity";
            label2.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // textBox1
            // 
            textBox1.BackColor = Color.Maroon;
            textBox1.BorderStyle = BorderStyle.None;
            textBox1.Location = new Point(152, 11);
            textBox1.Multiline = true;
            textBox1.Name = "textBox1";
            textBox1.ReadOnly = true;
            textBox1.Size = new Size(697, 142);
            textBox1.TabIndex = 23;
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.Goldenrod;
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(0, 24);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(167, 130);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 21;
            pictureBox1.TabStop = false;
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabPage1);
            tabControl1.Controls.Add(tabPage2);
            tabControl1.Dock = DockStyle.Bottom;
            tabControl1.Font = new Font("Rockwell", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            tabControl1.Location = new Point(0, 158);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(849, 369);
            tabControl1.TabIndex = 29;
            // 
            // tabPage1
            // 
            tabPage1.BackColor = Color.Goldenrod;
            tabPage1.Controls.Add(button2);
            tabPage1.Controls.Add(button1);
            tabPage1.Controls.Add(AcademicInfo);
            tabPage1.Controls.Add(PersonalInfo);
            tabPage1.Font = new Font("Rockwell", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            tabPage1.ForeColor = Color.Goldenrod;
            tabPage1.Location = new Point(4, 23);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(841, 342);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "Add Student";
            tabPage1.Click += tabPage1_Click;
            // 
            // button2
            // 
            button2.BackColor = Color.Maroon;
            button2.FlatStyle = FlatStyle.Flat;
            button2.Font = new Font("Rockwell", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button2.Location = new Point(603, 190);
            button2.Name = "button2";
            button2.Size = new Size(119, 32);
            button2.TabIndex = 3;
            button2.Text = "Clear";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // button1
            // 
            button1.BackColor = Color.Maroon;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Rockwell", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button1.Location = new Point(478, 190);
            button1.Name = "button1";
            button1.Size = new Size(119, 32);
            button1.TabIndex = 2;
            button1.Text = "Add Student";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // AcademicInfo
            // 
            AcademicInfo.BackColor = Color.Maroon;
            AcademicInfo.Controls.Add(comboBox3);
            AcademicInfo.Controls.Add(label11);
            AcademicInfo.Controls.Add(comboBox2);
            AcademicInfo.Controls.Add(label10);
            AcademicInfo.Controls.Add(label9);
            AcademicInfo.Controls.Add(comboBox1);
            AcademicInfo.Font = new Font("Rockwell", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            AcademicInfo.ForeColor = Color.Goldenrod;
            AcademicInfo.Location = new Point(478, 20);
            AcademicInfo.Name = "AcademicInfo";
            AcademicInfo.Size = new Size(341, 151);
            AcademicInfo.TabIndex = 1;
            AcademicInfo.TabStop = false;
            AcademicInfo.Text = "Academic Information";
            // 
            // comboBox3
            // 
            comboBox3.Font = new Font("Rockwell", 9F);
            comboBox3.FormattingEnabled = true;
            comboBox3.Location = new Point(120, 103);
            comboBox3.Name = "comboBox3";
            comboBox3.Size = new Size(128, 22);
            comboBox3.TabIndex = 17;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Rockwell", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label11.Location = new Point(27, 109);
            label11.Name = "label11";
            label11.Size = new Size(53, 16);
            label11.TabIndex = 16;
            label11.Text = "Section:";
            // 
            // comboBox2
            // 
            comboBox2.Font = new Font("Rockwell", 9F);
            comboBox2.FormattingEnabled = true;
            comboBox2.Location = new Point(120, 68);
            comboBox2.Name = "comboBox2";
            comboBox2.Size = new Size(128, 22);
            comboBox2.TabIndex = 15;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Rockwell", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label10.Location = new Point(27, 73);
            label10.Name = "label10";
            label10.Size = new Size(72, 16);
            label10.TabIndex = 14;
            label10.Text = "Year Level:";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Rockwell", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label9.Location = new Point(27, 38);
            label9.Name = "label9";
            label9.Size = new Size(53, 16);
            label9.TabIndex = 13;
            label9.Text = "Course:";
            // 
            // comboBox1
            // 
            comboBox1.AllowDrop = true;
            comboBox1.Font = new Font("Rockwell", 9F);
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(120, 37);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(128, 22);
            comboBox1.TabIndex = 0;
            // 
            // PersonalInfo
            // 
            PersonalInfo.BackColor = Color.Maroon;
            PersonalInfo.Controls.Add(dateTimePicker1);
            PersonalInfo.Controls.Add(label8);
            PersonalInfo.Controls.Add(radFemale);
            PersonalInfo.Controls.Add(radMale);
            PersonalInfo.Controls.Add(lastName);
            PersonalInfo.Controls.Add(midName);
            PersonalInfo.Controls.Add(firstName);
            PersonalInfo.Controls.Add(studentId);
            PersonalInfo.Controls.Add(label7);
            PersonalInfo.Controls.Add(label6);
            PersonalInfo.Controls.Add(label5);
            PersonalInfo.Controls.Add(label4);
            PersonalInfo.Controls.Add(label3);
            PersonalInfo.Font = new Font("Rockwell", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            PersonalInfo.ForeColor = Color.Goldenrod;
            PersonalInfo.Location = new Point(31, 20);
            PersonalInfo.Name = "PersonalInfo";
            PersonalInfo.Size = new Size(341, 261);
            PersonalInfo.TabIndex = 0;
            PersonalInfo.TabStop = false;
            PersonalInfo.Text = "Personal Information";
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Font = new Font("Rockwell", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dateTimePicker1.Format = DateTimePickerFormat.Short;
            dateTimePicker1.Location = new Point(127, 215);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(156, 20);
            dateTimePicker1.TabIndex = 12;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Rockwell", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label8.Location = new Point(19, 219);
            label8.Name = "label8";
            label8.Size = new Size(64, 16);
            label8.TabIndex = 11;
            label8.Text = "Birthdate:";
            // 
            // radFemale
            // 
            radFemale.AutoSize = true;
            radFemale.Font = new Font("Rockwell", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            radFemale.Location = new Point(221, 182);
            radFemale.Name = "radFemale";
            radFemale.Size = new Size(62, 17);
            radFemale.TabIndex = 10;
            radFemale.TabStop = true;
            radFemale.Text = "Female";
            radFemale.UseVisualStyleBackColor = true;
            // 
            // radMale
            // 
            radMale.AutoSize = true;
            radMale.Font = new Font("Rockwell", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            radMale.Location = new Point(127, 182);
            radMale.Name = "radMale";
            radMale.Size = new Size(50, 17);
            radMale.TabIndex = 9;
            radMale.TabStop = true;
            radMale.Text = "Male";
            radMale.UseVisualStyleBackColor = true;
            // 
            // lastName
            // 
            lastName.Font = new Font("Rockwell", 9F);
            lastName.Location = new Point(127, 145);
            lastName.Name = "lastName";
            lastName.Size = new Size(156, 22);
            lastName.TabIndex = 8;
            // 
            // midName
            // 
            midName.Font = new Font("Rockwell", 9F);
            midName.Location = new Point(127, 109);
            midName.Name = "midName";
            midName.Size = new Size(156, 22);
            midName.TabIndex = 7;
            // 
            // firstName
            // 
            firstName.Font = new Font("Rockwell", 9F);
            firstName.Location = new Point(127, 73);
            firstName.Name = "firstName";
            firstName.Size = new Size(156, 22);
            firstName.TabIndex = 6;
            // 
            // studentId
            // 
            studentId.Font = new Font("Rockwell", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            studentId.Location = new Point(127, 37);
            studentId.Name = "studentId";
            studentId.Size = new Size(156, 22);
            studentId.TabIndex = 5;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Rockwell", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label7.Location = new Point(19, 186);
            label7.Name = "label7";
            label7.Size = new Size(55, 16);
            label7.TabIndex = 4;
            label7.Text = "Gender:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Rockwell", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.Location = new Point(18, 146);
            label6.Name = "label6";
            label6.Size = new Size(72, 16);
            label6.TabIndex = 3;
            label6.Text = "Last Name:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Rockwell", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.Location = new Point(18, 110);
            label5.Name = "label5";
            label5.Size = new Size(88, 16);
            label5.TabIndex = 2;
            label5.Text = "Middle Name:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Rockwell", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(19, 74);
            label4.Name = "label4";
            label4.Size = new Size(73, 16);
            label4.TabIndex = 1;
            label4.Text = "First Name:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Rockwell", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(19, 38);
            label3.Name = "label3";
            label3.Size = new Size(74, 16);
            label3.TabIndex = 0;
            label3.Text = "Student ID: ";
            // 
            // tabPage2
            // 
            tabPage2.BackColor = Color.Goldenrod;
            tabPage2.Controls.Add(dataGridView1);
            tabPage2.ForeColor = Color.Goldenrod;
            tabPage2.Location = new Point(4, 23);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(841, 342);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "View Student";
            // 
            // dataGridView1
            // 
            dataGridView1.BackgroundColor = Color.Maroon;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Dock = DockStyle.Fill;
            dataGridView1.GridColor = Color.Goldenrod;
            dataGridView1.Location = new Point(3, 3);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.Size = new Size(835, 336);
            dataGridView1.TabIndex = 0;
            // 
            // timer1
            // 
            timer1.Tick += timer1_Tick;
            // 
            // StudentInfo
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Goldenrod;
            ClientSize = new Size(849, 527);
            Controls.Add(tabControl1);
            Controls.Add(label1);
            Controls.Add(dateTime);
            Controls.Add(menuStrip1);
            Controls.Add(label2);
            Controls.Add(textBox1);
            Controls.Add(pictureBox1);
            Name = "StudentInfo";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form5";
            Load += StudentInfo_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            tabControl1.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            AcademicInfo.ResumeLayout(false);
            AcademicInfo.PerformLayout();
            PersonalInfo.ResumeLayout(false);
            PersonalInfo.PerformLayout();
            tabPage2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label dateTime;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem homeToolStripMenuItem;
        private ToolStripMenuItem calcuToolStripMenuItem;
        private ToolStripMenuItem aboutToolStripMenuItem;
        private ToolStripMenuItem exitToolStripMenuItem1;
        private Label label2;
        private TextBox textBox1;
        private PictureBox pictureBox1;
        private TabControl tabControl1;
        private TabPage tabPage1;
        private TabPage tabPage2;
        private GroupBox AcademicInfo;
        private GroupBox PersonalInfo;
        private TextBox studentId;
        private Label label7;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label3;
        private DateTimePicker dateTimePicker1;
        private Label label8;
        private RadioButton radFemale;
        private RadioButton radMale;
        private TextBox lastName;
        private TextBox midName;
        private TextBox firstName;
        private Button button1;
        private ComboBox comboBox3;
        private Label label11;
        private ComboBox comboBox2;
        private Label label10;
        private Label label9;
        private ComboBox comboBox1;
        private Button button2;
        private DataGridView dataGridView1;
        private System.Windows.Forms.Timer timer1;
    }
}