namespace PharmacyManagement
{
    partial class Transaction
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.label6 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.YesPrescription = new System.Windows.Forms.RadioButton();
            this.NoPrescription = new System.Windows.Forms.RadioButton();
            this.label2 = new System.Windows.Forms.Label();
            this.branded = new System.Windows.Forms.RadioButton();
            this.generic = new System.Windows.Forms.RadioButton();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.InputMedicine = new System.Windows.Forms.TextBox();
            this.Mg = new System.Windows.Forms.TextBox();
            this.quantityTextBox = new System.Windows.Forms.TextBox();
            this.checkoutbtn = new System.Windows.Forms.Button();
            this.BackBtn = new System.Windows.Forms.Button();
            this.AddAnotherMedicine = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.panel1.Controls.Add(this.label6);
            this.panel1.Location = new System.Drawing.Point(-17, -22);
            this.panel1.Margin = new System.Windows.Forms.Padding(4);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1887, 138);
            this.panel1.TabIndex = 0;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 39.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(33, 38);
            this.label6.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(369, 76);
            this.label6.TabIndex = 0;
            this.label6.Text = "Add to Cart";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(16, 192);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(311, 29);
            this.label1.TabIndex = 1;
            this.label1.Text = "Do you have a Prescription?";
            // 
            // YesPrescription
            // 
            this.YesPrescription.AutoSize = true;
            this.YesPrescription.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.YesPrescription.Location = new System.Drawing.Point(460, 192);
            this.YesPrescription.Margin = new System.Windows.Forms.Padding(4);
            this.YesPrescription.Name = "YesPrescription";
            this.YesPrescription.Size = new System.Drawing.Size(67, 29);
            this.YesPrescription.TabIndex = 2;
            this.YesPrescription.TabStop = true;
            this.YesPrescription.Text = "Yes";
            this.YesPrescription.UseVisualStyleBackColor = true;
            this.YesPrescription.CheckedChanged += new System.EventHandler(this.YesPrescription_CheckedChanged);
            // 
            // NoPrescription
            // 
            this.NoPrescription.AutoSize = true;
            this.NoPrescription.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.NoPrescription.Location = new System.Drawing.Point(729, 192);
            this.NoPrescription.Margin = new System.Windows.Forms.Padding(4);
            this.NoPrescription.Name = "NoPrescription";
            this.NoPrescription.Size = new System.Drawing.Size(58, 29);
            this.NoPrescription.TabIndex = 3;
            this.NoPrescription.TabStop = true;
            this.NoPrescription.Text = "No";
            this.NoPrescription.UseVisualStyleBackColor = true;
            this.NoPrescription.CheckedChanged += new System.EventHandler(this.NoPrescription_CheckedChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(16, 261);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(228, 29);
            this.label2.TabIndex = 4;
            this.label2.Text = "Input your Medicine:";
            // 
            // branded
            // 
            this.branded.AutoSize = true;
            this.branded.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.branded.Location = new System.Drawing.Point(333, 321);
            this.branded.Margin = new System.Windows.Forms.Padding(4);
            this.branded.Name = "branded";
            this.branded.Size = new System.Drawing.Size(107, 29);
            this.branded.TabIndex = 6;
            this.branded.TabStop = true;
            this.branded.Text = "Branded";
            this.branded.UseVisualStyleBackColor = true;
            this.branded.CheckedChanged += new System.EventHandler(this.branded_CheckedChanged);
            // 
            // generic
            // 
            this.generic.AutoSize = true;
            this.generic.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.generic.Location = new System.Drawing.Point(147, 322);
            this.generic.Margin = new System.Windows.Forms.Padding(4);
            this.generic.Name = "generic";
            this.generic.Size = new System.Drawing.Size(101, 29);
            this.generic.TabIndex = 5;
            this.generic.TabStop = true;
            this.generic.Text = "Generic";
            this.generic.UseVisualStyleBackColor = true;
            this.generic.CheckedChanged += new System.EventHandler(this.generic_CheckedChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(16, 321);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(93, 29);
            this.label3.TabIndex = 7;
            this.label3.Text = "Quality:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(749, 257);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(53, 29);
            this.label4.TabIndex = 8;
            this.label4.Text = "Mg:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(1075, 261);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(106, 29);
            this.label5.TabIndex = 9;
            this.label5.Text = "Quantity:";
            // 
            // InputMedicine
            // 
            this.InputMedicine.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.InputMedicine.Location = new System.Drawing.Point(284, 256);
            this.InputMedicine.Margin = new System.Windows.Forms.Padding(4);
            this.InputMedicine.Name = "InputMedicine";
            this.InputMedicine.Size = new System.Drawing.Size(392, 30);
            this.InputMedicine.TabIndex = 10;
            this.InputMedicine.TextChanged += new System.EventHandler(this.InputMedicine_TextChanged);
            // 
            // Mg
            // 
            this.Mg.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Mg.Location = new System.Drawing.Point(819, 256);
            this.Mg.Margin = new System.Windows.Forms.Padding(4);
            this.Mg.Name = "Mg";
            this.Mg.Size = new System.Drawing.Size(144, 30);
            this.Mg.TabIndex = 11;
            this.Mg.TextChanged += new System.EventHandler(this.Mg_TextChanged);
            // 
            // quantityTextBox
            // 
            this.quantityTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.quantityTextBox.Location = new System.Drawing.Point(1211, 256);
            this.quantityTextBox.Margin = new System.Windows.Forms.Padding(4);
            this.quantityTextBox.Name = "quantityTextBox";
            this.quantityTextBox.Size = new System.Drawing.Size(144, 30);
            this.quantityTextBox.TabIndex = 12;
            this.quantityTextBox.TextChanged += new System.EventHandler(this.quantity_TextChanged);
            // 
            // checkoutbtn
            // 
            this.checkoutbtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.checkoutbtn.Location = new System.Drawing.Point(527, 454);
            this.checkoutbtn.Margin = new System.Windows.Forms.Padding(4);
            this.checkoutbtn.Name = "checkoutbtn";
            this.checkoutbtn.Size = new System.Drawing.Size(244, 69);
            this.checkoutbtn.TabIndex = 13;
            this.checkoutbtn.Text = "CHECK OUT";
            this.checkoutbtn.UseVisualStyleBackColor = true;
            this.checkoutbtn.Click += new System.EventHandler(this.checkoutbtn_Click);
            // 
            // BackBtn
            // 
            this.BackBtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BackBtn.Location = new System.Drawing.Point(819, 454);
            this.BackBtn.Margin = new System.Windows.Forms.Padding(4);
            this.BackBtn.Name = "BackBtn";
            this.BackBtn.Size = new System.Drawing.Size(165, 69);
            this.BackBtn.TabIndex = 14;
            this.BackBtn.Text = "Back";
            this.BackBtn.UseVisualStyleBackColor = true;
            this.BackBtn.Click += new System.EventHandler(this.BackBtn_Click);
            // 
            // AddAnotherMedicine
            // 
            this.AddAnotherMedicine.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.AddAnotherMedicine.Location = new System.Drawing.Point(284, 454);
            this.AddAnotherMedicine.Margin = new System.Windows.Forms.Padding(4);
            this.AddAnotherMedicine.Name = "AddAnotherMedicine";
            this.AddAnotherMedicine.Size = new System.Drawing.Size(223, 69);
            this.AddAnotherMedicine.TabIndex = 15;
            this.AddAnotherMedicine.Text = "Add Medicine";
            this.AddAnotherMedicine.UseVisualStyleBackColor = true;
            this.AddAnotherMedicine.Click += new System.EventHandler(this.AddAnotherMedicine_Click);
            // 
            // Transaction
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(1428, 555);
            this.Controls.Add(this.AddAnotherMedicine);
            this.Controls.Add(this.BackBtn);
            this.Controls.Add(this.checkoutbtn);
            this.Controls.Add(this.quantityTextBox);
            this.Controls.Add(this.Mg);
            this.Controls.Add(this.InputMedicine);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.branded);
            this.Controls.Add(this.generic);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.NoPrescription);
            this.Controls.Add(this.YesPrescription);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.panel1);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "Transaction";
            this.Text = "Transaction";
            this.Load += new System.EventHandler(this.Transaction_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.RadioButton YesPrescription;
        private System.Windows.Forms.RadioButton NoPrescription;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.RadioButton branded;
        private System.Windows.Forms.RadioButton generic;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox InputMedicine;
        private System.Windows.Forms.TextBox Mg;
        private System.Windows.Forms.TextBox quantityTextBox;
        private System.Windows.Forms.Button checkoutbtn;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Button BackBtn;
        private System.Windows.Forms.Button AddAnotherMedicine;
    }
}