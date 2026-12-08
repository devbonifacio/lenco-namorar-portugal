using System;
using System.Drawing;
using System.Windows.Forms;

namespace LencoDosNamorados
{
    // QUINTA parte do FormAssistente ("partial class"): o ECRÃ FINAL de agradecimento.
    //
    // No passo Exportar há um botão "Terminar". Ao tocar nele aparece, por cima de tudo,
    // um ecrã com "Obrigado pela visita!", o lenço do visitante e uma contagem.
    // Quando a contagem chega a 0 (ou se tocarem em "Começar de novo"),
    // o assistente fecha e volta o ecrã inicial, pronto para o próximo visitante.
    //
    // Não é uma aba nova: é um painel que tapa a janela toda.
    // Assim a numeração das abas (PASSO_...) não muda.
    public partial class FormAssistente
    {
        private const int SEGUNDOS_FIM = 10;   // tempo até voltar ao início

        private Button _btnTerminar;                          // no passo Exportar
        private Panel _painelFim;                             // o ecrã final
        private Label _lblFimTitulo, _lblFimTexto, _lblFimContagem;
        private MiniaturaLenco _lencoFim;
        private Button _btnRecomecar;
        private Timer _timerFim;
        private int _segundosRestantes;

        // ============================================================
        //  CRIAR (chamado uma vez, em CriarPassosNovos)
        // ============================================================
        private void CriarEcraFim()
        {
            // --- Botão "Terminar" no passo Exportar (vermelho: é o botão principal) ---
            _btnTerminar = CriarBotaoGrande();
            MarcarBotao(_btnTerminar, true);
            _btnTerminar.Font = new Font("Segoe UI", 22F, FontStyle.Bold);   // bem visível: é para acabar
            _btnTerminar.Click += (s, e) => MostrarEcraFim();
            tabExportar.Controls.Add(_btnTerminar);

            // --- Painel que tapa a janela toda ---
            _painelFim = new Panel();
            _painelFim.Dock = DockStyle.Fill;
            _painelFim.BackColor = Estilo.Linho;
            _painelFim.Visible = false;

            // Borda em festões + figuras nos 4 cantos (como no resto da aplicação)
            _painelFim.Paint += (s, e) =>
            {
                Estilo.DesenharBorda(e.Graphics, _painelFim.ClientRectangle);
                Rectangle dentro = Rectangle.Inflate(_painelFim.ClientRectangle, -40, -40);
                FigurasFundo.Desenhar(e.Graphics, dentro, true);
            };
            FigurasFundo.Ligar(_painelFim);

            // Título grande
            _lblFimTitulo = new Label();
            _lblFimTitulo.AutoSize = false;
            _lblFimTitulo.TextAlign = ContentAlignment.MiddleCenter;
            _lblFimTitulo.Font = Estilo.FonteTitulo(54F);
            _lblFimTitulo.ForeColor = Estilo.Vermelho;
            _lblFimTitulo.BackColor = Color.Transparent;

            // O lenço que o visitante acabou de fazer
            _lencoFim = new MiniaturaLenco();
            _lencoFim.Postal = _postal;
            _lencoFim.BackColor = Color.Transparent;

            // Frase simpática
            _lblFimTexto = new Label();
            _lblFimTexto.AutoSize = false;
            _lblFimTexto.TextAlign = ContentAlignment.MiddleCenter;
            _lblFimTexto.Font = new Font("Segoe UI", 22F);
            _lblFimTexto.ForeColor = Estilo.Vermelho;
            _lblFimTexto.BackColor = Color.Transparent;

            // "A voltar ao início em 10..."
            _lblFimContagem = new Label();
            _lblFimContagem.AutoSize = false;
            _lblFimContagem.TextAlign = ContentAlignment.MiddleCenter;
            _lblFimContagem.Font = new Font("Segoe UI", 15F);
            _lblFimContagem.ForeColor = Color.FromArgb(150, 90, 90);
            _lblFimContagem.BackColor = Color.Transparent;

            // "Começar de novo": volta logo ao início, sem esperar
            _btnRecomecar = CriarBotaoGrande();
            _btnRecomecar.Click += (s, e) => FecharEcraFim();

            _painelFim.Controls.AddRange(new Control[]
            {
                _lblFimTitulo, _lencoFim, _lblFimTexto, _lblFimContagem, _btnRecomecar
            });
            this.Controls.Add(_painelFim);
            _painelFim.Resize += (s, e) => PosicionarEcraFim();

            // Contagem: o relógio "toca" a cada segundo
            _timerFim = new Timer();
            _timerFim.Interval = 1000;
            _timerFim.Tick += TimerFim_Tick;
            this.FormClosed += (s, e) => { _timerFim.Stop(); _timerFim.Dispose(); };
        }

