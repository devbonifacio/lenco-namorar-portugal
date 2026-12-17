using System;
using System.Drawing;
using System.Windows.Forms;

namespace LencoDosNamorados
{
    // QUARTA parte do FormAssistente ("partial class"): o passo EMAIL.
    // Fica entre a Pré-visualização e o Exportar, e é OBRIGATÓRIO:
    //   o visitante escreve o email com o teclado do ecrã e toca em "Enviar".
    //   Só com um email válido é que a aplicação avança para o Exportar.
    //   O email fica guardado no Postal (_postal.Email).
    //
    // A aba é criada aqui em código (e não no Designer), por isso o Designer
    // do FormAssistente continua igual.
    public partial class FormAssistente
    {
        private TabPage tabEmail;
        private Label _lblEmailTitulo, _lblEmailCaixa, _lblEmailEstado;
        private TecladoVirtual _tecladoEmail;
        private Button _btnEnviarEmail;
        private CaixaConsentimento _consentimento;   // "Autorizo a Crishome..." (obrigatório para enviar)
        private bool _aEnviar = false;   // impede enviar duas vezes seguidas

        // Cor do texto de exemplo (cinzento) e da mensagem de sucesso (verde)
        private readonly Color _corExemplo = Color.FromArgb(170, 150, 150);
        private readonly Color _corSucesso = Color.FromArgb(40, 130, 60);

        // ============================================================
        //  CRIAR (chamado uma vez, em CriarPassosNovos)
        // ============================================================
        private void CriarPassoEmail()
        {
            // A aba nova entra na posição 5: Idioma, Modelo, Frase, Assinatura, Pré-visualização, EMAIL, Exportar
            tabEmail = new TabPage();
            tabEmail.Name = "tabEmail";

            // NÃO usar TabPages.Insert aqui: no construtor (antes de a janela existir)
            // o Windows Forms tem um defeito e a aba não fica registada no TabControl
            // (dava "ArgumentOutOfRangeException: índice -1" ao mudar o texto da aba).
            // Solução: tirar o Exportar, juntar o Email e voltar a pôr o Exportar no fim.
            tabPassos.TabPages.Remove(tabExportar);
            tabPassos.TabPages.Add(tabEmail);       // fica na posição PASSO_EMAIL
            tabPassos.TabPages.Add(tabExportar);    // fica na posição PASSO_EXPORTAR (a última)

            // Título
            _lblEmailTitulo = new Label();
            PrepararTitulo(_lblEmailTitulo);

            // "Caixa de texto" grande onde aparece o email escrito
            _lblEmailCaixa = new Label();
            _lblEmailCaixa.AutoSize = false;
            _lblEmailCaixa.BackColor = Color.White;
            _lblEmailCaixa.BorderStyle = BorderStyle.FixedSingle;
            _lblEmailCaixa.TextAlign = ContentAlignment.MiddleCenter;
            _lblEmailCaixa.Font = new Font("Segoe UI", 28F);

            // Teclado no modo email (números, minúsculas, @, .com ...)
            _tecladoEmail = new TecladoVirtual();
            _tecladoEmail.ModoEmail = true;
            _tecladoEmail.TextoAlterado += (s, e) =>
            {
                _lblEmailEstado.Text = "";   // ao escrever, apaga avisos antigos
                MostrarEmailNaCaixa();

                // Se mudar o email depois de confirmar, tem de tocar outra vez em "Enviar"
                if (_postal.Email.Length > 0)
                {
                    _postal.Email = "";
                    AtualizarBotoes();   // a seta direita volta a esconder-se
                }
            };

            // Mensagens: email inválido, a enviar, enviado, erro...
            _lblEmailEstado = new Label();
            _lblEmailEstado.AutoSize = false;
            _lblEmailEstado.TextAlign = ContentAlignment.MiddleCenter;
            _lblEmailEstado.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            _lblEmailEstado.BackColor = Color.Transparent;

            // Autorização (RGPD): sem ela marcada, o email NÃO é enviado
            _consentimento = new CaixaConsentimento();
            _consentimento.MudouEstado += (s, e) =>
            {
                if (_consentimento.Marcado) _lblEmailEstado.Text = "";   // já marcou: apaga o aviso
            };

            // Botão Enviar (vermelho, é o principal)
            _btnEnviarEmail = CriarBotaoGrande();
            MarcarBotao(_btnEnviarEmail, true);
            _btnEnviarEmail.Click += BtnEnviarEmail_Click;

            tabEmail.Controls.AddRange(new Control[]
            {
                _lblEmailTitulo, _lblEmailCaixa, _tecladoEmail, _consentimento, _lblEmailEstado,
                _btnEnviarEmail
            });

            tabEmail.Resize += (s, e) => PosicionarPassoEmail();
            MostrarEmailNaCaixa();
        }

