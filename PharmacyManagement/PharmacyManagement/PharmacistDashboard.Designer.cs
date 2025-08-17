
namespace PharmacyManagement
{
    partial class PharmacistDashboard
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.RecListBtn = new System.Windows.Forms.Button();
            this.InvBtn = new System.Windows.Forms.Button();
            this.CosSalesBtn = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 26.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(16, 48);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(466, 52);
            this.label1.TabIndex = 2;
            this.label1.Text = "Pharmacist Dashboard";
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.panel1.Controls.Add(this.RecListBtn);
            this.panel1.Controls.Add(this.InvBtn);
            this.panel1.Controls.Add(this.CosSalesBtn);
            this.panel1.Location = new System.Drawing.Point(0, 112);
            this.panel1.Margin = new System.Windows.Forms.Padding(4);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1068, 447);
            this.panel1.TabIndex = 3;
            // 
            // RecListBtn
            // 
            this.RecListBtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.RecListBtn.Location = new System.Drawing.Point(33, 234);
            this.RecListBtn.Margin = new System.Windows.Forms.Padding(4);
            this.RecListBtn.Name = "RecListBtn";
            this.RecListBtn.Size = new System.Drawing.Size(223, 69);
            this.RecListBtn.TabIndex = 18;
            this.RecListBtn.Text = "Recieving List";
            this.RecListBtn.UseVisualStyleBackColor = true;
            this.RecListBtn.Click += new System.EventHandler(this.RecListBtn_Click);
            // 
            // InvBtn
            // 
            this.InvBtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.InvBtn.Location = new System.Drawing.Point(33, 133);
            this.InvBtn.Margin = new System.Windows.Forms.Padding(4);
            this.InvBtn.Name = "InvBtn";
            this.InvBtn.Size = new System.Drawing.Size(223, 69);
            this.InvBtn.TabIndex = 17;
            this.InvBtn.Text = "Inventory";
            this.InvBtn.UseVisualStyleBackColor = true;
            this.InvBtn.Click += new System.EventHandler(this.InvBtn_Click);
            // 
            // CosSalesBtn
            // 
            this.CosSalesBtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CosSalesBtn.Location = new System.Drawing.Point(33, 36);
            this.CosSalesBtn.Margin = new System.Windows.Forms.Padding(4);
            this.CosSalesBtn.Name = "CosSalesBtn";
            this.CosSalesBtn.Size = new System.Drawing.Size(223, 69);
            this.CosSalesBtn.TabIndex = 16;
            this.CosSalesBtn.Text = "Customer Sales";
            this.CosSalesBtn.UseVisualStyleBackColor = true;
            this.CosSalesBtn.Click += new System.EventHandler(this.CosSalesBtn_Click);
            // 
            // PharmacistDashboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.ClientSize = new System.Drawing.Size(1067, 554);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.label1);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "PharmacistDashboard";
            this.Text = "PharmacistDashboard";
            this.Load += new System.EventHandler(this.PharmacistDashboard_Load);
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button RecListBtn;
        private System.Windows.Forms.Button InvBtn;
        private System.Windows.Forms.Button CosSalesBtn;
    }
}