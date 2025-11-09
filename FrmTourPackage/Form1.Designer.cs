namespace FrmTourPackage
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
            EndDate = new TextBox();
            PricePerPerson = new TextBox();
            StartDate = new TextBox();
            Duration = new TextBox();
            Destination = new TextBox();
            PackageName = new TextBox();
            saveBtn = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            SuspendLayout();
            // 
            // EndDate
            // 
            EndDate.Location = new Point(160, 235);
            EndDate.Name = "EndDate";
            EndDate.Size = new Size(277, 23);
            EndDate.TabIndex = 0;
            // 
            // PricePerPerson
            // 
            PricePerPerson.Location = new Point(160, 144);
            PricePerPerson.Name = "PricePerPerson";
            PricePerPerson.Size = new Size(277, 23);
            PricePerPerson.TabIndex = 1;
            // 
            // StartDate
            // 
            StartDate.Location = new Point(160, 189);
            StartDate.Name = "StartDate";
            StartDate.Size = new Size(277, 23);
            StartDate.TabIndex = 2;
            // 
            // Duration
            // 
            Duration.Location = new Point(160, 99);
            Duration.Name = "Duration";
            Duration.Size = new Size(277, 23);
            Duration.TabIndex = 3;
            // 
            // Destination
            // 
            Destination.Location = new Point(160, 56);
            Destination.Name = "Destination";
            Destination.Size = new Size(277, 23);
            Destination.TabIndex = 4;
            // 
            // PackageName
            // 
            PackageName.Location = new Point(160, 12);
            PackageName.Name = "PackageName";
            PackageName.Size = new Size(277, 23);
            PackageName.TabIndex = 5;
            // 
            // saveBtn
            // 
            saveBtn.BackColor = SystemColors.GrayText;
            saveBtn.ForeColor = SystemColors.ActiveCaptionText;
            saveBtn.Location = new Point(334, 297);
            saveBtn.Name = "saveBtn";
            saveBtn.Size = new Size(103, 41);
            saveBtn.TabIndex = 6;
            saveBtn.Text = "Save";
            saveBtn.UseVisualStyleBackColor = false;
            saveBtn.Click += saveBtn_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = SystemColors.ControlText;
            label1.Location = new Point(40, 20);
            label1.Name = "label1";
            label1.Size = new Size(86, 15);
            label1.TabIndex = 7;
            label1.Text = "Package Name";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = SystemColors.ControlText;
            label2.Location = new Point(40, 64);
            label2.Name = "label2";
            label2.Size = new Size(67, 15);
            label2.TabIndex = 8;
            label2.Text = "Destination";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = SystemColors.ControlText;
            label3.Location = new Point(40, 107);
            label3.Name = "label3";
            label3.Size = new Size(53, 15);
            label3.TabIndex = 9;
            label3.Text = "Duration";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = SystemColors.ControlText;
            label4.Location = new Point(40, 152);
            label4.Name = "label4";
            label4.Size = new Size(92, 15);
            label4.TabIndex = 10;
            label4.Text = "Price Per Person";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = SystemColors.ControlText;
            label5.Location = new Point(40, 197);
            label5.Name = "label5";
            label5.Size = new Size(58, 15);
            label5.TabIndex = 11;
            label5.Text = "Start Date";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.BackColor = SystemColors.ControlText;
            label6.Location = new Point(40, 243);
            label6.Name = "label6";
            label6.Size = new Size(54, 15);
            label6.TabIndex = 12;
            label6.Text = "End Date";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.GradientActiveCaption;
            ClientSize = new Size(492, 364);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(saveBtn);
            Controls.Add(PackageName);
            Controls.Add(Destination);
            Controls.Add(Duration);
            Controls.Add(StartDate);
            Controls.Add(PricePerPerson);
            Controls.Add(EndDate);
            ForeColor = SystemColors.AppWorkspace;
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox EndDate;
        private TextBox PricePerPerson;
        private TextBox StartDate;
        private TextBox Duration;
        private TextBox Destination;
        private TextBox PackageName;
        private Button saveBtn;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
    }
}
