
using System;
using System.IO;
using System.Windows.Forms;

namespace LencoDosNamorados
{
    public partial class Form1 : Form
    {
        private FundoVideo fundo;
        private bool assistenteAberto = false;

        // "Capa" de linho por cima de tudo enquanto o vídeo carrega.
        // Sem ela via-se: preto (o vídeo ainda a arrancar) -> branco -> programa.
        private Panel _capa;

        public Form1()
        {
            InitializeComponent();
            this.BackColor = Estilo.Linho;   // nunca mostrar o branco/cinzento do Windows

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

            // Capa: linho com a borda de festões (igual ao resto da aplicação)
            _capa = new Panel();
            _capa.Dock = DockStyle.Fill;
            _capa.BackColor = Estilo.Linho;
            _capa.Paint += (s, e) => Estilo.DesenharBorda(e.Graphics, _capa.ClientRectangle);
            this.Controls.Add(_capa);
            _capa.BringToFront();

            // Tira a capa quando o vídeo está pronto (ou ao fim de 3 s, por segurança)
            fundo.VideoPronto += (s, e) => TirarCapa();
            Timer seguranca = new Timer();
            seguranca.Interval = 3000;
            seguranca.Tick += (s, e) => { seguranca.Stop(); seguranca.Dispose(); TirarCapa(); };
            seguranca.Start();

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
            fundo.Comecar();   // já com o tamanho final: escolhe o vídeo (vertical ou deitado)

            PosicionarBotao();
        }

        private void TirarCapa()
        {
            if (_capa == null) return;
            // espera um instante para o vídeo pintar o 1.º quadro por baixo da capa
            Timer t = new Timer();
            t.Interval = 120;
            t.Tick += (s, e) =>
            {
                t.Stop(); t.Dispose();
                if (_capa == null) return;
                Controls.Remove(_capa);
                _capa.Dispose();
                _capa = null;
            };
            t.Start();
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
