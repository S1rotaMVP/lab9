namespace lab9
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
            groupBox1 = new GroupBox();
            rbMath = new RadioButton();
            rbPhysics = new RadioButton();
            rbProgramming = new RadioButton();
            chbReadFromFile = new CheckBox();
            txtGrades = new TextBox();
            btnCalculate = new Button();
            lblResult = new Label();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(rbProgramming);
            groupBox1.Controls.Add(rbPhysics);
            groupBox1.Controls.Add(rbMath);
            groupBox1.Location = new Point(211, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(373, 159);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Оберіть предмет";
            // 
            // rbMath
            // 
            rbMath.AutoSize = true;
            rbMath.Location = new Point(6, 26);
            rbMath.Name = "rbMath";
            rbMath.Size = new Size(114, 24);
            rbMath.TabIndex = 0;
            rbMath.TabStop = true;
            rbMath.Text = "Математика";
            rbMath.UseVisualStyleBackColor = true;
            // 
            // rbPhysics
            // 
            rbPhysics.AutoSize = true;
            rbPhysics.Location = new Point(129, 26);
            rbPhysics.Name = "rbPhysics";
            rbPhysics.Size = new Size(76, 24);
            rbPhysics.TabIndex = 1;
            rbPhysics.TabStop = true;
            rbPhysics.Text = "Фізика";
            rbPhysics.UseVisualStyleBackColor = true;
            // 
            // rbProgramming
            // 
            rbProgramming.AutoSize = true;
            rbProgramming.Location = new Point(221, 26);
            rbProgramming.Name = "rbProgramming";
            rbProgramming.Size = new Size(146, 24);
            rbProgramming.TabIndex = 2;
            rbProgramming.TabStop = true;
            rbProgramming.Text = "Програмування ";
            rbProgramming.UseVisualStyleBackColor = true;
            // 
            // chbReadFromFile
            // 
            chbReadFromFile.AutoSize = true;
            chbReadFromFile.Location = new Point(293, 190);
            chbReadFromFile.Name = "chbReadFromFile";
            chbReadFromFile.Size = new Size(208, 24);
            chbReadFromFile.TabIndex = 1;
            chbReadFromFile.Text = "Зчитувати оцінки з файлу";
            chbReadFromFile.UseVisualStyleBackColor = true;
            chbReadFromFile.CheckedChanged += chbReadFromFile_CheckedChanged;
            // 
            // txtGrades
            // 
            txtGrades.Location = new Point(327, 240);
            txtGrades.Name = "txtGrades";
            txtGrades.Size = new Size(125, 27);
            txtGrades.TabIndex = 2;
            // 
            // btnCalculate
            // 
            btnCalculate.Location = new Point(327, 295);
            btnCalculate.Name = "btnCalculate";
            btnCalculate.Size = new Size(120, 29);
            btnCalculate.TabIndex = 3;
            btnCalculate.Text = "Розрахувати";
            btnCalculate.UseVisualStyleBackColor = true;
            btnCalculate.Click += btnCalculate_Click;
            // 
            // lblResult
            // 
            lblResult.AutoSize = true;
            lblResult.Location = new Point(316, 367);
            lblResult.Name = "lblResult";
            lblResult.Size = new Size(146, 20);
            lblResult.TabIndex = 4;
            lblResult.Text = "Тут буде результат...";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lblResult);
            Controls.Add(btnCalculate);
            Controls.Add(txtGrades);
            Controls.Add(chbReadFromFile);
            Controls.Add(groupBox1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox groupBox1;
        private RadioButton rbProgramming;
        private RadioButton rbPhysics;
        private RadioButton rbMath;
        private CheckBox chbReadFromFile;
        private TextBox txtGrades;
        private Button btnCalculate;
        private Label lblResult;
    }
}
