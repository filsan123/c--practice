namespace EXAMPLE1_AFTERMIDTERN
{
    partial class Form1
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
            this.label1 = new System.Windows.Forms.Label();
            this.lblprogramming = new System.Windows.Forms.Label();
            this.lbldatabase = new System.Windows.Forms.Label();
            this.lblnetworking = new System.Windows.Forms.Label();
            this.txtstudentname = new System.Windows.Forms.TextBox();
            this.txtprogramming = new System.Windows.Forms.TextBox();
            this.txtdatabase = new System.Windows.Forms.TextBox();
            this.txtnetworking = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.lblStatus = new System.Windows.Forms.Label();
            this.lblGrade = new System.Windows.Forms.Label();
            this.lblAverage = new System.Windows.Forms.Label();
            this.lblTotal = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.Location = new System.Drawing.Point(39, 30);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(100, 23);
            this.label1.TabIndex = 0;
            this.label1.Text = "studentname";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // lblprogramming
            // 
            this.lblprogramming.Location = new System.Drawing.Point(39, 71);
            this.lblprogramming.Name = "lblprogramming";
            this.lblprogramming.Size = new System.Drawing.Size(139, 37);
            this.lblprogramming.TabIndex = 1;
            this.lblprogramming.Text = " programming:";
            // 
            // lbldatabase
            // 
            this.lbldatabase.Location = new System.Drawing.Point(39, 108);
            this.lbldatabase.Name = "lbldatabase";
            this.lbldatabase.Size = new System.Drawing.Size(100, 23);
            this.lbldatabase.TabIndex = 2;
            this.lbldatabase.Text = "database:";
            // 
            // lblnetworking
            // 
            this.lblnetworking.Location = new System.Drawing.Point(39, 148);
            this.lblnetworking.Name = "lblnetworking";
            this.lblnetworking.Size = new System.Drawing.Size(164, 26);
            this.lblnetworking.TabIndex = 3;
            this.lblnetworking.Text = " networking ";
            // 
            // txtstudentname
            // 
            this.txtstudentname.Location = new System.Drawing.Point(222, 24);
            this.txtstudentname.Name = "txtstudentname";
            this.txtstudentname.Size = new System.Drawing.Size(185, 26);
            this.txtstudentname.TabIndex = 4;
            this.txtstudentname.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // txtprogramming
            // 
            this.txtprogramming.Location = new System.Drawing.Point(222, 65);
            this.txtprogramming.Name = "txtprogramming";
            this.txtprogramming.Size = new System.Drawing.Size(185, 26);
            this.txtprogramming.TabIndex = 5;
            this.txtprogramming.TextChanged += new System.EventHandler(this.textBox2_TextChanged);
            // 
            // txtdatabase
            // 
            this.txtdatabase.Location = new System.Drawing.Point(222, 105);
            this.txtdatabase.Name = "txtdatabase";
            this.txtdatabase.Size = new System.Drawing.Size(180, 26);
            this.txtdatabase.TabIndex = 6;
            // 
            // txtnetworking
            // 
            this.txtnetworking.Location = new System.Drawing.Point(222, 148);
            this.txtnetworking.Name = "txtnetworking";
            this.txtnetworking.Size = new System.Drawing.Size(177, 26);
            this.txtnetworking.TabIndex = 7;
            // 
            // label5
            // 
            this.label5.Location = new System.Drawing.Point(21, 13);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(100, 23);
            this.label5.TabIndex = 8;
            this.label5.Text = "Total Marks:";
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.lblStatus);
            this.panel1.Controls.Add(this.lblGrade);
            this.panel1.Controls.Add(this.lblAverage);
            this.panel1.Controls.Add(this.lblTotal);
            this.panel1.Controls.Add(this.label8);
            this.panel1.Controls.Add(this.label7);
            this.panel1.Controls.Add(this.label6);
            this.panel1.Controls.Add(this.label5);
            this.panel1.Location = new System.Drawing.Point(57, 254);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(536, 184);
            this.panel1.TabIndex = 9;
            // 
            // lblStatus
            // 
            this.lblStatus.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.lblStatus.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblStatus.Location = new System.Drawing.Point(225, 122);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(207, 23);
            this.lblStatus.TabIndex = 15;
            this.lblStatus.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // lblGrade
            // 
            this.lblGrade.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.lblGrade.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblGrade.Location = new System.Drawing.Point(225, 85);
            this.lblGrade.Name = "lblGrade";
            this.lblGrade.Size = new System.Drawing.Size(207, 23);
            this.lblGrade.TabIndex = 14;
            // 
            // lblAverage
            // 
            this.lblAverage.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.lblAverage.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblAverage.Location = new System.Drawing.Point(227, 49);
            this.lblAverage.Name = "lblAverage";
            this.lblAverage.Size = new System.Drawing.Size(207, 27);
            this.lblAverage.TabIndex = 13;
            // 
            // lblTotal
            // 
            this.lblTotal.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.lblTotal.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblTotal.Location = new System.Drawing.Point(233, 13);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(207, 23);
            this.lblTotal.TabIndex = 12;
            // 
            // label8
            // 
            this.label8.Location = new System.Drawing.Point(21, 122);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(125, 33);
            this.label8.TabIndex = 11;
            this.label8.Text = "Result Status";
            // 
            // label7
            // 
            this.label7.Location = new System.Drawing.Point(21, 81);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(100, 23);
            this.label7.TabIndex = 10;
            this.label7.Text = "Grade:";
            // 
            // label6
            // 
            this.label6.Location = new System.Drawing.Point(21, 48);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(115, 28);
            this.label6.TabIndex = 9;
            this.label6.Text = "Average:";
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(206, 206);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(213, 42);
            this.button1.TabIndex = 16;
            this.button1.Text = "Calculate";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.txtnetworking);
            this.Controls.Add(this.txtdatabase);
            this.Controls.Add(this.txtprogramming);
            this.Controls.Add(this.txtstudentname);
            this.Controls.Add(this.lblnetworking);
            this.Controls.Add(this.lbldatabase);
            this.Controls.Add(this.lblprogramming);
            this.Controls.Add(this.label1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Name = "Form1";
            this.Text = "Form1";
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblprogramming;
        private System.Windows.Forms.Label lbldatabase;
        private System.Windows.Forms.Label lblnetworking;
        private System.Windows.Forms.TextBox txtstudentname;
        private System.Windows.Forms.TextBox txtprogramming;
        private System.Windows.Forms.TextBox txtdatabase;
        private System.Windows.Forms.TextBox txtnetworking;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Label lblGrade;
        private System.Windows.Forms.Label lblAverage;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Button button1;
    }
}

