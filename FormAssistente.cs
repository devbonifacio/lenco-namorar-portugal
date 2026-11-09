using System;
using System.Windows.Forms;

namespace LencoDosNamorados
{
    // O "assistente" (wizard): UMA janela, VÁRIOS passos (as abas do TabControl).
    // Os botões Anterior / Seguinte ficam sempre no mesmo lugar e só mudam de aba.
    public partial class FormAssistente : Form
    {
        // Truque: o TabControl só pode mudar de aba quando for pelos NOSSOS botões.
        // Assim o utilizador não consegue saltar passos clicando direto na aba.
        private bool _mudandoPorBotao = false;

        public FormAssistente()
        {
            InitializeComponent();

            // Visual do Lenço dos Namorados: fundo de linho + borda vermelha em festões
            this.BackColor = Estilo.Linho;
            this.DoubleBuffered = true;   // evita piscar ao redesenhar
            this.ResizeRedraw = true;     // redesenha a borda quando a janela muda de tamanho
            this.Paint += (s, e) => Estilo.DesenharBorda(e.Graphics, this.ClientRectangle);

            // Botões maiores (ficam melhores em tela cheia)
            btnAnterior.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            btnSeguinte.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);

            // Tela cheia ao abrir + recalcular as posições sempre que o tamanho mudar
            this.Load += (s, e) => { Tela.TelaCheia(this); PosicionarControles(); };
            this.Resize += (s, e) => PosicionarControles();

            AtualizarBotoes();
        }

        // Calcula onde cada controle fica, a partir do tamanho da tela:
        // abas ocupando o meio, Anterior no canto inferior ESQUERDO e Seguinte no canto inferior DIREITO.
        private void PosicionarControles()
        {
            const int margem = 28;        // distância da borda de festões
            const int largBotao = 170;
            const int altBotao = 50;
            const int espaco = 16;        // espaço entre as abas e os botões

            int baseBotoes = ClientSize.Height - margem - altBotao;

            tabPassos.SetBounds(margem, margem,
                                ClientSize.Width - 2 * margem,
                                baseBotoes - espaco - margem);

            btnAnterior.SetBounds(margem, baseBotoes, largBotao, altBotao);
            btnSeguinte.SetBounds(ClientSize.Width - margem - largBotao, baseBotoes, largBotao, altBotao);
        }

        // Muda para a aba pedida (liberando o "cadeado" só durante a troca)
        private void IrParaPasso(int novoIndice)
        {
            _mudandoPorBotao = true;
            tabPassos.SelectedIndex = novoIndice;
            _mudandoPorBotao = false;

            AtualizarBotoes();
        }

        // No último passo o botão Seguinte vira "Exportar"
        private void AtualizarBotoes()
        {
            bool ultimoPasso = tabPassos.SelectedIndex == tabPassos.TabCount - 1;
            btnSeguinte.Text = ultimoPasso ? "Exportar" : "Seguinte";
        }

        private void btnSeguinte_Click(object sender, EventArgs e)
        {
            bool ultimoPasso = tabPassos.SelectedIndex == tabPassos.TabCount - 1;

            if (ultimoPasso)
            {
                // TODO (passo 6): aqui entra o motor gráfico a guardar imagem/PDF
                MessageBox.Show("Aqui vai exportar o postal (ainda por fazer).");
                this.Close();
                return;
            }

            IrParaPasso(tabPassos.SelectedIndex + 1);
        }

        private void btnAnterior_Click(object sender, EventArgs e)
        {
            // No primeiro passo, "Anterior" fecha o assistente e volta à tela inicial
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
            // Se não foi pelos botões, cancela a troca
            if (!_mudandoPorBotao)
            {
                e.Cancel = true;
            }
        }
    }
}
