using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace LencoDosNamorados
{
    // O "assistente" (wizard): UMA janela, VÁRIOS passos (as abas do TabControl).
    // Navegação com SETAS desenhadas nas laterais (estilo carrossel):
    //   seta esquerda = voltar     seta direita = avançar
    // Também dá para usar as setas do teclado (← e →).
    public partial class FormAssistente : Form
    {
        // Truque: o TabControl só pode mudar de aba quando for pelas NOSSAS setas.
        // Assim o utilizador não consegue saltar passos clicando direto na aba.
        private bool _mudandoPorBotao = false;

        private const int TAM_SETA = 84;   // tamanho da área de cada seta (com espaço para a sombra)

        // Estado de cada seta, para o efeito visual
        private Button _setaSobRato = null;     // seta com o rato por cima
        private Button _setaPressionada = null; // seta a ser clicada

        public FormAssistente()
        {
            InitializeComponent();

            // Visual do Lenço dos Namorados: fundo de linho + borda vermelha em festões
            this.BackColor = Estilo.Linho;
            this.DoubleBuffered = true;   // evita piscar ao redesenhar
            this.ResizeRedraw = true;     // redesenha a borda quando a janela muda de tamanho
            this.Paint += (s, e) => Estilo.DesenharBorda(e.Graphics, this.ClientRectangle);

            // Os botões passam a ser desenhados por nós (círculo suave + seta)
            ConfigurarSeta(btnAnterior);
            ConfigurarSeta(btnSeguinte);

            // Setas do teclado
            this.KeyPreview = true;   // o formulário "ouve" as teclas antes dos controlos
            this.KeyDown += FormAssistente_KeyDown;

            // Tela cheia ao abrir + recalcular as posições sempre que o tamanho mudar
            this.Load += (s, e) => { Tela.TelaCheia(this); PosicionarControles(); };
            this.Resize += (s, e) => PosicionarControles();

            AtualizarBotoes();
        }

        // Prepara o botão para ser desenhado à mão
        private void ConfigurarSeta(Button botao)
        {
            botao.Text = "";
            botao.FlatStyle = FlatStyle.Flat;
            botao.FlatAppearance.BorderSize = 0;

            // Fundo igual ao do formulário: assim os "cantos" do botão ficam invisíveis
            botao.BackColor = Estilo.Linho;
            botao.FlatAppearance.MouseOverBackColor = Estilo.Linho;
            botao.FlatAppearance.MouseDownBackColor = Estilo.Linho;

            botao.Cursor = Cursors.Hand;
            botao.Size = new Size(TAM_SETA, TAM_SETA);

            // Efeitos: o rato entra/sai e clica -> redesenha a seta
            botao.MouseEnter += (s, e) => { _setaSobRato = botao; botao.Invalidate(); };
            botao.MouseLeave += (s, e) => { _setaSobRato = null; _setaPressionada = null; botao.Invalidate(); };
            botao.MouseDown += (s, e) => { _setaPressionada = botao; botao.Invalidate(); };
            botao.MouseUp += (s, e) => { _setaPressionada = null; botao.Invalidate(); };

            botao.Paint += DesenharSeta;
        }

        // Desenha: sombra + círculo vermelho suave + seta branca
        private void DesenharSeta(object sender, PaintEventArgs e)
        {
            Button botao = (Button)sender;
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;   // bordas suaves (sem serrilhado)
            g.Clear(Estilo.Linho);

            bool sobRato = botao == _setaSobRato;
            bool pressionada = botao == _setaPressionada;

            // O círculo "cresce" um pouco com o rato por cima e "afunda" ao clicar
            int folga = pressionada ? 9 : (sobRato ? 4 : 7);
            int diametro = botao.Width - 2 * folga - 4;   // -4 deixa espaço para a sombra
            Rectangle circulo = new Rectangle(folga, folga, diametro, diametro);

            // 1) Sombra (não aparece quando está pressionada, para parecer "afundada")
            if (!pressionada)
            {
                using (SolidBrush sombra = new SolidBrush(Color.FromArgb(45, 0, 0, 0)))
                {
                    g.FillEllipse(sombra, circulo.X + 2, circulo.Y + 4, circulo.Width, circulo.Height);
                }
            }

            // 2) Círculo vermelho (mais claro com o rato por cima)
            Color cor = sobRato ? Color.FromArgb(225, 70, 80) : Estilo.Vermelho;
            using (SolidBrush pincel = new SolidBrush(cor))
            {
                g.FillEllipse(pincel, circulo);
            }

            // 3) Seta branca em forma de "V" deitado: < ou >
            float cx = circulo.X + circulo.Width / 2f;
            float cy = circulo.Y + circulo.Height / 2f;
            float t = circulo.Width * 0.14f;                 // tamanho da seta
            float sentido = (botao == btnSeguinte) ? 1 : -1; // 1 = direita, -1 = esquerda

            PointF[] pontos =
            {
                new PointF(cx - sentido * t * 0.5f, cy - t * 1.3f),  // ponta de cima
                new PointF(cx + sentido * t * 0.8f, cy),             // bico
                new PointF(cx - sentido * t * 0.5f, cy + t * 1.3f)   // ponta de baixo
            };

            using (Pen caneta = new Pen(Color.White, 6f))
            {
                caneta.StartCap = LineCap.Round;   // pontas arredondadas
                caneta.EndCap = LineCap.Round;
                caneta.LineJoin = LineJoin.Round;  // bico arredondado
                g.DrawLines(caneta, pontos);
            }
        }

        // Setas do teclado: ← volta, → avança
        private void FormAssistente_KeyDown(object sender, KeyEventArgs e)
        {
            // Se a pessoa estiver a escrever num campo de texto, as setas servem para mexer no texto
            if (this.ActiveControl is TextBox) return;

            if (e.KeyCode == Keys.Left)
            {
                btnAnterior.PerformClick();
                e.Handled = true;
            }
            else if (e.KeyCode == Keys.Right && btnSeguinte.Visible)
            {
                btnSeguinte.PerformClick();
                e.Handled = true;
            }
        }

        // Calcula onde cada controle fica, a partir do tamanho da tela:
        // abas no meio, seta esquerda a meio da lateral ESQUERDA e seta direita a meio da lateral DIREITA.
        private void PosicionarControles()
        {
            const int margem = 24;   // distância da borda de festões
            const int espaco = 16;   // espaço entre as setas e as abas

            int larguraLateral = margem + TAM_SETA + espaco;   // espaço reservado para cada seta
            int meioAltura = (ClientSize.Height - TAM_SETA) / 2;

            tabPassos.SetBounds(larguraLateral, margem + 4,
                                ClientSize.Width - 2 * larguraLateral,
                                ClientSize.Height - 2 * margem - 8);

            btnAnterior.SetBounds(margem, meioAltura, TAM_SETA, TAM_SETA);
            btnSeguinte.SetBounds(ClientSize.Width - margem - TAM_SETA, meioAltura, TAM_SETA, TAM_SETA);
        }

        // Muda para a aba pedida (liberando o "cadeado" só durante a troca)
        private void IrParaPasso(int novoIndice)
        {
            _mudandoPorBotao = true;
            tabPassos.SelectedIndex = novoIndice;
            _mudandoPorBotao = false;

            AtualizarBotoes();

            // Devolve o foco à navegação depois de mudar de página
            BeginInvoke(new Action(() =>
            {
                tabPassos.Focus();
            }));
        }

        // No último passo a seta direita some: exportar vai ter um botão próprio dentro da aba Exportar
        private void AtualizarBotoes()
        {
            bool ultimoPasso = tabPassos.SelectedIndex == tabPassos.TabCount - 1;
            btnSeguinte.Visible = !ultimoPasso;
        }

        private void btnSeguinte_Click(object sender, EventArgs e)
        {
            bool ultimoPasso = tabPassos.SelectedIndex == tabPassos.TabCount - 1;
            if (ultimoPasso) return;   // segurança: no último passo não há para onde avançar

            IrParaPasso(tabPassos.SelectedIndex + 1);
        }

        private void btnAnterior_Click(object sender, EventArgs e)
        {
            // No primeiro passo, a seta esquerda fecha o assistente e volta à tela inicial
            if (tabPassos.SelectedIndex == 0)
            {
                this.Close();
                return;
            }

            IrParaPasso(tabPassos.SelectedIndex - 1);
        }

        // Dispara sempre que alguém tenta trocar de aba (clique ou código)
        private void tabPassos_Selecting(object sender, TabControlCancelEventArgs e)
        {
            // Se não foi pelas setas, cancela a troca
            if (!_mudandoPorBotao)
            {
                e.Cancel = true;
            }
        }

        private void FormAssistente_Load(object sender, EventArgs e)
        {

        }
    }
}