        // Botão "Terminar" por baixo do botão do QR Code
        // (chamado pelo PosicionarPassosNovos, depois de o passo Exportar estar arrumado)
        private void PosicionarBotaoTerminar()
        {
            if (_btnTerminar == null || _btnGerarQrcode == null) return;

            // O botão do QR Code está escondido (o QR é gerado sozinho):
            // o Terminar fica NO LUGAR dele, logo ao lado/por baixo do lenço
            Rectangle qr = _btnGerarQrcode.Bounds;
            _btnTerminar.SetBounds(qr.X, qr.Y, qr.Width, qr.Height);
        }

        // ============================================================
        //  POSICIONAR o ecrã final, de cima para baixo, tudo centrado:
        //    Obrigado pela visita!
        //         [ lenço ]
        //    Esperamos que goste...
        //    A voltar ao início em 10...
        //       [ Começar de novo ]
        // ============================================================
        private void PosicionarEcraFim()
        {
            if (_painelFim == null) return;

            Rectangle r = _painelFim.ClientRectangle;
            int largura = Math.Min(r.Width - 200, 1200);
            int x = r.X + (r.Width - largura) / 2;

            const int altTitulo = 150;   // alto: a letra manuscrita tem "pernas" compridas (g, p)
            int altTexto = EmPe() ? 120 : 60;   // em pé o texto parte em 2 linhas (não fica cortado)
            const int altContagem = 40;
            const int altBotao = 76;
            const int espaco = 16;

            // O lenço fica com o espaço que sobra (no máximo 40% da altura)
            int ladoLenco = r.Height - altTitulo - altTexto - altContagem - altBotao - 6 * espaco - 80;
            ladoLenco = Math.Max(120, Math.Min(ladoLenco, r.Height * 40 / 100));

            int altTotal = altTitulo + ladoLenco + altTexto + altContagem + altBotao + 4 * espaco;
            int y = r.Y + Math.Max(20, (r.Height - altTotal) / 2);

            _lblFimTitulo.SetBounds(x, y, largura, altTitulo);
            AjustarLetraTitulo(_lblFimTitulo, 54F);   // começa em 54 e diminui até caber (largura E altura)
            y += altTitulo + espaco;

            _lencoFim.SetBounds(r.X + (r.Width - ladoLenco) / 2, y, ladoLenco, ladoLenco);
            y += ladoLenco + espaco;

            _lblFimTexto.SetBounds(x, y, largura, altTexto);
            y += altTexto + espaco;

            _lblFimContagem.SetBounds(x, y, largura, altContagem);
            y += altContagem + espaco;

            int largBotao = 360;
            _btnRecomecar.SetBounds(r.X + (r.Width - largBotao) / 2, y, largBotao, altBotao);
        }

        // ============================================================
        //  MOSTRAR / CONTAR / FECHAR
        // ============================================================
        private void MostrarEcraFim()
        {
            // O temporizador de inatividade deixa de ser preciso: a contagem trata do regresso
            _timerInatividade.Stop();

            _segundosRestantes = SEGUNDOS_FIM;
            AtualizarContagemFim();

            _painelFim.Visible = true;
            _painelFim.BringToFront();   // por cima das abas, das setas e da miniatura
            PosicionarEcraFim();
            _lencoFim.Invalidate();

            _timerFim.Start();
        }

        // Corre uma vez por segundo
        private void TimerFim_Tick(object sender, EventArgs e)
        {
            _segundosRestantes--;

            if (_segundosRestantes <= 0)
                FecharEcraFim();
            else
                AtualizarContagemFim();
        }

        private void AtualizarContagemFim()
        {
            // O texto tem {0} no sítio do número: "A voltar ao início em {0}..."
            _lblFimContagem.Text = string.Format(Idioma.T("fim_contagem"), _segundosRestantes);
        }

        // Fecha o assistente: o Form1 (ecrã inicial) volta a aparecer
        private void FecharEcraFim()
        {
            _timerFim.Stop();
            this.Close();
        }

        // ============================================================
        //  TRADUÇÕES (chamado pelo AplicarIdiomaPassos)
        // ============================================================
        private void AplicarIdiomaFim()
        {
            if (_painelFim == null) return;

            _btnTerminar.Text = Idioma.T("btn_terminar");
            _lblFimTitulo.Text = Idioma.T("fim_obrigado");
            AjustarLetraTitulo(_lblFimTitulo, 54F);
            _lblFimTexto.Text = Idioma.T("fim_texto");
            _btnRecomecar.Text = Idioma.T("fim_recomecar");
            AtualizarContagemFim();
        }
    }
}