        // ============================================================
        //  POSICIONAR, de cima para baixo:
        //    título
        //    [        caixa do email        ]
        //    [          teclado             ]
        //    mensagem
        //           [ Enviar ]
        // ============================================================
        private void PosicionarPassoEmail()
        {
            if (_tecladoEmail == null) return;

            Rectangle area = AreaUtil(tabEmail, true);   // deixa espaço para a miniatura
            int largura = Math.Min(area.Width, 1000);
            int x = area.X + (area.Width - largura) / 2;

            const int altCaixa = 96;     // caixa de texto grande
            const int altEstado = 40;
            int altConsent = EmPe() ? 190 : 100;   // caixa da autorização (PT + EN)
            int altBotao = EmPe() ? ALT_BOTAO_PE : 76;   // em pé: Enviar grande
            LetraBotoes(EmPe() ? LETRA_BOTAO_PE : LETRA_BOTAO, _btnEnviarEmail);
            const int espaco = 14;

            // o teclado fica com o espaço que sobra (mas nunca demasiado alto)
            int altTitulo = AltTitulo();
            int altTeclado = area.Height - altTitulo - altCaixa - altConsent - altEstado - altBotao - 5 * espaco;
            altTeclado = Math.Max(200, Math.Min(420, altTeclado));

            int altTotal = altTitulo + altCaixa + altTeclado + altConsent + altEstado + altBotao + 5 * espaco;
            int y = area.Y + Math.Max(0, (area.Height - altTotal) / 2);

            PosicionarTitulo(_lblEmailTitulo, tabEmail, true, new Rectangle(x, y, largura, altTitulo));
            y += altTitulo;

            _lblEmailCaixa.SetBounds(x, y, largura, altCaixa);
            y += altCaixa + espaco;

            _tecladoEmail.SetBounds(x, y, largura, altTeclado);
            y += altTeclado + espaco;

            _consentimento.EmPe = EmPe();
            _consentimento.SetBounds(x, y, largura, altConsent);
            y += altConsent + espaco;

            _lblEmailEstado.SetBounds(x, y, largura, altEstado);
            y += altEstado + espaco;

            int largBotao = Math.Min(largura, 480);
            _btnEnviarEmail.SetBounds(x + (largura - largBotao) / 2, y, largBotao, altBotao);
        }

        // Mostra o email escrito (com cursor "|") ou, se estiver vazio, um exemplo a cinzento
        private void MostrarEmailNaCaixa()
        {
            if (_tecladoEmail.Texto.Length == 0)
            {
                _lblEmailCaixa.Text = Idioma.T("email_exemplo");
                _lblEmailCaixa.ForeColor = _corExemplo;
            }
            else
            {
                _lblEmailCaixa.Text = _tecladoEmail.Texto + "|";
                _lblEmailCaixa.ForeColor = Estilo.Vermelho;
            }
        }

        // Mensagem por baixo do teclado (vermelha = problema, verde = correu bem)
        private void MostrarEstadoEmail(string chave, bool sucesso)
        {
            _lblEmailEstado.Text = Idioma.T(chave);
            _lblEmailEstado.ForeColor = sucesso ? _corSucesso : Estilo.Vermelho;
        }

