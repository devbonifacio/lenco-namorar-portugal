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
        private Label _lblFimTextoEn, _lblFimCreditos;   // texto em inglês + "Aplicação desenvolvida por estudantes da EPATV..."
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

            // O mesmo texto em inglês, mais pequeno e a azul (como os subtítulos)
            _lblFimTextoEn = new Label();
            _lblFimTextoEn.AutoSize = false;
            _lblFimTextoEn.TextAlign = ContentAlignment.TopCenter;
            _lblFimTextoEn.Font = new Font("Segoe UI", 17F, FontStyle.Italic);
            _lblFimTextoEn.ForeColor = Estilo.AzulTexto;
            _lblFimTextoEn.BackColor = Color.Transparent;

            // Créditos (pedido das clientes): quem fez a aplicação
            _lblFimCreditos = new Label();
            _lblFimCreditos.AutoSize = false;
            _lblFimCreditos.TextAlign = ContentAlignment.MiddleCenter;
            _lblFimCreditos.Font = new Font("Segoe UI", 13F);
            _lblFimCreditos.ForeColor = Color.FromArgb(130, 95, 95);
            _lblFimCreditos.BackColor = Color.Transparent;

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
                _lblFimTitulo, _lencoFim, _lblFimTexto, _lblFimTextoEn, _lblFimContagem, _btnRecomecar,
                _lblFimCreditos
            });
            this.Controls.Add(_painelFim);
            _painelFim.Resize += (s, e) => PosicionarEcraFim();

            CriarEcraEquipa();   // "Conheça a equipa" (FormAssistente.Equipa.cs)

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
        //    Obrigado/a por criar a sua mensagem de amor connosco!
        //    Thank you for creating your love message with us!   (azul)
        //         [ lenço ]
        //    Esperamos que tenha gostado...
        //    We hope you have enjoyed...                          (azul)
        //    A voltar ao início em 10...
        //       [ Começar de novo ]
        //    Aplicação desenvolvida por estudantes da EPATV...   (pequeno, em baixo)
        // ============================================================
        private void PosicionarEcraFim()
        {
            if (_painelFim == null) return;

            Rectangle r = _painelFim.ClientRectangle;
            bool emPe = EmPe();
            bool comIngles = Idioma.MostrarIngles("fim_texto");
            int largura = Math.Min(r.Width - (emPe ? 140 : 200), 1300);
            int x = r.X + (r.Width - largura) / 2;

            // letras: em pé maiores (lê-se de pé, a um metro)
            TrocarLetraSegoe(_lblFimTexto, emPe ? 21F : 17F, FontStyle.Regular);
            TrocarLetraSegoe(_lblFimTextoEn, emPe ? 21F : 16F, FontStyle.Italic);   // inglês do mesmo tamanho (pedido do professor)
            TrocarLetraSegoe(_lblFimCreditos, emPe ? 13F : 11F, FontStyle.Regular);

            int altSub = Idioma.MostrarIngles("fim_obrigado") ? (emPe ? ALT_SUB_PE : 44) : 0;
            int altTitulo = (emPe ? 230 : 120) + altSub;   // a letra manuscrita tem "pernas" compridas
            int altTexto = AlturaTexto(_lblFimTexto, largura);
            int altTextoEn = comIngles ? AlturaTexto(_lblFimTextoEn, largura) : 0;
            const int altContagem = 40;
            int altBotao = emPe ? 90 : 70;
            int altCreditos = AlturaTexto(_lblFimCreditos, largura);
            const int espaco = 16;
            int figuras = FigurasFundo.Tamanho(r.Size);   // não tapar as figuras dos cantos de baixo

            // O lenço fica com o espaço que sobra (no máximo 36% da altura)
            int resto = altTitulo + altTexto + altTextoEn + altContagem + altBotao + 6 * espaco;
            int ladoLenco = r.Height - resto - altCreditos - figuras - 60;
            ladoLenco = Math.Max(140, Math.Min(ladoLenco, r.Height * 36 / 100));

            int altTotal = resto + ladoLenco;
            int y = r.Y + Math.Max(30, (r.Height - altCreditos - figuras - altTotal) / 2);

            PosicionarTituloComSubtitulo(_lblFimTitulo, new Rectangle(x, y, largura, altTitulo), altSub);
            AjustarLetraTitulo(_lblFimTitulo, 54F);   // começa em 54 e diminui até caber (largura E altura)
            y += altTitulo + espaco;

            _lencoFim.SetBounds(r.X + (r.Width - ladoLenco) / 2, y, ladoLenco, ladoLenco);
            y += ladoLenco + espaco;

            _lblFimTexto.SetBounds(x, y, largura, altTexto);
            y += altTexto;
            _lblFimTextoEn.Visible = comIngles;
            _lblFimTextoEn.SetBounds(x, y, largura, altTextoEn);
            y += altTextoEn + espaco;

            _lblFimContagem.SetBounds(x, y, largura, altContagem);
            y += altContagem + espaco;

            // [ Conheça a equipa ]  [ Começar de novo ]
            int largBotao = emPe ? 400 : 340;
            int entre = 24;
            int xBotoes = r.X + (r.Width - 2 * largBotao - entre) / 2;
            LetraBotoes(emPe ? 20F : LETRA_BOTAO, _btnRecomecar, _btnEquipa);
            _btnEquipa.SetBounds(xBotoes, y, largBotao, altBotao);
            _btnRecomecar.SetBounds(xBotoes + largBotao + entre, y, largBotao, altBotao);

            // créditos sempre colados em baixo, entre as figuras dos cantos
            int largCreditos = Math.Max(300, r.Width - 2 * (figuras + 60));
            _lblFimCreditos.SetBounds(r.X + (r.Width - largCreditos) / 2,
                                      r.Bottom - 40 - Math.Max(altCreditos, figuras / 2) - altCreditos / 2,
                                      largCreditos, altCreditos + 10);
        }

        // Altura que um texto precisa para caber nesta largura (pode partir em várias linhas)
        private int AlturaTexto(Label l, int largura)
        {
            if (string.IsNullOrEmpty(l.Text)) return 0;
            Size m = TextRenderer.MeasureText(l.Text, l.Font, new Size(largura - 10, 9999), TextFormatFlags.WordBreak);
            return m.Height + 8;
        }

        private void TrocarLetraSegoe(Label l, float tamanho, FontStyle estilo)
        {
            if (Math.Abs(l.Font.Size - tamanho) < 0.1f && l.Font.Style == estilo) return;
            Font antiga = l.Font;
            l.Font = new Font("Segoe UI", tamanho, estilo);
            antiga.Dispose();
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
            // (com o "Conheça a equipa" aberto, a mesma contagem espera 45 s em silêncio)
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

            _btnTerminar.Text = Idioma.Comando("btn_terminar");
            _lblFimTitulo.Text = Idioma.T("fim_obrigado");
            AjustarLetraTitulo(_lblFimTitulo, 54F);
            _lblFimTexto.Text = Idioma.T("fim_texto");
            _lblFimTextoEn.Text = Idioma.TIngles("fim_texto");
            // créditos: na língua escolhida e, por baixo, em inglês
            string creditos = Idioma.T("fim_creditos");
            string creditosEn = Idioma.TIngles("fim_creditos");
            _lblFimCreditos.Text = creditos == creditosEn ? creditos : creditos + "\n" + creditosEn;
            _btnRecomecar.Text = Idioma.Comando("fim_recomecar", true);
            AtualizarContagemFim();
            AplicarIdiomaEquipa();
        }
    }
}
