namespace LencoDosNamorados
{
    partial class FormAssistente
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

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.tabPassos = new System.Windows.Forms.TabControl();
            this.tabIdioma = new System.Windows.Forms.TabPage();
            this.lblIdioma = new System.Windows.Forms.Label();
            this.tabModelo = new System.Windows.Forms.TabPage();
            this.lblModelo = new System.Windows.Forms.Label();
            this.tabMensagem = new System.Windows.Forms.TabPage();
            this.lblPara = new System.Windows.Forms.Label();
            this.txtPara = new System.Windows.Forms.TextBox();
            this.lblDe = new System.Windows.Forms.Label();
            this.txtDe = new System.Windows.Forms.TextBox();
            this.lblTexto = new System.Windows.Forms.Label();
            this.txtTexto = new System.Windows.Forms.TextBox();
            this.tabAssinatura = new System.Windows.Forms.TabPage();
            this.lblAssinatura = new System.Windows.Forms.Label();
            this.tabPrevisualizacao = new System.Windows.Forms.TabPage();
            this.lblPrevisualizacao = new System.Windows.Forms.Label();
            this.tabExportar = new System.Windows.Forms.TabPage();
            this.lblExportar = new System.Windows.Forms.Label();
            this.btnAnterior = new System.Windows.Forms.Button();
            this.btnSeguinte = new System.Windows.Forms.Button();
            this.tabPassos.SuspendLayout();
            this.tabIdioma.SuspendLayout();
            this.tabModelo.SuspendLayout();
            this.tabMensagem.SuspendLayout();
            this.tabAssinatura.SuspendLayout();
            this.tabPrevisualizacao.SuspendLayout();
            this.tabExportar.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabPassos
            // 
            this.tabPassos.Controls.Add(this.tabIdioma);
            this.tabPassos.Controls.Add(this.tabModelo);
            this.tabPassos.Controls.Add(this.tabMensagem);
            this.tabPassos.Controls.Add(this.tabAssinatura);
            this.tabPassos.Controls.Add(this.tabPrevisualizacao);
            this.tabPassos.Controls.Add(this.tabExportar);
            this.tabPassos.Location = new System.Drawing.Point(18, 20);
            this.tabPassos.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.tabPassos.Name = "tabPassos";
            this.tabPassos.SelectedIndex = 0;
            this.tabPassos.Size = new System.Drawing.Size(564, 273);
            this.tabPassos.TabIndex = 0;
            this.tabPassos.Selecting += new System.Windows.Forms.TabControlCancelEventHandler(this.tabPassos_Selecting);
            // 
            // tabIdioma
            // 
            this.tabIdioma.Controls.Add(this.lblIdioma);
            this.tabIdioma.Location = new System.Drawing.Point(4, 22);
            this.tabIdioma.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.tabIdioma.Name = "tabIdioma";
            this.tabIdioma.Padding = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.tabIdioma.Size = new System.Drawing.Size(556, 247);
            this.tabIdioma.TabIndex = 0;
            this.tabIdioma.Text = "2 · Idioma";
            this.tabIdioma.UseVisualStyleBackColor = true;
            this.tabIdioma.Click += new System.EventHandler(this.tabIdioma_Click);
            // 
            // lblIdioma
            // 
            this.lblIdioma.AutoSize = true;
            this.lblIdioma.Location = new System.Drawing.Point(15, 16);
            this.lblIdioma.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblIdioma.Name = "lblIdioma";
            this.lblIdioma.Size = new System.Drawing.Size(134, 13);
            this.lblIdioma.TabIndex = 0;
            this.lblIdioma.Text = "Passo 2: Escolher o idioma";
            // 
            // tabModelo
            // 
            this.tabModelo.Controls.Add(this.lblModelo);
            this.tabModelo.Location = new System.Drawing.Point(4, 22);
            this.tabModelo.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.tabModelo.Name = "tabModelo";
            this.tabModelo.Padding = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.tabModelo.Size = new System.Drawing.Size(556, 247);
            this.tabModelo.TabIndex = 1;
            this.tabModelo.Text = "3 · Modelo";
            this.tabModelo.UseVisualStyleBackColor = true;
            // 
            // lblModelo
            // 
            this.lblModelo.AutoSize = true;
            this.lblModelo.Location = new System.Drawing.Point(15, 16);
            this.lblModelo.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblModelo.Name = "lblModelo";
            this.lblModelo.Size = new System.Drawing.Size(130, 13);
            this.lblModelo.TabIndex = 0;
            this.lblModelo.Text = "Passo 3: Escolher o lenço";
            // 
            // tabMensagem
            // 
            this.tabMensagem.Controls.Add(this.lblPara);
            this.tabMensagem.Controls.Add(this.txtPara);
            this.tabMensagem.Controls.Add(this.lblDe);
            this.tabMensagem.Controls.Add(this.txtDe);
            this.tabMensagem.Controls.Add(this.lblTexto);
            this.tabMensagem.Controls.Add(this.txtTexto);
            this.tabMensagem.Location = new System.Drawing.Point(4, 22);
            this.tabMensagem.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.tabMensagem.Name = "tabMensagem";
            this.tabMensagem.Padding = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.tabMensagem.Size = new System.Drawing.Size(556, 247);
            this.tabMensagem.TabIndex = 2;
            this.tabMensagem.Text = "4 · Mensagem";
            this.tabMensagem.UseVisualStyleBackColor = true;
            // 
            // lblPara
            // 
            this.lblPara.AutoSize = true;
            this.lblPara.Location = new System.Drawing.Point(15, 16);
            this.lblPara.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblPara.Name = "lblPara";
            this.lblPara.Size = new System.Drawing.Size(32, 13);
            this.lblPara.TabIndex = 0;
            this.lblPara.Text = "Para:";
            // 
            // txtPara
            // 
            this.txtPara.Location = new System.Drawing.Point(60, 14);
            this.txtPara.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtPara.Name = "txtPara";
            this.txtPara.Size = new System.Drawing.Size(226, 20);
            this.txtPara.TabIndex = 1;
            // 
            // lblDe
            // 
            this.lblDe.AutoSize = true;
            this.lblDe.Location = new System.Drawing.Point(15, 49);
            this.lblDe.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblDe.Name = "lblDe";
            this.lblDe.Size = new System.Drawing.Size(24, 13);
            this.lblDe.TabIndex = 2;
            this.lblDe.Text = "De:";
            // 
            // txtDe
            // 
            this.txtDe.Location = new System.Drawing.Point(60, 46);
            this.txtDe.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtDe.Name = "txtDe";
            this.txtDe.Size = new System.Drawing.Size(226, 20);
            this.txtDe.TabIndex = 3;
            // 
            // lblTexto
            // 
            this.lblTexto.AutoSize = true;
            this.lblTexto.Location = new System.Drawing.Point(15, 81);
            this.lblTexto.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblTexto.Name = "lblTexto";
            this.lblTexto.Size = new System.Drawing.Size(62, 13);
            this.lblTexto.TabIndex = 4;
            this.lblTexto.Text = "Mensagem:";
            // 
            // txtTexto
            // 
            this.txtTexto.Location = new System.Drawing.Point(60, 102);
            this.txtTexto.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtTexto.Multiline = true;
            this.txtTexto.Name = "txtTexto";
            this.txtTexto.Size = new System.Drawing.Size(376, 98);
            this.txtTexto.TabIndex = 5;
            // 
            // tabAssinatura
            // 
            this.tabAssinatura.Controls.Add(this.lblAssinatura);
            this.tabAssinatura.Location = new System.Drawing.Point(4, 22);
            this.tabAssinatura.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.tabAssinatura.Name = "tabAssinatura";
            this.tabAssinatura.Padding = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.tabAssinatura.Size = new System.Drawing.Size(556, 247);
            this.tabAssinatura.TabIndex = 5;
            this.tabAssinatura.Text = "4 · Assinatura";
            this.tabAssinatura.UseVisualStyleBackColor = true;
            // 
            // lblAssinatura
            // 
            this.lblAssinatura.AutoSize = true;
            this.lblAssinatura.Location = new System.Drawing.Point(15, 16);
            this.lblAssinatura.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblAssinatura.Name = "lblAssinatura";
            this.lblAssinatura.Size = new System.Drawing.Size(130, 13);
            this.lblAssinatura.TabIndex = 0;
            this.lblAssinatura.Text = "Passo 4: Assinatura";
            // 
            // tabPrevisualizacao
            // 
            this.tabPrevisualizacao.Controls.Add(this.lblPrevisualizacao);
            this.tabPrevisualizacao.Location = new System.Drawing.Point(4, 22);
            this.tabPrevisualizacao.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.tabPrevisualizacao.Name = "tabPrevisualizacao";
            this.tabPrevisualizacao.Padding = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.tabPrevisualizacao.Size = new System.Drawing.Size(556, 247);
            this.tabPrevisualizacao.TabIndex = 3;
            this.tabPrevisualizacao.Text = "5 · Pré-visualização";
            this.tabPrevisualizacao.UseVisualStyleBackColor = true;
            // 
            // lblPrevisualizacao
            // 
            this.lblPrevisualizacao.AutoSize = true;
            this.lblPrevisualizacao.Location = new System.Drawing.Point(15, 16);
            this.lblPrevisualizacao.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblPrevisualizacao.Name = "lblPrevisualizacao";
            this.lblPrevisualizacao.Size = new System.Drawing.Size(107, 13);
            this.lblPrevisualizacao.TabIndex = 0;
            this.lblPrevisualizacao.Text = "Passo 5: Ver o postal";
            // 
            // tabExportar
            // 
            this.tabExportar.Controls.Add(this.lblExportar);
            this.tabExportar.Location = new System.Drawing.Point(4, 22);
            this.tabExportar.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.tabExportar.Name = "tabExportar";
            this.tabExportar.Padding = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.tabExportar.Size = new System.Drawing.Size(556, 247);
            this.tabExportar.TabIndex = 4;
            this.tabExportar.Text = "6 · Exportar";
            this.tabExportar.UseVisualStyleBackColor = true;
            // 
            // lblExportar
            // 
            this.lblExportar.AutoSize = true;
            this.lblExportar.Location = new System.Drawing.Point(15, 16);
            this.lblExportar.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblExportar.Name = "lblExportar";
            this.lblExportar.Size = new System.Drawing.Size(154, 13);
            this.lblExportar.TabIndex = 0;
            this.lblExportar.Text = "Passo 6: Guardar imagem/PDF";
            // 
            // btnAnterior
            // 
            this.btnAnterior.Location = new System.Drawing.Point(18, 306);
            this.btnAnterior.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnAnterior.Name = "btnAnterior";
            this.btnAnterior.Size = new System.Drawing.Size(90, 32);
            this.btnAnterior.TabIndex = 1;
            this.btnAnterior.Text = "Anterior";
            this.btnAnterior.UseVisualStyleBackColor = true;
            this.btnAnterior.Click += new System.EventHandler(this.btnAnterior_Click);
            // 
            // btnSeguinte
            // 
            this.btnSeguinte.Location = new System.Drawing.Point(492, 306);
            this.btnSeguinte.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnSeguinte.Name = "btnSeguinte";
            this.btnSeguinte.Size = new System.Drawing.Size(90, 32);
            this.btnSeguinte.TabIndex = 2;
            this.btnSeguinte.Text = "Seguinte";
            this.btnSeguinte.UseVisualStyleBackColor = true;
            this.btnSeguinte.Click += new System.EventHandler(this.btnSeguinte_Click);
            // 
            // FormAssistente
            // 
            this.AcceptButton = this.btnSeguinte;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(600, 366);
            this.Controls.Add(this.btnSeguinte);
            this.Controls.Add(this.btnAnterior);
            this.Controls.Add(this.tabPassos);
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Name = "FormAssistente";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Lenço dos Namorados - Criar postal";
            this.tabPassos.ResumeLayout(false);
            this.tabIdioma.ResumeLayout(false);
            this.tabIdioma.PerformLayout();
            this.tabModelo.ResumeLayout(false);
            this.tabModelo.PerformLayout();
            this.tabMensagem.ResumeLayout(false);
            this.tabMensagem.PerformLayout();
            this.tabAssinatura.ResumeLayout(false);
            this.tabAssinatura.PerformLayout();
            this.tabPrevisualizacao.ResumeLayout(false);
            this.tabPrevisualizacao.PerformLayout();
            this.tabExportar.ResumeLayout(false);
            this.tabExportar.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabPassos;
        private System.Windows.Forms.TabPage tabIdioma;
        private System.Windows.Forms.Label lblIdioma;
        private System.Windows.Forms.TabPage tabModelo;
        private System.Windows.Forms.Label lblModelo;
        private System.Windows.Forms.TabPage tabMensagem;
        private System.Windows.Forms.Label lblPara;
        private System.Windows.Forms.TextBox txtPara;
        private System.Windows.Forms.Label lblDe;
        private System.Windows.Forms.TextBox txtDe;
        private System.Windows.Forms.Label lblTexto;
        private System.Windows.Forms.TextBox txtTexto;
        private System.Windows.Forms.TabPage tabAssinatura;
        private System.Windows.Forms.Label lblAssinatura;
        private System.Windows.Forms.TabPage tabPrevisualizacao;
        private System.Windows.Forms.Label lblPrevisualizacao;
        private System.Windows.Forms.TabPage tabExportar;
        private System.Windows.Forms.Label lblExportar;
        private System.Windows.Forms.Button btnAnterior;
        private System.Windows.Forms.Button btnSeguinte;
    }
}