        // ============================================================
        //  ENVIAR
        //  "async void" é a forma normal de um evento esperar por algo
        //  demorado (a internet) sem congelar a janela.
        // ============================================================
        private async void BtnEnviarEmail_Click(object sender, EventArgs e)
        {
            if (_aEnviar) return;

            string email = _tecladoEmail.Texto.Trim();

            if (!EmailPostal.EmailValido(email))
            {
                MostrarEstadoEmail("email_invalido", false);
                return;
            }

            // Sem autorização não se envia nada (a caixa pisca para mostrar onde tocar)
            if (!_consentimento.Marcado)
            {
                MostrarEstadoEmail("email_falta_consentimento", false);
                _consentimento.Piscar();
                return;
            }

            // Email válido: fica guardado no Postal e o passo conta como feito
            _postal.Email = email;
            AtualizarBotoes();   // a seta direita aparece

            if (!EmailPostal.Configurado())
            {
                // A conta de envio ainda não está no Email.secreto.config:
                // o email fica guardado e o visitante segue para o Exportar.
                IrParaPasso(PASSO_EXPORTAR);
                return;
            }

            _aEnviar = true;
            _btnEnviarEmail.Enabled = false;
            MostrarEstadoEmail("email_a_enviar", true);

            try
            {
                await EmailPostal.Enviar(email, _postal);
                MostrarEstadoEmail("email_enviado", true);
                IrParaPasso(PASSO_EXPORTAR);
            }
            catch (Exception)
            {
                // Sem internet, servidor em baixo... avisa, mas deixa seguir (seta direita)
                MostrarEstadoEmail("email_erro", false);
            }
            finally
            {
                _aEnviar = false;
                _btnEnviarEmail.Enabled = true;
            }
        }

        // ============================================================
        //  TRADUÇÕES (chamado pelo AplicarIdiomaPassos)
        // ============================================================
        private void AplicarIdiomaEmail()
        {
            if (tabEmail == null) return;

            tabEmail.Text = Idioma.T("aba_email");
            _lblEmailTitulo.Text = Idioma.T("lbl_email");
            _btnEnviarEmail.Text = Idioma.Comando("email_enviar");
            _tecladoEmail.AtualizarTextos(Idioma.Comando("tecla_espaco"), Idioma.T("tecla_apagar"));
            _lblEmailEstado.Text = "";
            _consentimento.Texto = Idioma.T("email_consentimento");
            _consentimento.TextoIngles = Idioma.MostrarIngles("email_consentimento") ? Idioma.TIngles("email_consentimento") : "";
            MostrarEmailNaCaixa();
        }
    }

    // ============================================================
    //  CAIXA DE AUTORIZAÇÃO grande, feita para o dedo (a CheckBox do Windows é minúscula).
    //  Toca-se em QUALQUER sítio do cartão para marcar/desmarcar.
    //
    //   ┌───────────────────────────────────────────────┐
    //   │ [✓]  Autorizo a Crishome a usar o meu email…   │
    //   │      I agree that Crishome may use…  (azul)    │
    //   └───────────────────────────────────────────────┘
    // ============================================================
    public class CaixaConsentimento : Control
    {
        public event EventHandler MudouEstado;

        private bool _marcado;
        private string _texto = "", _textoIngles = "";
        private readonly Timer _timerPisca = new Timer();
        private int _piscadelas = 0;   // > 0 enquanto está a piscar
        public bool EmPe { get; set; }

        public CaixaConsentimento()
        {
            DoubleBuffered = true;
            Cursor = Cursors.Hand;
            _timerPisca.Interval = 180;
            _timerPisca.Tick += (s, e) =>
            {
                _piscadelas--;
                if (_piscadelas <= 0) _timerPisca.Stop();
                Invalidate();
            };
        }

        public bool Marcado
        {
            get { return _marcado; }
            set { _marcado = value; Invalidate(); if (MudouEstado != null) MudouEstado(this, EventArgs.Empty); }
        }
        public string Texto { get { return _texto; } set { _texto = value ?? ""; Invalidate(); } }
        public string TextoIngles { get { return _textoIngles; } set { _textoIngles = value ?? ""; Invalidate(); } }

