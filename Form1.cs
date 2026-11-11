using System;
using System.IO;
using System.Windows.Forms;

namespace LencoDosNamorados
{
    public partial class Form1 : Form
    {
        private FundoVideo fundo;

        public Form1()
        {
            InitializeComponent();

            // Vídeo de fundo (pasta "Video", ao lado do .exe), atrás do botão Começar
            string caminhoVideo = Path.Combine(Application.StartupPath, "Video", "Video_da_Tela_Inicial.mp4");
            fundo = new FundoVideo(caminhoVideo);
            fundo.Dock = DockStyle.Fill;
            this.Controls.Add(fundo);
            fundo.SendToBack();

            this.KeyPreview = true;                       // o formulário "ouve" as teclas primeiro
            this.KeyDown += Form1_KeyDown;
            this.Resize += (s, e) => PosicionarBotao();   // reposiciona quando o tamanho mudar
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            Tela.TelaCheia(this);   // abre em tela cheia
            PosicionarBotao();
        }

        // Botão Começar no canto inferior direito, para não tapar os textos do vídeo
        private void PosicionarBotao()
        {
            btnComecar.Left = ClientSize.Width - btnComecar.Width - 60;
            btnComecar.Top = ClientSize.Height - btnComecar.Height - 50;
        }

        // ESC fecha o programa (útil para sair da tela cheia)
        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                this.Close();
            }
        }

        private void btnComecar_Click(object sender, EventArgs e)
        {
            FormAssistente assistente = new FormAssistente();

            // Esconde a tela atual
            this.Hide();

            // Abre o assistente (passos 2 a 6) e "pausa" aqui até ele fechar
            assistente.ShowDialog();

            // Quando o assistente fechar, o código continua daqui:
            this.Show();
        }
    }
}
