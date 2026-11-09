namespace LencoDosNamorados
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código gerado pelo Windows Form Designer

        private void InitializeComponent()
        {
            this.btnComecar = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnComecar
            // 
            this.btnComecar.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.btnComecar.BackColor = System.Drawing.Color.FromArgb(200, 40, 50);
            this.btnComecar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnComecar.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnComecar.FlatAppearance.BorderSize = 2;
            this.btnComecar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnComecar.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.btnComecar.ForeColor = System.Drawing.Color.White;
            this.btnComecar.Location = new System.Drawing.Point(300, 340);
            this.btnComecar.Name = "btnComecar";
            this.btnComecar.Size = new System.Drawing.Size(200, 56);
            this.btnComecar.TabIndex = 1;
            this.btnComecar.Text = "Começar";
            this.btnComecar.UseVisualStyleBackColor = false;
            this.btnComecar.Click += new System.EventHandler(this.btnComecar_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnComecar);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Lenço dos Namorados";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnComecar;
    }
}
