using System;
using System.Collections.Generic;  // para a lista com os nomes dos países
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;                   // para encontrar as imagens das bandeiras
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
        private bool _mudandoPorBotao = false;

        private const int TAM_SETA = 84;   // tamanho da área de cada seta (com espaço para a sombra)

        // Estado de cada seta, para o efeito visual
        private Button _setaSobRato = null;     // seta com o rato por cima
        private Button _setaPressionada = null; // seta a ser clicada

        // Os 10 idiomas (5 em cima, 5 em baixo). A Alemanha vem em primeiro.
        private readonly (string Codigo, string Bandeira, bool Pronto)[] _idiomas =
        {
            ("de", "09_alemanha",       true),
            ("fr", "02_franca",         true),
            ("it", "03_italia",         true),
            ("nl", "04_paises_baixos",  true),
            ("es", "05_espanha",        true),
            ("en", "06_estados_unidos", true),
            ("et", "07_estonia",        true),
            ("en", "08_reino_unido",    true),
            ("pt", "01_portugal",       true),
            ("hi", "10_india",          true)
        };

        // Nomes dos países em cada idioma, pela MESMA ORDEM das bandeiras
        private readonly Dictionary<string, string[]> _nomesPaises = new Dictionary<string, string[]>
        {
            { "pt", new[] { "Alemanha", "França", "Itália", "Países Baixos", "Espanha", "Estados Unidos", "Estónia", "Reino Unido", "Portugal", "Índia" } },
            { "fr", new[] { "Allemagne", "France", "Italie", "Pays-Bas", "Espagne", "États-Unis", "Estonie", "Royaume-Uni", "Portugal", "Inde" } },
            { "it", new[] { "Germania", "Francia", "Italia", "Paesi Bassi", "Spagna", "Stati Uniti", "Estonia", "Regno Unito", "Portogallo", "India" } },
            { "nl", new[] { "Duitsland", "Frankrijk", "Italië", "Nederland", "Spanje", "Verenigde Staten", "Estland", "Verenigd Koninkrijk", "Portugal", "India" } },
            { "es", new[] { "Alemania", "Francia", "Italia", "Países Bajos", "España", "Estados Unidos", "Estonia", "Reino Unido", "Portugal", "India" } },
            { "en", new[] { "Germany", "France", "Italy", "Netherlands", "Spain", "United States", "Estonia", "United Kingdom", "Portugal", "India" } },
            { "et", new[] { "Saksamaa", "Prantsusmaa", "Itaalia", "Madalmaad", "Hispaania", "Ameerika Ühendriigid", "Eesti", "Ühendkuningriik", "Portugal", "India" } },
            { "de", new[] { "Deutschland", "Frankreich", "Italien", "Niederlande", "Spanien", "Vereinigte Staaten", "Estland", "Vereinigtes Königreich", "Portugal", "Indien" } },
            { "hi", new[] { "जर्मनी", "फ़्रांस", "इटली", "नीदरलैंड", "स्पेन", "संयुक्त राज्य", "एस्टोनिया", "यूनाइटेड किंगडम", "पुर्तगाल", "भारत" } }
        };
        private Button[] _botoesIdioma;
        private int _escolhido = 0;

        public string IdiomaEscolhido { get; private set; } = "pt";

        private const int LargBandeira = 220;
        private const int AltBandeira = 140;
        private const int AltFila = 260;

        private readonly Color _corHover = Color.FromArgb(250, 232, 235);

        public FormAssistente()
        {
            InitializeComponent();

            // Visual do Lenço dos Namorados: fundo de linho + borda vermelha em festões
            this.BackColor = Estilo.Linho;
            this.DoubleBuffered = true;
            this.ResizeRedraw = true;
            this.Paint += (s, e) => Estilo.DesenharBorda(e.Graphics, this.ClientRectangle);

            // Os botões passam a ser desenhados por nós (círculo suave + seta)
            ConfigurarSeta(btnAnterior);
            ConfigurarSeta(btnSeguinte);

            // Setas do teclado: tratadas em ProcessCmdKey (mais abaixo)

            // Tela cheia ao abrir + recalcular as posições sempre que o tamanho mudar
            this.Load += (s, e) => { Tela.TelaCheia(this); PosicionarControles(); };
            this.Resize += (s, e) => PosicionarControles();

            // Começa com a bandeira do idioma que já estava ativo
            for (int i = 0; i < _idiomas.Length; i++)
            {
                if (_idiomas[i].Codigo == Idioma.Atual) { _escolhido = i; break; }
            }
            IdiomaEscolhido = _idiomas[_escolhido].Codigo;

            CriarBotoesIdioma();
            CriarPassosNovos();    // passos Modelo, Assinatura e miniatura (FormAssistente.Passos.cs)
            AplicarIdioma();       // traduz a janela e já chama o AtualizarBotoes
        }

        // Prepara o botão para ser desenhado à mão
        private void ConfigurarSeta(Button botao)
        {
            botao.Text = "";
            botao.FlatStyle = FlatStyle.Flat;
            botao.FlatAppearance.BorderSize = 0;

            botao.BackColor = Estilo.Linho;
            botao.FlatAppearance.MouseOverBackColor = Estilo.Linho;
            botao.FlatAppearance.MouseDownBackColor = Estilo.Linho;

            botao.Cursor = Cursors.Hand;
            botao.Size = new Size(TAM_SETA, TAM_SETA);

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
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Estilo.Linho);

            bool sobRato = botao == _setaSobRato;
            bool pressionada = botao == _setaPressionada;

            int folga = pressionada ? 9 : (sobRato ? 4 : 7);
            int diametro = botao.Width - 2 * folga - 4;
            Rectangle circulo = new Rectangle(folga, folga, diametro, diametro);

            if (!pressionada)
            {
                using (SolidBrush sombra = new SolidBrush(Color.FromArgb(45, 0, 0, 0)))
                {
                    g.FillEllipse(sombra, circulo.X + 2, circulo.Y + 4, circulo.Width, circulo.Height);
                }
            }

            Color cor = sobRato ? Color.FromArgb(225, 70, 80) : Estilo.Vermelho;
            using (SolidBrush pincel = new SolidBrush(cor))
            {
                g.FillEllipse(pincel, circulo);
            }

            float cx = circulo.X + circulo.Width / 2f;
            float cy = circulo.Y + circulo.Height / 2f;
            float t = circulo.Width * 0.14f;
            float sentido = (botao == btnSeguinte) ? 1 : -1;

            PointF[] pontos =
            {
                new PointF(cx - sentido * t * 0.5f, cy - t * 1.3f),
                new PointF(cx + sentido * t * 0.8f, cy),
                new PointF(cx - sentido * t * 0.5f, cy + t * 1.3f)
            };

            using (Pen caneta = new Pen(Color.White, 6f))
            {
                caneta.StartCap = LineCap.Round;
                caneta.EndCap = LineCap.Round;
                caneta.LineJoin = LineJoin.Round;
                g.DrawLines(caneta, pontos);
            }
        }

        // Grelha com 10 bandeiras (2 filas de 5) dentro da aba "2 · Idioma"
        private void CriarBotoesIdioma()
        {
            Panel painelScroll = new Panel();
            painelScroll.Dock = DockStyle.Fill;
            painelScroll.AutoScroll = true;
            painelScroll.BackColor = Color.Transparent;

            lblIdioma.AutoSize = false;
            lblIdioma.Dock = DockStyle.Top;
            lblIdioma.Height = 64;
            lblIdioma.TextAlign = ContentAlignment.MiddleCenter;   // centrado, como os outros títulos
            lblIdioma.Font = Estilo.FonteTitulo(22F);               // letra manuscrita do lenço
            lblIdioma.ForeColor = Estilo.Vermelho;
            tabIdioma.Padding = new Padding(10);

            TableLayoutPanel grelha = new TableLayoutPanel();
            grelha.ColumnCount = 5;
            grelha.RowCount = 2;
            grelha.Dock = DockStyle.Top;
            grelha.Height = AltFila * 2;
            grelha.BackColor = Color.Transparent;

            for (int c = 0; c < 5; c++) grelha.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20f));
            for (int l = 0; l < 2; l++) grelha.RowStyles.Add(new RowStyle(SizeType.Absolute, AltFila));

            _botoesIdioma = new Button[_idiomas.Length];

            for (int i = 0; i < _idiomas.Length; i++)
            {
                Button botao = new Button();
                botao.Text = "";
                botao.Tag = i;
                botao.Image = CarregarBandeira(_idiomas[i].Bandeira, LargBandeira, AltBandeira);
                botao.TextImageRelation = TextImageRelation.ImageAboveText;
                botao.ImageAlign = ContentAlignment.MiddleCenter;
                botao.TextAlign = ContentAlignment.MiddleCenter;
                botao.Dock = DockStyle.Fill;
                botao.Margin = new Padding(8);
                botao.FlatStyle = FlatStyle.Flat;
                botao.FlatAppearance.BorderColor = Estilo.Vermelho;
                botao.FlatAppearance.BorderSize = 2;
                botao.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
                botao.Cursor = Cursors.Hand;
                botao.Click += BotaoIdioma_Click;

                grelha.Controls.Add(botao, i % 5, i / 5);
                _botoesIdioma[i] = botao;
            }

            painelScroll.Controls.Add(grelha);
            tabIdioma.Controls.Add(painelScroll);
            painelScroll.BringToFront();

            painelScroll.MouseEnter += (s, e) => painelScroll.Focus();
            foreach (Button b in _botoesIdioma)
                b.MouseEnter += (s, e) => painelScroll.Focus();
        }

        // Procura a imagem na pasta Bandeiras (ao lado do programa ou do projeto)
        private string EncontrarBandeira(string ficheiro)
        {
            string nome = ficheiro + ".png";
            DirectoryInfo pasta = new DirectoryInfo(Application.StartupPath);

            for (int nivel = 0; nivel < 6 && pasta != null; nivel++)
            {
                string caminho = Path.Combine(pasta.FullName, "Bandeiras", nome);
                if (File.Exists(caminho)) return caminho;
                pasta = pasta.Parent;
            }
            return null;
        }

        // Usa o PNG; se não existir, desenha a bandeira com código
        private Image CarregarBandeira(string nome, int largura, int altura)
        {
            Bitmap imagem = new Bitmap(largura, altura);

            using (Graphics g = Graphics.FromImage(imagem))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                Rectangle area;

                string caminho = EncontrarBandeira(nome);
                if (caminho != null)
                {
                    using (Image original = Image.FromFile(caminho))
                    {
                        float escala = Math.Min((float)largura / original.Width, (float)altura / original.Height);
                        int wi = (int)(original.Width * escala);
                        int hi = (int)(original.Height * escala);
                        area = new Rectangle((largura - wi) / 2, (altura - hi) / 2, wi, hi);
                        g.DrawImage(original, area);
                    }
                }
                else
                {
                    int w = largura;
                    int h = largura * 2 / 3;
                    if (h > altura) { h = altura; w = altura * 3 / 2; }
                    area = new Rectangle((largura - w) / 2, (altura - h) / 2, w, h);
                    DesenharBandeira(g, nome, area);
                }

                using (Pen caneta = new Pen(Color.FromArgb(170, 170, 170)))
                    g.DrawRectangle(caneta, area.X, area.Y, area.Width - 1, area.Height - 1);
            }
            return imagem;
        }

        private static void DesenharBandeira(Graphics g, string nome, Rectangle r)
        {
            switch (nome)
            {
                case "09_alemanha": Faixas(g, r, true, Cor("#000000"), Cor("#DD0000"), Cor("#FFCE00")); break;
                case "02_franca": Faixas(g, r, false, Cor("#002395"), Color.White, Cor("#ED2939")); break;
                case "03_italia": Faixas(g, r, false, Cor("#009246"), Color.White, Cor("#CE2B37")); break;
                case "04_paises_baixos": Faixas(g, r, true, Cor("#AE1C28"), Color.White, Cor("#21468B")); break;
                case "07_estonia": Faixas(g, r, true, Cor("#0072CE"), Color.Black, Color.White); break;
                case "05_espanha": Faixas(g, r, true, Cor("#AA151B"), Cor("#F1BF00"), Cor("#F1BF00"), Cor("#AA151B")); break;
                case "10_india": DesenharIndia(g, r); break;
                case "06_estados_unidos": DesenharEUA(g, r); break;
                case "08_reino_unido": DesenharReinoUnido(g, r); break;
                case "01_portugal": DesenharPortugal(g, r); break;
            }
        }

        private static Color Cor(string hex)
        {
            return ColorTranslator.FromHtml(hex);
        }

        private static void Faixas(Graphics g, Rectangle r, bool horizontais, params Color[] cores)
        {
            int n = cores.Length;
            for (int i = 0; i < n; i++)
            {
                Rectangle parte;
                if (horizontais)
                {
                    int y0 = r.Y + r.Height * i / n;
                    int y1 = r.Y + r.Height * (i + 1) / n;
                    parte = new Rectangle(r.X, y0, r.Width, y1 - y0);
                }
                else
                {
                    int x0 = r.X + r.Width * i / n;
                    int x1 = r.X + r.Width * (i + 1) / n;
                    parte = new Rectangle(x0, r.Y, x1 - x0, r.Height);
                }
                using (SolidBrush pincel = new SolidBrush(cores[i]))
                    g.FillRectangle(pincel, parte);
            }
        }

        private static void Estrela(Graphics g, float cx, float cy, float raio, Color cor)
        {
            PointF[] pontos = new PointF[10];
            for (int i = 0; i < 10; i++)
            {
                double angulo = -Math.PI / 2 + i * Math.PI / 5;
                float rr = (i % 2 == 0) ? raio : raio * 0.4f;
                pontos[i] = new PointF(cx + (float)(rr * Math.Cos(angulo)),
                                       cy + (float)(rr * Math.Sin(angulo)));
            }
            using (SolidBrush pincel = new SolidBrush(cor))
                g.FillPolygon(pincel, pontos);
        }

        private static void DesenharIndia(Graphics g, Rectangle r)
        {
            Faixas(g, r, true, Cor("#FF9933"), Color.White, Cor("#138808"));
            float cx = r.X + r.Width / 2f;
            float cy = r.Y + r.Height / 2f;
            float raio = r.Height / 8f;

            using (Pen aro = new Pen(Cor("#000080"), Math.Max(1.5f, raio / 6f)))
                g.DrawEllipse(aro, cx - raio, cy - raio, raio * 2, raio * 2);

            using (Pen raios = new Pen(Cor("#000080"), Math.Max(1f, raio / 14f)))
            {
                for (int i = 0; i < 24; i++)
                {
                    double angulo = i * Math.PI / 12;
                    g.DrawLine(raios, cx, cy,
                               cx + (float)(raio * Math.Cos(angulo)),
                               cy + (float)(raio * Math.Sin(angulo)));
                }
            }
        }

        private static void DesenharEUA(Graphics g, Rectangle r)
        {
            Color vermelho = Cor("#B22234");
            for (int i = 0; i < 13; i++)
            {
                float y0 = r.Y + r.Height * i / 13f;
                float y1 = r.Y + r.Height * (i + 1) / 13f;
                using (SolidBrush pincel = new SolidBrush(i % 2 == 0 ? vermelho : Color.White))
                    g.FillRectangle(pincel, r.X, y0, r.Width, y1 - y0 + 0.5f);
            }

            float cantoL = r.Width * 0.4f;
            float cantoA = r.Height * 7f / 13f;
            using (SolidBrush azul = new SolidBrush(Cor("#3C3B6E")))
                g.FillRectangle(azul, r.X, r.Y, cantoL, cantoA);

            float raioEstrela = cantoA / 9f * 0.4f;
            for (int fila = 0; fila < 9; fila++)
            {
                int quantas = (fila % 2 == 0) ? 6 : 5;
                for (int c = 0; c < quantas; c++)
                {
                    int posicao = (fila % 2 == 0) ? 2 * c + 1 : 2 * c + 2;
                    float x = r.X + cantoL * posicao / 12f;
                    float y = r.Y + cantoA * (fila + 1) / 10f;
                    Estrela(g, x, y, raioEstrela, Color.White);
                }
            }
        }

        private static void DesenharReinoUnido(Graphics g, Rectangle r)
        {
            Color azul = Cor("#012169");
            Color vermelho = Cor("#C8102E");
            float h = r.Height;

            g.SetClip(r);
            using (SolidBrush pincel = new SolidBrush(azul))
                g.FillRectangle(pincel, r);

            using (Pen diagBranca = new Pen(Color.White, h / 5f))
            {
                g.DrawLine(diagBranca, r.Left, r.Top, r.Right, r.Bottom);
                g.DrawLine(diagBranca, r.Right, r.Top, r.Left, r.Bottom);
            }
            using (Pen diagVermelha = new Pen(vermelho, h / 15f))
            {
                g.DrawLine(diagVermelha, r.Left, r.Top, r.Right, r.Bottom);
                g.DrawLine(diagVermelha, r.Right, r.Top, r.Left, r.Bottom);
            }

            float meioX = r.X + r.Width / 2f;
            float meioY = r.Y + h / 2f;
            using (SolidBrush branco = new SolidBrush(Color.White))
            {
                g.FillRectangle(branco, r.X, meioY - h / 6f, r.Width, h / 3f);
                g.FillRectangle(branco, meioX - h / 6f, r.Y, h / 3f, h);
            }
            using (SolidBrush verm = new SolidBrush(vermelho))
            {
                g.FillRectangle(verm, r.X, meioY - h / 10f, r.Width, h / 5f);
                g.FillRectangle(verm, meioX - h / 10f, r.Y, h / 5f, h);
            }
            g.ResetClip();
        }

        private static void DesenharPortugal(Graphics g, Rectangle r)
        {
            Color vermelho = Cor("#DA291C");
            float divisao = r.Width * 2f / 5f;

            using (SolidBrush verde = new SolidBrush(Cor("#046A38")))
                g.FillRectangle(verde, r.X, r.Y, divisao, r.Height);
            using (SolidBrush verm = new SolidBrush(vermelho))
                g.FillRectangle(verm, r.X + divisao, r.Y, r.Width - divisao, r.Height);

            float cx = r.X + divisao;
            float cy = r.Y + r.Height / 2f;
            float raio = r.Height * 0.25f;

            using (Pen amarelo = new Pen(Cor("#FFE900"), Math.Max(1.5f, raio / 8f)))
            {
                g.DrawEllipse(amarelo, cx - raio, cy - raio, raio * 2, raio * 2);
                g.DrawEllipse(amarelo, cx - raio, cy - raio * 0.35f, raio * 2, raio * 0.7f);
                g.DrawLine(amarelo, cx - raio, cy, cx + raio, cy);
            }

            float ew = raio * 1.1f;
            float eh = raio * 1.3f;
            RectangleF escudo = new RectangleF(cx - ew / 2, cy - eh / 2, ew, eh);
            using (SolidBrush verm = new SolidBrush(vermelho))
                g.FillRectangle(verm, escudo);
            using (Pen contorno = new Pen(Cor("#FFE900"), 1f))
                g.DrawRectangle(contorno, escudo.X, escudo.Y, escudo.Width, escudo.Height);

            float borda = ew * 0.15f;
            RectangleF interior = new RectangleF(escudo.X + borda, escudo.Y + borda,
                                                 escudo.Width - 2 * borda, escudo.Height - 2 * borda);
            using (SolidBrush branco = new SolidBrush(Color.White))
                g.FillRectangle(branco, interior);

            float q = raio * 0.17f;
            float d = raio * 0.21f;
            float icx = interior.X + interior.Width / 2f;
            float icy = interior.Y + interior.Height / 2f;
            PointF[] centros =
            {
                new PointF(icx, icy - d), new PointF(icx - d, icy), new PointF(icx, icy),
                new PointF(icx + d, icy), new PointF(icx, icy + d)
            };
            using (SolidBrush azul = new SolidBrush(Cor("#003399")))
            {
                foreach (PointF c in centros)
                    g.FillRectangle(azul, c.X - q / 2, c.Y - q / 2, q, q);
            }
        }

        // Corre quando se carrega em QUALQUER bandeira
        private void BotaoIdioma_Click(object sender, EventArgs e)
        {
            Button botao = (Button)sender;
            _escolhido = (int)botao.Tag;
            IdiomaEscolhido = _idiomas[_escolhido].Codigo;
            Idioma.Atual = _idiomas[_escolhido].Pronto ? IdiomaEscolhido : "pt";
            AplicarIdioma();

            // Passo 1 feito: guarda no Postal e avança sozinho para o Modelo
            _idiomaTocado = true;
            _postal.Idioma = Idioma.Atual;
            IrParaPasso(PASSO_MODELO);
        }

        // Troca todos os textos da janela para o idioma atual
        private void AplicarIdioma()
        {
            this.Text = Idioma.T("titulo_janela");

            tabIdioma.Text = Idioma.T("aba_idioma");
            tabModelo.Text = Idioma.T("aba_modelo");
            tabMensagem.Text = Idioma.T("aba_mensagem");
            tabPrevisualizacao.Text = Idioma.T("aba_previsualizacao");
            tabExportar.Text = Idioma.T("aba_exportar");

            lblIdioma.Text = Idioma.T("lbl_idioma");
            lblModelo.Text = Idioma.T("lbl_modelo");
            lblPrevisualizacao.Text = Idioma.T("lbl_previsualizacao");
            lblExportar.Text = Idioma.T("lbl_exportar");

            lblPara.Text = Idioma.T("para");
            lblDe.Text = Idioma.T("de");
            lblTexto.Text = Idioma.T("mensagem");

            AtualizarBotoes();   // mostra/esconde a seta direita

            string[] nomes = _nomesPaises.ContainsKey(IdiomaEscolhido)
                ? _nomesPaises[IdiomaEscolhido]
                : _nomesPaises["pt"];

            for (int i = 0; i < _botoesIdioma.Length; i++)
            {
                Button botao = _botoesIdioma[i];
                botao.Text = nomes[i];
                bool escolhido = i == _escolhido;
                botao.BackColor = escolhido ? Estilo.Vermelho : Color.White;
                botao.ForeColor = escolhido ? Color.White : Estilo.Vermelho;
                botao.FlatAppearance.BorderSize = escolhido ? 4 : 2;
                botao.FlatAppearance.MouseOverBackColor = escolhido ? Estilo.Vermelho : _corHover;
            }

            AplicarIdiomaPassos();   // textos dos passos novos
        }

        // ------------------------------------------------------------
        //  Setas do teclado: <- volta, -> avança.
        //  Usamos ProcessCmdKey (e não KeyDown) porque o Windows trata as
        //  setas ANTES do KeyDown: se um botão tiver o foco (por exemplo,
        //  depois de tocar em "Reta"), as setas só saltavam de botão em botão.
        //  O ProcessCmdKey corre primeiro que tudo, por isso funciona sempre.
        // ------------------------------------------------------------
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            // Num campo de texto, as setas servem para mexer o cursor no texto.
            // (Para voltar a usar as setas, basta tocar fora do campo.)
            if (!(this.ActiveControl is TextBox))
            {
                if (keyData == Keys.Left)
                {
                    btnAnterior.PerformClick();
                    return true;   // tecla tratada: o Windows não faz mais nada com ela
                }
                if (keyData == Keys.Right)
                {
                    if (btnSeguinte.Visible) btnSeguinte.PerformClick();
                    return true;
                }
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        // Abas no meio, seta esquerda na lateral ESQUERDA e seta direita na lateral DIREITA
        private void PosicionarControles()
        {
            const int margem = 24;
            const int espaco = 16;

            int larguraLateral = margem + TAM_SETA + espaco;
            int meioAltura = (ClientSize.Height - TAM_SETA) / 2;

            tabPassos.SetBounds(larguraLateral, margem + 4,
                                ClientSize.Width - 2 * larguraLateral,
                                ClientSize.Height - 2 * margem - 8);

            btnAnterior.SetBounds(margem, meioAltura, TAM_SETA, TAM_SETA);
            btnSeguinte.SetBounds(ClientSize.Width - margem - TAM_SETA, meioAltura, TAM_SETA, TAM_SETA);

            PosicionarPassosNovos();   // miniatura e conteúdo centrado dos passos novos
        }

        // Muda para a aba pedida (liberando o "cadeado" só durante a troca)
        private void IrParaPasso(int novoIndice)
        {
            _mudandoPorBotao = true;
            tabPassos.SelectedIndex = novoIndice;
            _mudandoPorBotao = false;

            AtualizarBotoes();
            AtualizarMiniatura();   // mostra/esconde a miniatura do lenço no canto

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
            // A seta direita só aparece se o passo atual já estiver feito
            btnSeguinte.Visible = !ultimoPasso && PassoConcluido(tabPassos.SelectedIndex);
        }

        private void btnSeguinte_Click(object sender, EventArgs e)
        {
            bool ultimoPasso = tabPassos.SelectedIndex == tabPassos.TabCount - 1;
            if (ultimoPasso) return;
            if (!PassoConcluido(tabPassos.SelectedIndex)) return;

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
            if (!_mudandoPorBotao)
            {
                e.Cancel = true;
            }
        }

        private void tabIdioma_Click(object sender, EventArgs e)
        {

        }
    }
}