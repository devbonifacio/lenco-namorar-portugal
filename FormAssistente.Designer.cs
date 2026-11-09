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
            this.tabPrevisualizacao.SuspendLayout();
            this.tabExportar.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabPassos
            // 
            this.tabPassos.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tabPassos.Controls.Add(this.tabIdioma);
            this.tabPassos.Controls.Add(this.tabModelo);
            this.tabPassos.Controls.Add(this.tabMensagem);
            this.tabPassos.Controls.Add(this.tabPrevisualizacao);
            this.tabPassos.Controls.Add(this.tabExportar);
            this.tabPassos.Location = new System.Drawing.Point(24, 24);
            this.tabPassos.Name = "tabPassos";
            this.tabPassos.SelectedIndex = 0;
            this.tabPassos.Size = new System.Drawing.Size(752, 336);
            this.tabPassos.TabIndex = 0;
            this.tabPassos.Selecting += new System.Windows.Forms.TabControlCancelEventHandler(this.tabPassos_Selecting);
            // 
            // tabIdioma
            // 
            this.tabIdioma.Controls.Add(this.lblIdioma);
            this.tabIdioma.Location = new System.Drawing.Point(4, 25);
            this.tabIdioma.Name = "tabIdioma";
            this.tabIdioma.Padding = new System.Windows.Forms.Padding(3);
            this.tabIdioma.Size = new System.Drawing.Size(768, 347);
            this.tabIdioma.TabIndex = 0;
            this.tabIdioma.Text = "2 · Idioma";
            this.tabIdioma.UseVisualStyleBackColor = true;
            // 
            // lblIdioma
            // 
            this.lblIdioma.AutoSize = true;
            this.lblIdioma.Location = new System.Drawing.Point(20, 20);
            this.lblIdioma.Name = "lblIdioma";
            this.lblIdioma.Size = new System.Drawing.Size(150, 16);
            this.lblIdioma.TabIndex = 0;
            this.lblIdioma.Text = "Passo 2: Escolher o idioma";
            // 
            // tabModelo
            // 
            this.tabModelo.Controls.Add(this.lblModelo);
            this.tabModelo.Location = new System.Drawing.Point(4, 25);
            this.tabModelo.Name = "tabModelo";
            this.tabModelo.Padding = new System.Windows.Forms.Padding(3);
            this.tabModelo.Size = new System.Drawing.Size(768, 347);
            this.tabModelo.TabIndex = 1;
            this.tabModelo.Text = "3 · Modelo";
            this.tabModelo.UseVisualStyleBackColor = true;
            // 
            // lblModelo
            // 
            this.lblModelo.AutoSize = true;
            this.lblModelo.Location = new System.Drawing.Point(20, 20);
            this.lblModelo.Name = "lblModelo";
            this.lblModelo.Size = new System.Drawing.Size(150, 16);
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
            this.tabMensagem.Location = new System.Drawing.Point(4, 25);
            this.tabMensagem.Name = "tabMensagem";
            this.tabMensagem.Padding = new System.Windows.Forms.Padding(3);
            this.tabMensagem.Size = new System.Drawing.Size(768, 347);
            this.tabMensagem.TabIndex = 2;
            this.tabMensagem.Text = "4 · Mensagem";
            this.tabMensagem.UseVisualStyleBackColor = true;
            // 
            // lblPara
            // 
            this.lblPara.AutoSize = true;
            this.lblPara.Location = new System.Drawing.Point(20, 20);
            this.lblPara.Name = "lblPara";
            this.lblPara.Size = new System.Drawing.Size(34, 16);
            this.lblPara.TabIndex = 0;
            this.lblPara.Text = "Para:";
            // 
            // txtPara
            // 
            this.txtPara.Location = new System.Drawing.Point(80, 17);
            this.txtPara.Name = "txtPara";
            this.txtPara.Size = new System.Drawing.Size(300, 22);
            this.txtPara.TabIndex = 1;
            // 
            // lblDe
            // 
            this.lblDe.AutoSize = true;
            this.lblDe.Location = new System.Drawing.Point(20, 60);
            this.lblDe.Name = "lblDe";
            this.lblDe.Size = new System.Drawing.Size(24, 16);
            this.lblDe.TabIndex = 2;
            this.lblDe.Text = "De:";
            // 
            // txtDe
            // 
            this.txtDe.Location = new System.Drawing.Point(80, 57);
            this.txtDe.Name = "txtDe";
            this.txtDe.Size = new System.Drawing.Size(300, 22);
            this.txtDe.TabIndex = 3;
            // 
            // lblTexto
            // 
            this.lblTexto.AutoSize = true;
            this.lblTexto.Location = new System.Drawing.Point(20, 100);
            this.lblTexto.Name = "lblTexto";
            this.lblTexto.Size = new System.Drawing.Size(66, 16);
            this.lblTexto.TabIndex = 4;
            this.lblTexto.Text = "Mensagem:";
            // 
            // txtTexto
            // 
            this.txtTexto.Location = new System.Drawing.Point(80, 125);
            this.txtTexto.Multiline = true;
            this.txtTexto.Name = "txtTexto";
            this.txtTexto.Size = new System.Drawing.Size(500, 120);
            this.txtTexto.TabIndex = 5;
            // 
            // tabPrevisualizacao
            // 
            this.tabPrevisualizacao.Controls.Add(this.lblPrevisualizacao);
            this.tabPrevisualizacao.Location = new System.Drawing.Point(4, 25);
            this.tabPrevisualizacao.Name = "tabPrevisualizacao";
            this.tabPrevisualizacao.Padding = new System.Windows.Forms.Padding(3);
            this.tabPrevisualizacao.Size = new System.Drawing.Size(768, 347);
            this.tabPrevisualizacao.TabIndex = 3;
            this.tabPrevisualizacao.Text = "5 · Pré-visualização";
            this.tabPrevisualizacao.UseVisualStyleBackColor = true;
            // 
            // lblPrevisualizacao
            // 
            this.lblPrevisualizacao.AutoSize = true;
            this.lblPrevisualizacao.Location = new System.Drawing.Point(20, 20);
            this.lblPrevisualizacao.Name = "lblPrevisualizacao";
            this.lblPrevisualizacao.Size = new System.Drawing.Size(150, 16);
            this.lblPrevisualizacao.TabIndex = 0;
            this.lblPrevisualizacao.Text = "Passo 5: Ver o postal";
            // 
            // tabExportar
            // 
            this.tabExportar.Controls.Add(this.lblExportar);
            this.tabExportar.Location = new System.Drawing.Point(4, 25);
            this.tabExportar.Name = "tabExportar";
            this.tabExportar.Padding = new System.Windows.Forms.Padding(3);
            this.tabExportar.Size = new System.Drawing.Size(768, 347);
            this.tabExportar.TabIndex = 4;
            this.tabExportar.Text = "6 · Exportar";
            this.tabExportar.UseVisualStyleBackColor = true;
            // 
            // lblExportar
            // 
            this.lblExportar.AutoSize = true;
            this.lblExportar.Location = new System.Drawing.Point(20, 20);
            this.lblExportar.Name = "lblExportar";
            this.lblExportar.Size = new System.Drawing.Size(150, 16);
            this.lblExportar.TabIndex = 0;
            this.lblExportar.Text = "Passo 6: Guardar imagem/PDF";
            // 
            // btnAnterior  (em baixo à ESQUERDA)
            // 
            this.btnAnterior.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnAnterior.Location = new System.Drawing.Point(24, 376);
            this.btnAnterior.Name = "btnAnterior";
            this.btnAnterior.Size = new System.Drawing.Size(120, 40);
            this.btnAnterior.TabIndex = 1;
            this.btnAnterior.Text = "Anterior";
            this.btnAnterior.UseVisualStyleBackColor = true;
            this.btnAnterior.Click += new System.EventHandler(this.btnAnterior_Click);
            // 
            // btnSeguinte  (em baixo à DIREITA)
            // 
            this.btnSeguinte.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSeguinte.Location = new System.Drawing.Point(656, 376);
            this.btnSeguinte.Name = "btnSeguinte";
            this.btnSeguinte.Size = new System.Drawing.Size(120, 40);
            this.btnSeguinte.TabIndex = 2;
            this.btnSeguinte.Text = "Seguinte";
            this.btnSeguinte.UseVisualStyleBackColor = true;
            this.btnSeguinte.Click += new System.EventHandler(this.btnSeguinte_Click);
            // 
            // FormAssistente
            // 
            this.AcceptButton = this.btnSeguinte;
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnSeguinte);
            this.Controls.Add(this.btnAnterior);
            this.Controls.Add(this.tabPassos);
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
        private System.Windows.Forms.TabPage tabPrevisualizacao;
        private System.Windows.Forms.Label lblPrevisualizacao;
        private System.Windows.Forms.TabPage tabExportar;
        private System.Windows.Forms.Label lblExportar;
        private System.Windows.Forms.Button btnAnterior;
        private System.Windows.Forms.Button btnSeguinte;
    }
}
