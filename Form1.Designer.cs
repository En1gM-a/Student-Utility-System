namespace PreLim
{
    partial class Home
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Home));
            pictureBox1 = new PictureBox();
            label1 = new Label();
            dateTime = new System.Windows.Forms.Timer(components);
            label2 = new Label();
            textBox1 = new TextBox();
            lbldateTime = new Label();
            StudentButton = new Button();
            calcu = new Button();
            about = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.Goldenrod;
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(-1, 9);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(118, 112);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Rockwell", 39.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(56, 145);
            label1.Name = "label1";
            label1.Size = new Size(407, 130);
            label1.TabIndex = 1;
            label1.Text = "Student Utility \r\nApp";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // dateTime
            // 
            dateTime.Tick += timer1_Tick;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Maroon;
            label2.Font = new Font("Rockwell", 18.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.Goldenrod;
            label2.Location = new Point(129, 9);
            label2.Name = "label2";
            label2.Size = new Size(375, 60);
            label2.TabIndex = 2;
            label2.Text = " Cebu Institute of Technology\r\nUniversity";
            label2.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // textBox1
            // 
            textBox1.BackColor = Color.Maroon;
            textBox1.BorderStyle = BorderStyle.None;
            textBox1.Location = new Point(123, -1);
            textBox1.Multiline = true;
            textBox1.Name = "textBox1";
            textBox1.ReadOnly = true;
            textBox1.Size = new Size(387, 130);
            textBox1.TabIndex = 3;
            textBox1.TextChanged += textBox1_TextChanged;
            // 
            // lbldateTime
            // 
            lbldateTime.AutoSize = true;
            lbldateTime.BackColor = Color.Maroon;
            lbldateTime.Font = new Font("Rockwell", 11.25F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lbldateTime.ForeColor = Color.Goldenrod;
            lbldateTime.Location = new Point(144, 93);
            lbldateTime.Name = "lbldateTime";
            lbldateTime.Size = new Size(51, 19);
            lbldateTime.TabIndex = 4;
            lbldateTime.Text = "label3";
            lbldateTime.TextAlign = ContentAlignment.MiddleCenter;
            lbldateTime.Click += lbldateTime_Click;
            // 
            // StudentButton
            // 
            StudentButton.BackColor = Color.Maroon;
            StudentButton.FlatAppearance.BorderSize = 0;
            StudentButton.FlatStyle = FlatStyle.Popup;
            StudentButton.Font = new Font("Rockwell", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            StudentButton.ForeColor = Color.Goldenrod;
            StudentButton.Location = new Point(81, 313);
            StudentButton.Name = "StudentButton";
            StudentButton.Size = new Size(352, 62);
            StudentButton.TabIndex = 5;
            StudentButton.Text = "Student [INFO]";
            StudentButton.UseVisualStyleBackColor = false;
            StudentButton.Click += StudentButton_Click;
            // 
            // calcu
            // 
            calcu.BackColor = Color.Maroon;
            calcu.FlatAppearance.BorderSize = 0;
            calcu.FlatStyle = FlatStyle.Popup;
            calcu.Font = new Font("Rockwell", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            calcu.ForeColor = Color.Goldenrod;
            calcu.Location = new Point(81, 413);
            calcu.Name = "calcu";
            calcu.Size = new Size(352, 62);
            calcu.TabIndex = 6;
            calcu.Text = "Grade Calculator";
            calcu.UseVisualStyleBackColor = false;
            calcu.Click += calcu_Click;
            // 
            // about
            // 
            about.BackColor = Color.Maroon;
            about.FlatStyle = FlatStyle.Popup;
            about.Font = new Font("Rockwell", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            about.ForeColor = Color.Goldenrod;
            about.Location = new Point(81, 520);
            about.Name = "about";
            about.Size = new Size(352, 62);
            about.TabIndex = 7;
            about.Text = "About";
            about.UseVisualStyleBackColor = false;
            about.Click += about_Click;
            // 
            // Home
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Goldenrod;
            ClientSize = new Size(506, 696);
            Controls.Add(about);
            Controls.Add(calcu);
            Controls.Add(StudentButton);
            Controls.Add(lbldateTime);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(pictureBox1);
            Controls.Add(textBox1);
            Name = "Home";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBox1;
        private Label label1;
        private System.Windows.Forms.Timer dateTime;
        private Label label2;
        private TextBox textBox1;
        private Label lbldateTime;
        private Button StudentButton;
        private Button calcu;
        private Button about;
    }
}