        // Chamar a atenção: a borda pisca a vermelho 3 vezes
        public void Piscar()
        {
            _piscadelas = 6;
            _timerPisca.Start();
            Invalidate();
        }

        protected override void OnClick(EventArgs e)
        {
            base.OnClick(e);
            Marcado = !Marcado;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) _timerPisca.Dispose();
            base.Dispose(disposing);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            Rectangle r = new Rectangle(0, 0, Width - 1, Height - 1);

            // cartão branco; a borda fica mais grossa quando está a piscar (ou marcado)
            bool aceso = _piscadelas > 0 && _piscadelas % 2 == 0;
            using (var fundo = new SolidBrush(aceso ? Color.FromArgb(255, 235, 235) : Color.White))
                g.FillRectangle(fundo, r);
            using (var borda = new Pen(Estilo.Vermelho, aceso ? 5 : (_marcado ? 3 : 2)))
                g.DrawRectangle(borda, r);

            // o quadrado da caixa
            int lado = EmPe ? 64 : 38;
            int margem = EmPe ? 22 : 14;
            Rectangle caixa = new Rectangle(margem, (Height - lado) / 2, lado, lado);
            using (var b = new SolidBrush(_marcado ? Estilo.Vermelho : Color.White))
                g.FillRectangle(b, caixa);
            using (var p = new Pen(Estilo.Vermelho, EmPe ? 4 : 3))
                g.DrawRectangle(p, caixa);
            if (_marcado)
            {
                // o "visto" branco
                using (var p = new Pen(Color.White, EmPe ? 8 : 5))
                {
                    p.StartCap = p.EndCap = System.Drawing.Drawing2D.LineCap.Round;
                    p.LineJoin = System.Drawing.Drawing2D.LineJoin.Round;
                    g.DrawLines(p, new[]
                    {
                        new Point(caixa.X + lado * 22 / 100, caixa.Y + lado * 52 / 100),
                        new Point(caixa.X + lado * 42 / 100, caixa.Y + lado * 72 / 100),
                        new Point(caixa.X + lado * 78 / 100, caixa.Y + lado * 30 / 100)
                    });
                }
            }

            // textos à direita: PT (escuro) e EN (azul, itálico)
            int xTexto = caixa.Right + margem;
            Rectangle zona = new Rectangle(xTexto, 6, Width - xTexto - margem, Height - 12);
            bool temIngles = _textoIngles.Length > 0;
            float letraPt = EmPe ? 17F : 11F, letraEn = EmPe ? 16F : 10F;
            var flags = TextFormatFlags.WordBreak | TextFormatFlags.Left | TextFormatFlags.VerticalCenter;
            using (Font fPt = new Font("Segoe UI", letraPt, FontStyle.Bold))
            using (Font fEn = new Font("Segoe UI", letraEn, FontStyle.Italic))
            {
                if (!temIngles)
                {
                    TextRenderer.DrawText(g, _texto, fPt, zona, Estilo.Vermelho, flags);
                    return;
                }
                Size mPt = TextRenderer.MeasureText(g, _texto, fPt, new Size(zona.Width, 9999), TextFormatFlags.WordBreak);
                Size mEn = TextRenderer.MeasureText(g, _textoIngles, fEn, new Size(zona.Width, 9999), TextFormatFlags.WordBreak);
                int espaco = EmPe ? 8 : 3;
                int y = zona.Y + Math.Max(0, (zona.Height - mPt.Height - espaco - mEn.Height) / 2);
                var cima = TextFormatFlags.WordBreak | TextFormatFlags.Left | TextFormatFlags.Top;
                TextRenderer.DrawText(g, _texto, fPt, new Rectangle(zona.X, y, zona.Width, mPt.Height), Estilo.Vermelho, cima);
                TextRenderer.DrawText(g, _textoIngles, fEn, new Rectangle(zona.X, y + mPt.Height + espaco, zona.Width, mEn.Height), Estilo.AzulTexto, cima);
            }
        }
    }
}
