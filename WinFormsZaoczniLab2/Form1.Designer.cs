namespace WinFormsZaoczniLab2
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
            buttonOK = new Button();
            labelStatus = new Label();
            textBoxName = new TextBox();
            label1 = new Label();
            dateTimeDateBirth = new DateTimePicker();
            label2 = new Label();
            textBoxSurname = new TextBox();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            textBoxIndexNumber = new TextBox();
            numericUpDownHeight = new NumericUpDown();
            numericUpDownMark = new NumericUpDown();
            buttonSave = new Button();
            ((System.ComponentModel.ISupportInitialize)numericUpDownHeight).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownMark).BeginInit();
            SuspendLayout();
            // 
            // buttonOK
            // 
            buttonOK.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            buttonOK.Location = new Point(617, 126);
            buttonOK.Name = "buttonOK";
            buttonOK.Size = new Size(75, 23);
            buttonOK.Text = "OK";
            buttonOK.UseVisualStyleBackColor = true;
            buttonOK.Click += buttonOK_Click;
            // 
            // labelStatus
            // 
            labelStatus.AutoSize = true;
            labelStatus.Location = new Point(12, 776);
            labelStatus.Name = "labelStatus";
            labelStatus.Size = new Size(64, 15);
            labelStatus.Text = "labelStatus";
         
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(35, 135);
            label2.Name = "label2";
            label2.Size = new Size(86, 15);
            label2.Text = "Data urodzenia";
            // 
            // textBoxSurname
            // 
            textBoxSurname.Location = new Point(138, 45);
            textBoxSurname.Name = "textBoxSurname";
            textBoxSurname.Size = new Size(199, 23);
            textBoxSurname.TabIndex = 0;
            // 
            // textBoxName
            // 
            textBoxName.Location = new Point(139, 87);
            textBoxName.Name = "textBoxName";
            textBoxName.Size = new Size(199, 23);
            textBoxName.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(35, 87);
            label1.Name = "label1";
            label1.Size = new Size(30, 15);
            label1.TabIndex = 3;
            label1.Text = "Imie";
            // 
            // dateTimeDateBirth
            // 
            dateTimeDateBirth.Location = new Point(138, 135);
            dateTimeDateBirth.Name = "dateTimeDateBirth";
            dateTimeDateBirth.Size = new Size(200, 23);
            dateTimeDateBirth.TabIndex = 4;
            // 
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(35, 45);
            label3.Name = "label3";
            label3.Size = new Size(57, 15);
            label3.TabIndex = 7;
            label3.Text = "Nazwisko";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(35, 176);
            label4.Name = "label4";
            label4.Size = new Size(88, 15);
            label4.TabIndex = 8;
            label4.Text = "Numer Indeksu";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(35, 210);
            label5.Name = "label5";
            label5.Size = new Size(43, 15);
            label5.TabIndex = 9;
            label5.Text = "Wzrost";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(35, 245);
            label6.Name = "label6";
            label6.Size = new Size(92, 15);
            label6.TabIndex = 10;
            label6.Text = "Ocena końcowa";
            // 
            // textBoxIndexNumber
            // 
            textBoxIndexNumber.Location = new Point(139, 176);
            textBoxIndexNumber.Name = "textBoxIndexNumber";
            textBoxIndexNumber.Size = new Size(198, 23);
            textBoxIndexNumber.TabIndex = 11;
            // 
            // numericUpDownHeight
            // 
            numericUpDownHeight.Location = new Point(139, 210);
            numericUpDownHeight.Name = "numericUpDownHeight";
            numericUpDownHeight.Size = new Size(198, 23);
            numericUpDownHeight.TabIndex = 12;
            // 
            // numericUpDownMark
            // 
            numericUpDownMark.Location = new Point(139, 245);
            numericUpDownMark.Name = "numericUpDownMark";
            numericUpDownMark.Size = new Size(199, 23);
            numericUpDownMark.TabIndex = 13;
            // 
            // buttonSave
            // 
            buttonSave.Location = new Point(112, 295);
            buttonSave.Name = "buttonSave";
            buttonSave.Size = new Size(75, 23);
            buttonSave.TabIndex = 14;
            buttonSave.Text = "Zapisz";
            buttonSave.UseVisualStyleBackColor = true;
            buttonSave.Click += buttonSave_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1000, 800);
            Controls.Add(buttonSave);
            Controls.Add(numericUpDownMark);
            Controls.Add(numericUpDownHeight);
            Controls.Add(textBoxIndexNumber);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(textBoxSurname);
            Controls.Add(label2);
            Controls.Add(dateTimeDateBirth);
            Controls.Add(label1);
            Controls.Add(textBoxName);
            Controls.Add(labelStatus);
            Controls.Add(buttonOK);
            Name = "Form1";
            Text = "Aplikacja studentow zaocznych";
            ((System.ComponentModel.ISupportInitialize)numericUpDownHeight).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownMark).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button buttonOK;
        private Label labelStatus;
        private Label label1;
        private TextBox textBoxSurname;
        private TextBox textBoxName;
        private DateTimePicker dateTimeDateBirth;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private TextBox textBoxIndexNumber;
        private NumericUpDown numericUpDownHeight;
        private NumericUpDown numericUpDownMark;
        private Button buttonSave;
    }
}
