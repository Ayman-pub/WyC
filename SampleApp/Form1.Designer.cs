namespace SampleApp
{
    partial class Form1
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
            textBox1 = new TextBox();
            button1 = new Button();
            comboBox1 = new ComboBox();
            button2 = new Button();
            label1 = new Label();
            label2 = new Label();
            courseInput = new Label();
            CrInput = new Label();
            textBox5 = new TextBox();
            dirSemNoInput = new Label();
            numericUpDown1 = new NumericUpDown();
            label4 = new Label();
            label3 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            textBox8 = new TextBox();
            checkedListBox1 = new CheckedListBox();
            button3 = new Button();
            numericUpDown2 = new NumericUpDown();
            numericUpDown3 = new NumericUpDown();
            textBox4 = new TextBox();
            button4 = new Button();
            numericUpDown4 = new NumericUpDown();
            numericUpDown5 = new NumericUpDown();
            label9 = new Label();
            label10 = new Label();
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDown2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDown3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDown4).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDown5).BeginInit();
            SuspendLayout();
            // 
            // textBox1
            // 
            textBox1.Location = new Point(121, 62);
            textBox1.MaxLength = 8;
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(186, 27);
            textBox1.TabIndex = 0;
            textBox1.TextChanged += textBox1_TextChanged;
            // 
            // button1
            // 
            button1.Location = new Point(503, 106);
            button1.Name = "button1";
            button1.Size = new Size(94, 29);
            button1.TabIndex = 4;
            button1.Text = "Add";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // comboBox1
            // 
            comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox1.FormattingEnabled = true;
            comboBox1.Items.AddRange(new object[] { "Grade Points", "Percentage", "Marks" });
            comboBox1.Location = new Point(622, 62);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(151, 28);
            comboBox1.TabIndex = 5;
            comboBox1.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // button2
            // 
            button2.Location = new Point(763, 379);
            button2.Name = "button2";
            button2.Size = new Size(94, 29);
            button2.TabIndex = 7;
            button2.Text = "Reset";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(134, 426);
            label1.Name = "label1";
            label1.Size = new Size(45, 20);
            label1.TabIndex = 8;
            label1.Text = "CGPA";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(332, 426);
            label2.Name = "label2";
            label2.Size = new Size(92, 20);
            label2.TabIndex = 9;
            label2.Text = "Total Credits";
            label2.Click += label2_Click;
            // 
            // courseInput
            // 
            courseInput.AccessibleName = "";
            courseInput.AutoSize = true;
            courseInput.Location = new Point(121, 25);
            courseInput.Name = "courseInput";
            courseInput.Size = new Size(103, 20);
            courseInput.TabIndex = 10;
            courseInput.Text = "Course - Code";
            courseInput.Click += label3_Click;
            // 
            // CrInput
            // 
            CrInput.AutoSize = true;
            CrInput.Location = new Point(341, 25);
            CrInput.Name = "CrInput";
            CrInput.Size = new Size(55, 20);
            CrInput.TabIndex = 11;
            CrInput.Text = "Credits";
            // 
            // textBox5
            // 
            textBox5.Location = new Point(430, 423);
            textBox5.MaxLength = 6;
            textBox5.Name = "textBox5";
            textBox5.Size = new Size(125, 27);
            textBox5.TabIndex = 13;
            textBox5.TextChanged += textBox5_TextChanged;
            // 
            // dirSemNoInput
            // 
            dirSemNoInput.AutoSize = true;
            dirSemNoInput.Location = new Point(853, 25);
            dirSemNoInput.Name = "dirSemNoInput";
            dirSemNoInput.Size = new Size(70, 20);
            dirSemNoInput.TabIndex = 14;
            dirSemNoInput.Text = "Semester";
            // 
            // numericUpDown1
            // 
            numericUpDown1.Location = new Point(812, 62);
            numericUpDown1.Maximum = new decimal(new int[] { 8, 0, 0, 0 });
            numericUpDown1.Name = "numericUpDown1";
            numericUpDown1.Size = new Size(150, 27);
            numericUpDown1.TabIndex = 16;
            numericUpDown1.Value = new decimal(new int[] { 1, 0, 0, 0 });
            numericUpDown1.ValueChanged += numericUpDown1_ValueChanged;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(617, 263);
            label4.Name = "label4";
            label4.Size = new Size(0, 20);
            label4.TabIndex = 18;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(617, 259);
            label3.Name = "label3";
            label3.Size = new Size(55, 20);
            label3.TabIndex = 19;
            label3.Text = "Credits";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.Location = new Point(657, 164);
            label5.Name = "label5";
            label5.Size = new Size(217, 38);
            label5.TabIndex = 20;
            label5.Text = "Previous Results";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(636, 303);
            label6.Name = "label6";
            label6.Size = new Size(36, 20);
            label6.TabIndex = 21;
            label6.Text = "GPA";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(659, 213);
            label7.Name = "label7";
            label7.Size = new Size(198, 20);
            label7.TabIndex = 23;
            label7.Text = "(Select Semester No. Above)";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(217, 393);
            label8.Name = "label8";
            label8.Size = new Size(69, 20);
            label8.TabIndex = 24;
            label8.Text = "Category";
            // 
            // textBox8
            // 
            textBox8.Location = new Point(304, 390);
            textBox8.Name = "textBox8";
            textBox8.ReadOnly = true;
            textBox8.Size = new Size(188, 27);
            textBox8.TabIndex = 25;
            textBox8.Text = "N/A";
            // 
            // checkedListBox1
            // 
            checkedListBox1.Enabled = false;
            checkedListBox1.FormattingEnabled = true;
            checkedListBox1.Items.AddRange(new object[] { "Sem     Course   Credit  GP" });
            checkedListBox1.Location = new Point(169, 195);
            checkedListBox1.Name = "checkedListBox1";
            checkedListBox1.Size = new Size(323, 158);
            checkedListBox1.TabIndex = 26;
            checkedListBox1.SelectedIndexChanged += checkedListBox1_SelectedIndexChanged;
            // 
            // button3
            // 
            button3.Location = new Point(503, 195);
            button3.Name = "button3";
            button3.Size = new Size(94, 29);
            button3.TabIndex = 27;
            button3.Text = "Remove";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // numericUpDown2
            // 
            numericUpDown2.DecimalPlaces = 2;
            numericUpDown2.Increment = new decimal(new int[] { 25, 0, 0, 131072 });
            numericUpDown2.Location = new Point(316, 63);
            numericUpDown2.Maximum = new decimal(new int[] { 4, 0, 0, 0 });
            numericUpDown2.Minimum = new decimal(new int[] { 75, 0, 0, 131072 });
            numericUpDown2.Name = "numericUpDown2";
            numericUpDown2.Size = new Size(120, 27);
            numericUpDown2.TabIndex = 28;
            numericUpDown2.Value = new decimal(new int[] { 75, 0, 0, 131072 });
            numericUpDown2.ValueChanged += numericUpDown2_ValueChanged;
            // 
            // numericUpDown3
            // 
            numericUpDown3.DecimalPlaces = 2;
            numericUpDown3.Increment = new decimal(new int[] { 25, 0, 0, 131072 });
            numericUpDown3.Location = new Point(457, 63);
            numericUpDown3.Maximum = new decimal(new int[] { 400, 0, 0, 0 });
            numericUpDown3.Minimum = new decimal(new int[] { 2, 0, 0, 0 });
            numericUpDown3.Name = "numericUpDown3";
            numericUpDown3.Size = new Size(150, 27);
            numericUpDown3.TabIndex = 29;
            numericUpDown3.Value = new decimal(new int[] { 2, 0, 0, 0 });
            numericUpDown3.ValueChanged += numericUpDown3_ValueChanged;
            // 
            // textBox4
            // 
            textBox4.Location = new Point(185, 426);
            textBox4.MaxLength = 4;
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(125, 27);
            textBox4.TabIndex = 32;
            textBox4.TextChanged += textBox4_TextChanged_1;
            // 
            // button4
            // 
            button4.Location = new Point(868, 294);
            button4.Name = "button4";
            button4.Size = new Size(94, 29);
            button4.TabIndex = 33;
            button4.Text = "Add";
            button4.UseVisualStyleBackColor = true;
            button4.Click += button4_Click;
            // 
            // numericUpDown4
            // 
            numericUpDown4.Increment = new decimal(new int[] { 25, 0, 0, 131072 });
            numericUpDown4.Location = new Point(693, 252);
            numericUpDown4.Maximum = new decimal(new int[] { 25, 0, 0, 0 });
            numericUpDown4.Name = "numericUpDown4";
            numericUpDown4.Size = new Size(150, 27);
            numericUpDown4.TabIndex = 34;
            // 
            // numericUpDown5
            // 
            numericUpDown5.DecimalPlaces = 2;
            numericUpDown5.Increment = new decimal(new int[] { 1, 0, 0, 131072 });
            numericUpDown5.Location = new Point(693, 301);
            numericUpDown5.Maximum = new decimal(new int[] { 4, 0, 0, 0 });
            numericUpDown5.Minimum = new decimal(new int[] { 2, 0, 0, 0 });
            numericUpDown5.Name = "numericUpDown5";
            numericUpDown5.Size = new Size(150, 27);
            numericUpDown5.TabIndex = 35;
            numericUpDown5.Value = new decimal(new int[] { 2, 0, 0, 0 });
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(622, 25);
            label9.Name = "label9";
            label9.Size = new Size(155, 20);
            label9.TabIndex = 36;
            label9.Text = "Parameters(GP/ %/ M)";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(484, 25);
            label10.Name = "label10";
            label10.Size = new Size(71, 20);
            label10.TabIndex = 37;
            label10.Text = "Obtained";
            label10.Click += label10_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1013, 465);
            Controls.Add(label10);
            Controls.Add(label9);
            Controls.Add(numericUpDown5);
            Controls.Add(numericUpDown4);
            Controls.Add(button4);
            Controls.Add(textBox4);
            Controls.Add(numericUpDown3);
            Controls.Add(numericUpDown2);
            Controls.Add(button3);
            Controls.Add(checkedListBox1);
            Controls.Add(textBox8);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label3);
            Controls.Add(label4);
            Controls.Add(numericUpDown1);
            Controls.Add(dirSemNoInput);
            Controls.Add(textBox5);
            Controls.Add(CrInput);
            Controls.Add(courseInput);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(button2);
            Controls.Add(comboBox1);
            Controls.Add(button1);
            Controls.Add(textBox1);
            Name = "Form1";
            Text = "Whats your CGPA";
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDown2).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDown3).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDown4).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDown5).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBox1;
        private Button button1;
        private ComboBox comboBox1;
        private Button button2;
        private Label label1;
        private Label label2;
        private Label courseInput;
        private Label CrInput;
        private TextBox textBox5;
        private Label dirSemNoInput;
        private NumericUpDown numericUpDown1;
        private Label label4;
        private Label label3;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
        private TextBox textBox8;
        private CheckedListBox checkedListBox1;
        private Button button3;
        private NumericUpDown numericUpDown2;
        private NumericUpDown numericUpDown3;
        private TextBox textBox4;
        private Button button4;
        private NumericUpDown numericUpDown4;
        private NumericUpDown numericUpDown5;
        private Label label9;
        private Label label10;
    }
}
