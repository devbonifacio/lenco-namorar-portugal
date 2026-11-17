
using System;
using System.IO;
using System.Windows.Forms;

namespace LencoDosNamorados
{
    public partial class Form1 : Form
    {
        private FundoVideo fundo;
        private bool assistenteAberto = false;

        public Form1()
        {
            InitializeComponent();

            // Caminho do vídeo
            string caminhoVideo = Path.Combine(
                Application.StartupPath,
                "Video",
                "Video_da_Tela_Inicial.mp4"
            );

            // Criar fundo de vídeo
            fundo = new FundoVideo(caminhoVideo);
            fundo.Dock = DockStyle.Fill;

            this.Controls.Add(fundo);
            fundo.SendToBack();

            // Detetar toque em qualquer parte do fundo
            fundo.ToqueNoFundo += (s, e) =>
            {
                AbrirAssistente();
            };

            // Esconder botão Começar
            btnComecar.Visible = false;

            // Configurar teclas
            this.KeyPreview = true;
            this.KeyDown += Form1_KeyDown;

            // Ajustar quando a janela mudar de tamanho
            this.Resize += (s, e) => PosicionarBotao();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Abrir em ecrã inteiro
            Tela.TelaCheia(this);

            PosicionarBotao();
        }

        // Posicionamento do botão (mantido por segurança)
        private void PosicionarBotao()
        {
            btnComecar.Left =
                ClientSize.Width - btnComecar.Width - 60;

            btnComecar.Top =
                ClientSize.Height - btnComecar.Height - 50;
        }

        // ESC fecha o programa
        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                this.Close();
            }
        }

        // Abrir o formulário do assistente
        private void AbrirAssistente()
        {
            if (assistenteAberto)
                return;

            assistenteAberto = true;

            // Cada visitante começa em português
            // (senão herdava o idioma escolhido pelo visitante anterior)
            Idioma.Atual = "pt";

            FormAssistente assistente = new FormAssistente();

            this.Hide();

            assistente.ShowDialog();

            this.Show();

            assistenteAberto = false;
        }

        // Evento antigo do botão
        private void btnComecar_Click(object sender, EventArgs e)
        {
            AbrirAssistente();
        }
    }
}
