namespace PreLim
{
    partial class gradeCalcu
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(gradeCalcu));
            label1 = new Label();
            button2 = new Button();
            button1 = new Button();
            lbldateTime = new Label();
            menuStrip1 = new MenuStrip();
            homeToolStripMenuItem = new ToolStripMenuItem();
            aboutToolStripMenuItem = new ToolStripMenuItem();
            abtToolStripMenuItem = new ToolStripMenuItem();
            exitToolStripMenuItem1 = new ToolStripMenuItem();
            pictureBox1 = new PictureBox();
            label2 = new Label();
            textBox1 = new TextBox();
            timer1 = new System.Windows.Forms.Timer(components);
            menuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Maroon;
            label1.Font = new Font("Rockwell", 27.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Goldenrod;
            label1.Location = new Point(173, 39);
            label1.Name = "label1";
            label1.Size = new Size(214, 92);
            label1.TabIndex = 20;
            label1.Text = "Grade\r\nCalculator";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // button2
            // 
            button2.BackColor = Color.Maroon;
            button2.Font = new Font("Rockwell", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button2.ForeColor = Color.Goldenrod;
            button2.Location = new Point(164, 159);
            button2.Name = "button2";
            button2.Size = new Size(166, 46);
            button2.TabIndex = 19;
            button2.Text = "Grade Conversion";
            button2.UseVisualStyleBackColor = false;
            // 
            // button1
            // 
            button1.BackColor = Color.Maroon;
            button1.Font = new Font("Rockwell", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.ForeColor = Color.Goldenrod;
            button1.Location = new Point(0, 159);
            button1.Name = "button1";
            button1.Size = new Size(166, 46);
            button1.TabIndex = 18;
            button1.Text = "Grade Calculator";
            button1.UseVisualStyleBackColor = false;
            // 
            // lbldateTime
            // 
            lbldateTime.AutoSize = true;
            lbldateTime.BackColor = Color.Maroon;
            lbldateTime.Font = new Font("Rockwell", 11.25F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lbldateTime.ForeColor = Color.Goldenrod;
            lbldateTime.Location = new Point(406, 112);
            lbldateTime.Name = "lbldateTime";
            lbldateTime.Size = new Size(51, 19);
            lbldateTime.TabIndex = 16;
            lbldateTime.Text = "label3";
            lbldateTime.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // menuStrip1
            // 
            menuStrip1.BackColor = Color.Maroon;
            menuStrip1.Font = new Font("Rockwell", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            menuStrip1.Items.AddRange(new ToolStripItem[] { homeToolStripMenuItem, aboutToolStripMenuItem, abtToolStripMenuItem, exitToolStripMenuItem1 });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(849, 24);
            menuStrip1.TabIndex = 17;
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
            // aboutToolStripMenuItem
            // 
            aboutToolStripMenuItem.ForeColor = Color.Goldenrod;
            aboutToolStripMenuItem.Name = "aboutToolStripMenuItem";
            aboutToolStripMenuItem.Size = new Size(81, 20);
            aboutToolStripMenuItem.Text = "Calculator";
            aboutToolStripMenuItem.Click += aboutToolStripMenuItem_Click;
            // 
            // abtToolStripMenuItem
            // 
            abtToolStripMenuItem.ForeColor = Color.Goldenrod;
            abtToolStripMenuItem.Name = "abtToolStripMenuItem";
            abtToolStripMenuItem.Size = new Size(54, 20);
            abtToolStripMenuItem.Text = "About";
            abtToolStripMenuItem.Click += abtToolStripMenuItem_Click;
            // 
            // exitToolStripMenuItem1
            // 
            exitToolStripMenuItem1.ForeColor = Color.Goldenrod;
            exitToolStripMenuItem1.Name = "exitToolStripMenuItem1";
            exitToolStripMenuItem1.Size = new Size(42, 20);
            exitToolStripMenuItem1.Text = "Exit";
            exitToolStripMenuItem1.Click += exitToolStripMenuItem1_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.Goldenrod;
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(0, 25);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(167, 130);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 13;
            pictureBox1.TabStop = false;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Maroon;
            label2.Font = new Font("Rockwell", 21.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.Goldenrod;
            label2.Location = new Point(390, 35);
            label2.Name = "label2";
            label2.Size = new Size(433, 72);
            label2.TabIndex = 14;
            label2.Text = " Cebu Institute of Technology\r\nUniversity";
            label2.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // textBox1
            // 
            textBox1.BackColor = Color.Maroon;
            textBox1.BorderStyle = BorderStyle.None;
            textBox1.Location = new Point(152, 12);
            textBox1.Multiline = true;
            textBox1.Name = "textBox1";
            textBox1.ReadOnly = true;
            textBox1.Size = new Size(697, 142);
            textBox1.TabIndex = 15;
            // 
            // timer1
            // 
            timer1.Tick += timer1_Tick;
            // 
            // gradeCalcu
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Goldenrod;
            ClientSize = new Size(849, 527);
            Controls.Add(label1);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(lbldateTime);
            Controls.Add(menuStrip1);
            Controls.Add(label2);
            Controls.Add(textBox1);
            Controls.Add(pictureBox1);
            Name = "gradeCalcu";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form3";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button button2;
        private Button button1;
        private Label lbldateTime;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem homeToolStripMenuItem;
        private ToolStripMenuItem aboutToolStripMenuItem;
        private ToolStripMenuItem abtToolStripMenuItem;
        private ToolStripMenuItem exitToolStripMenuItem1;
        private PictureBox pictureBox1;
        private Label label2;
        private TextBox textBox1;
        private System.Windows.Forms.Timer timer1;
    }
}