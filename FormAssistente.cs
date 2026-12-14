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
    public partial class FormAssistente : Form, IMessageFilter
    {
        // Temporizador que devolve a aplicação à tela inicial após inatividade.
        // O temporizador só funciona na última página (lenço final + QR Code).
        private const int TEMPO_INATIVIDADE_MS = 60000; // 60 segundos
        private readonly System.Windows.Forms.Timer _timerInatividade;
        private bool _filtroMensagensAtivo = false;

        // Truque: o TabControl só pode mudar de aba quando for pelas NOSSAS setas.
        private bool _mudandoPorBotao = false;

        private const int TAM_SETA = 84;   // tamanho da área de cada seta (com espaço para a sombra)

        // Botão "OK" da Pré-visualização (é a seta direita, maior e a pulsar)
        private const int TAM_OK = 150;            // área do botão (com espaço para a onda)

        // EM PÉ (totem): as setas vão para BAIXO do ecrã e ficam maiores
        private const int TAM_SETA_PE = 120;
        private const int TAM_OK_PE = 190;
        private Timer _timerPulso;                 // faz a onda "respirar"
        private float _fasePulso = 0f;             // 0 a 1: onde vai a onda

        // Estado de cada seta, para o efeito visual
        private Button _setaSobRato = null;     // seta com o rato por cima
        private Button _setaPressionada = null; // seta a ser clicada

        // As 9 bandeiras (grelha 3 x 3). Portugal e o inglês (Reino Unido) vêm primeiro,
        // a pedido do professor; a bandeira dos Estados Unidos saiu.
        // (O nome do ficheiro em Bandeiras\ mantém-se, por isso os números não seguem a ordem.)
        private readonly (string Codigo, string Bandeira, bool Pronto)[] _idiomas =
        {
            ("pt", "01_portugal",       true),
            ("en", "08_reino_unido",    true),
            ("de", "09_alemanha",       true),
            ("fr", "02_franca",         true),
            ("it", "03_italia",         true),
            ("nl", "04_paises_baixos",  true),
            ("es", "05_espanha",        true),
            ("et", "07_estonia",        true),
            ("hi", "10_india",          true)
        };

        // Nomes dos países em cada idioma, pela MESMA ORDEM das bandeiras
        // (agora não aparecem no ecrã: só bandeiras. Ficam para o caso de voltarem.)
        private readonly Dictionary<string, string[]> _nomesPaises = new Dictionary<string, string[]>
        {
            { "pt", new[] { "Portugal", "Reino Unido", "Alemanha", "França", "Itália", "Países Baixos", "Espanha", "Estónia", "Índia" } },
            { "fr", new[] { "Portugal", "Royaume-Uni", "Allemagne", "France", "Italie", "Pays-Bas", "Espagne", "Estonie", "Inde" } },
            { "it", new[] { "Portogallo", "Regno Unito", "Germania", "Francia", "Italia", "Paesi Bassi", "Spagna", "Estonia", "India" } },
            { "nl", new[] { "Portugal", "Verenigd Koninkrijk", "Duitsland", "Frankrijk", "Italië", "Nederland", "Spanje", "Estland", "India" } },
            { "es", new[] { "Portugal", "Reino Unido", "Alemania", "Francia", "Italia", "Países Bajos", "España", "Estonia", "India" } },
            { "en", new[] { "Portugal", "United Kingdom", "Germany", "France", "Italy", "Netherlands", "Spain", "Estonia", "India" } },
            { "et", new[] { "Portugal", "Ühendkuningriik", "Saksamaa", "Prantsusmaa", "Itaalia", "Madalmaad", "Hispaania", "Eesti", "India" } },
            { "de", new[] { "Portugal", "Vereinigtes Königreich", "Deutschland", "Frankreich", "Italien", "Niederlande", "Spanien", "Estland", "Indien" } },
            { "hi", new[] { "पुर्तगाल", "यूनाइटेड किंगडम", "जर्मनी", "फ़्रांस", "इटली", "नीदरलैंड", "स्पेन", "एस्टोनिया", "भारत" } }
        };
        private Button[] _botoesIdioma;
        private int _escolhido = 0;

        public string IdiomaEscolhido { get; private set; } = "pt";

        private const int LargBandeira = 220;
        private const int AltBandeira = 140;
        private const int AltFila = 260;

        // Raio dos cantos arredondados das bandeiras (em píxeis)
        private const int RaioCantoBandeira = 18;

        // Raio dos cantos arredondados dos cartões (o quadrado vermelho à volta de cada bandeira)
        private const int RaioCantoCartao = 16;

        // Opção do passo Idioma: mostrar os nomes dos países por baixo das bandeiras?
        // true  = bandeira + nome      false = só a bandeira
        // O professor pediu SÓ BANDEIRAS: fica false e a barra dos botões está escondida
        private bool _mostrarNomes = false;
        private Button _btnComNomes, _btnSoBandeiras;

        // Por baixo do título vermelho: "Choose your language", a azul (sempre em inglês)
        private Label _lblIdiomaIngles;

        private readonly Color _corHover = Color.FromArgb(250, 232, 235);

        public FormAssistente()
        {
            InitializeComponent();

            // Temporizador de inatividade (60 segundos)
            _timerInatividade = new System.Windows.Forms.Timer();
            _timerInatividade.Interval = TEMPO_INATIVIDADE_MS;
            _timerInatividade.Tick += TimerInatividade_Tick;
            this.FormClosed += FormAssistente_FormClosed;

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

            // Aparecer SUAVE: a janela começa invisível e aparece num fade de ~0,2 s,
            // depois de tudo arrumado (assim não se vê a janela a "montar-se")
            this.Opacity = 0;
            this.Shown += (s, e) => { if (_modoPrints) Opacity = 1; else Tela.AparecerSuave(this); };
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

            // Botão OK (Pré-visualização): círculo no MEIO da área, com uma onda à volta
            bool modoOk = botao == btnSeguinte && tabPassos.SelectedIndex == PASSO_PREVISUALIZACAO;
            if (modoOk)
            {
                int d = (int)(botao.Width * (pressionada ? 0.58f : 0.62f));
                circulo = new Rectangle((botao.Width - d) / 2, (botao.Height - d) / 2, d, d);

                // A ONDA: um anel que cresce do círculo até à borda e vai desaparecendo
                float raio0 = d / 2f;
                float raioMax = botao.Width / 2f - 2;
                float raio = raio0 + (raioMax - raio0) * _fasePulso;
                int alfa = (int)(140 * (1f - _fasePulso));   // transparente no fim
                float cx0 = botao.Width / 2f, cy0 = botao.Height / 2f;
                using (SolidBrush onda = new SolidBrush(Color.FromArgb(alfa, Estilo.Vermelho)))
                    g.FillEllipse(onda, cx0 - raio, cy0 - raio, raio * 2, raio * 2);
            }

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

            // Na Pré-visualização, a seta direita vira o botão "OK"
            // (a mesma bolinha vermelha, no mesmo sítio, mas com OK escrito)
            if (modoOk)
            {
                using (Font letra = new Font("Segoe UI", circulo.Width * 0.36f, FontStyle.Bold, GraphicsUnit.Pixel))
                using (StringFormat centro = new StringFormat())
                {
                    centro.Alignment = StringAlignment.Center;
                    centro.LineAlignment = StringAlignment.Center;
                    g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAlias;
                    g.DrawString(Idioma.T("btn_ok"), letra, Brushes.White, circulo, centro);
                }
                return;
            }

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

        // Grelha com as bandeiras (3 x 3) dentro da aba "Idioma"
        private void CriarBotoesIdioma()
        {
            Panel painelScroll = new Panel();
            painelScroll.Dock = DockStyle.Fill;
            painelScroll.AutoScroll = true;
            painelScroll.BackColor = Color.Transparent;

            lblIdioma.AutoSize = false;
            lblIdioma.Dock = DockStyle.None;   // posição calculada em CentrarPassoIdioma (junto às bandeiras)
            lblIdioma.Height = ALT_TITULO;                          // título maior (igual aos outros passos)
            lblIdioma.TextAlign = ContentAlignment.MiddleCenter;   // centrado, como os outros títulos
            lblIdioma.Font = Estilo.FonteTitulo(TAM_LETRA_TITULO);  // letra manuscrita do lenço
            lblIdioma.ForeColor = Estilo.Vermelho;
            lblIdioma.BackColor = Color.Transparent;                // deixa ver as figuras do fundo
            tabIdioma.Padding = new Padding(10);

            // "Choose your language", a AZUL, com a mesma letra, LÁ EM BAIXO no ecrã
            // (por baixo das bandeiras).
            // Fica SEMPRE em inglês (é para quem não percebe português) e por isso não
            // passa pelo Idioma.T. Quando o idioma escolhido já é o inglês, esconde-se
            // (senão aparecia a mesma frase duas vezes). Ver AplicarIdioma.
            _lblIdiomaIngles = new Label();
            _lblIdiomaIngles.AutoSize = false;
            _lblIdiomaIngles.Dock = DockStyle.None;   // por baixo das bandeiras (CentrarPassoIdioma)
            _lblIdiomaIngles.Height = ALT_TITULO;
            _lblIdiomaIngles.TextAlign = ContentAlignment.MiddleCenter;
            _lblIdiomaIngles.Font = Estilo.FonteTitulo(TAM_LETRA_TITULO * 0.85f);
            _lblIdiomaIngles.ForeColor = Estilo.AzulTexto;
            _lblIdiomaIngles.BackColor = Color.Transparent;
            _lblIdiomaIngles.Text = "Choose your language";
            tabIdioma.Controls.Add(_lblIdiomaIngles);
            _lblIdiomaIngles.BringToFront();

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

                // Cartão com os cantos redondos: somos nós que o desenhamos
                botao.Paint += DesenharCartaoBandeira;
                botao.MouseEnter += (s, e) => botao.Invalidate();   // redesenha com a cor de "hover"
                botao.MouseLeave += (s, e) => botao.Invalidate();

                grelha.Controls.Add(botao, i % 5, i / 5);
                _botoesIdioma[i] = botao;
            }

            painelScroll.Controls.Add(grelha);

            // Barra com a opção [ Com nomes ] [ Só bandeiras ], por baixo do título
            // ESCONDIDA: o professor pediu só bandeiras (sem nomes). Para voltar, Visible = true.
            Panel barraNomes = CriarBarraNomes();
            barraNomes.Visible = false;
            tabIdioma.Controls.Add(barraNomes);
            barraNomes.BringToFront();

            tabIdioma.Controls.Add(painelScroll);
            painelScroll.BringToFront();
            lblIdioma.BringToFront();          // os títulos ficam por cima do painel das bandeiras
            _lblIdiomaIngles.BringToFront();
            // Ordem de cima para baixo: título, (barra escondida), bandeiras, "Choose your language"

            painelScroll.MouseEnter += (s, e) => painelScroll.Focus();
            foreach (Button b in _botoesIdioma)
                b.MouseEnter += (s, e) => painelScroll.Focus();
        }

        // ------------------------------------------------------------
        //  Barra com os dois botões: [ Com nomes ] [ Só bandeiras ]
        //  Funciona como os botões Reta/Inclinada: o escolhido fica vermelho.
        // ------------------------------------------------------------
        private Panel CriarBarraNomes()
        {
            Panel barra = new Panel();
            barra.Dock = DockStyle.Top;
            barra.Height = 80;
            barra.BackColor = Color.Transparent;

            _btnComNomes = CriarBotaoGrande();       // mesmo estilo dos outros botões
            _btnSoBandeiras = CriarBotaoGrande();
            _btnComNomes.Click += (s, e) => MudarMostrarNomes(true);
            _btnSoBandeiras.Click += (s, e) => MudarMostrarNomes(false);

            barra.Controls.Add(_btnComNomes);
            barra.Controls.Add(_btnSoBandeiras);

            // Os dois botões ficam lado a lado, no meio da barra
            barra.Resize += (s, e) =>
            {
                const int largBotao = 280;
                const int altBotao = 60;
                const int espaco = 12;
                int x = (barra.ClientSize.Width - (2 * largBotao + espaco)) / 2;
                int y = (barra.ClientSize.Height - altBotao) / 2;
                _btnComNomes.SetBounds(x, y, largBotao, altBotao);
                _btnSoBandeiras.SetBounds(x + largBotao + espaco, y, largBotao, altBotao);
            };

            return barra;
        }

        // true = mostra os nomes por baixo das bandeiras; false = só bandeiras
        private void MudarMostrarNomes(bool mostrar)
        {
            _mostrarNomes = mostrar;
            AplicarIdioma();   // volta a escrever (ou apagar) os nomes nos botões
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

        // Usa o PNG; se não existir, desenha a bandeira com código.
        // A bandeira fica com os CANTOS ARREDONDADOS.
        // Como se faz (analogia: cortar com um molde de bolachas):
        //   1) desenhamos a bandeira normal (retangular) numa imagem à parte;
        //   2) "pintamos" um retângulo de cantos redondos usando essa imagem como tinta;
        //   3) o que fica fora dos cantos fica transparente.
        private Image CarregarBandeira(string nome, int largura, int altura)
        {
            Bitmap imagem = new Bitmap(largura, altura);   // começa transparente

            // a) Onde fica a bandeira dentro da imagem (centrada)
            string caminho = EncontrarBandeira(nome);
            Image original = caminho != null ? Image.FromFile(caminho) : null;
            Rectangle area;

            if (original != null)
            {
                float escala = Math.Min((float)largura / original.Width, (float)altura / original.Height);
                int wi = (int)(original.Width * escala);
                int hi = (int)(original.Height * escala);
                area = new Rectangle((largura - wi) / 2, (altura - hi) / 2, wi, hi);
            }
            else
            {
                int w = largura;
                int h = largura * 2 / 3;
                if (h > altura) { h = altura; w = altura * 3 / 2; }
                area = new Rectangle((largura - w) / 2, (altura - h) / 2, w, h);
            }

            // b) Desenha a bandeira retangular numa imagem à parte, do tamanho certo
            using (Bitmap retangular = new Bitmap(area.Width, area.Height))
            {
                using (Graphics gb = Graphics.FromImage(retangular))
                {
                    gb.SmoothingMode = SmoothingMode.AntiAlias;
                    gb.InterpolationMode = InterpolationMode.HighQualityBicubic;
                    Rectangle tudo = new Rectangle(0, 0, area.Width, area.Height);

                    if (original != null) gb.DrawImage(original, tudo);
                    else DesenharBandeira(gb, nome, tudo);
                }
                if (original != null) original.Dispose();

                // c) Recorta com os cantos redondos e põe uma borda fina cinzenta
                using (Graphics g = Graphics.FromImage(imagem))
                using (GraphicsPath forma = RetanguloArredondado(area, RaioCantoBandeira))
                using (TextureBrush tinta = new TextureBrush(retangular))
                using (Pen caneta = new Pen(Color.FromArgb(170, 170, 170)))
                {
                    g.SmoothingMode = SmoothingMode.AntiAlias;   // cantos suaves, sem "escadinhas"
                    tinta.TranslateTransform(area.X, area.Y);    // a "tinta" começa no canto da bandeira
                    g.FillPath(tinta, forma);
                    g.DrawPath(caneta, forma);
                }
            }
            return imagem;
        }

        // ------------------------------------------------------------
        //  Desenha o cartão de cada bandeira com os CANTOS REDONDOS.
        //  O Windows desenha os botões sempre quadrados, por isso:
        //    1) apagamos o desenho normal com a cor do fundo (linho);
        //    2) desenhamos o cartão redondo (fundo + borda vermelha);
        //    3) desenhamos a bandeira e, se houver, o nome por baixo.
        //  As cores e a grossura da borda continuam a vir do AplicarIdioma().
        // ------------------------------------------------------------
        private void DesenharCartaoBandeira(object sender, PaintEventArgs e)
        {
            Button botao = (Button)sender;
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;   // curvas suaves

            // 1) Apaga o botão quadrado
            g.Clear(Estilo.Linho);

            // 2) Fundo: cor normal, ou cor de "hover" se o rato estiver por cima
            bool sobRato = botao.ClientRectangle.Contains(botao.PointToClient(Cursor.Position));
            Color fundo = sobRato ? botao.FlatAppearance.MouseOverBackColor : botao.BackColor;

            int borda = botao.FlatAppearance.BorderSize;   // 2 normal, 4 escolhido
            Rectangle r = new Rectangle(borda / 2, borda / 2, botao.Width - borda, botao.Height - borda);

            using (GraphicsPath forma = RetanguloArredondado(r, RaioCantoCartao))
            using (SolidBrush pincel = new SolidBrush(fundo))
            using (Pen caneta = new Pen(Estilo.Vermelho, borda))
            {
                g.FillPath(pincel, forma);
                g.DrawPath(caneta, forma);
            }

            // 3) Bandeira + nome por baixo, tudo centrado
            Image imagem = botao.Image;
            if (imagem == null) return;

            bool temTexto = botao.Text.Length > 0;
            Size tamTexto = temTexto ? TextRenderer.MeasureText(botao.Text, botao.Font) : Size.Empty;
            int espaco = temTexto ? 6 : 0;
            int alturaBloco = imagem.Height + espaco + tamTexto.Height;
            int y = (botao.Height - alturaBloco) / 2;

            g.DrawImage(imagem, (botao.Width - imagem.Width) / 2, y, imagem.Width, imagem.Height);

            if (temTexto)
            {
                Rectangle zonaTexto = new Rectangle(0, y + imagem.Height + espaco, botao.Width, tamTexto.Height);
                TextRenderer.DrawText(g, botao.Text, botao.Font, zonaTexto, botao.ForeColor,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            }
        }

        // Caminho de um retângulo com os 4 cantos redondos (cada canto é um quarto de círculo)
        private static GraphicsPath RetanguloArredondado(Rectangle r, int raio)
        {
            int d = raio * 2;   // diâmetro do círculo de cada canto
            // o retângulo vai até Right-1 / Bottom-1 para a borda não ficar cortada
            int direita = r.Right - 1;
            int baixo = r.Bottom - 1;

            GraphicsPath caminho = new GraphicsPath();
            caminho.AddArc(r.X, r.Y, d, d, 180, 90);                 // canto superior esquerdo
            caminho.AddArc(direita - d, r.Y, d, d, 270, 90);         // canto superior direito
            caminho.AddArc(direita - d, baixo - d, d, d, 0, 90);     // canto inferior direito
            caminho.AddArc(r.X, baixo - d, d, d, 90, 90);            // canto inferior esquerdo
            caminho.CloseFigure();
            return caminho;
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
            _lblIdiomaIngles.Visible = Idioma.Atual != "en";   // em inglês já está no título vermelho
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
                botao.Text = _mostrarNomes ? nomes[i] : "";   // sem nome = só a bandeira
                bool escolhido = i == _escolhido;
                botao.BackColor = escolhido ? Estilo.Vermelho : Color.White;
                botao.ForeColor = escolhido ? Color.White : Estilo.Vermelho;
                botao.FlatAppearance.BorderSize = escolhido ? 4 : 2;
                botao.FlatAppearance.MouseOverBackColor = escolhido ? Estilo.Vermelho : _corHover;
            }

            // Botões da opção dos nomes: texto traduzido + qual está escolhido
            _btnComNomes.Text = Idioma.T("idioma_com_nomes");
            _btnSoBandeiras.Text = Idioma.T("idioma_so_bandeiras");
            MarcarBotao(_btnComNomes, _mostrarNomes);
            MarcarBotao(_btnSoBandeiras, !_mostrarNomes);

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

            // EM PÉ: setas em baixo (ao alcance da mão), a aba usa a largura toda
            if (EmPe())
            {
                int barraSetas = TAM_SETA_PE + espaco;
                tabPassos.SetBounds(margem, margem + 4,
                                    ClientSize.Width - 2 * margem,
                                    ClientSize.Height - 2 * margem - 8 - barraSetas);
                btnAnterior.SetBounds(margem + 20, ClientSize.Height - margem - TAM_SETA_PE,
                                      TAM_SETA_PE, TAM_SETA_PE);
                PosicionarSetaDireita();
                PosicionarPassosNovos();
                return;
            }

            int larguraLateral = margem + TAM_SETA + espaco;
            int meioAltura = (ClientSize.Height - TAM_SETA) / 2;

            tabPassos.SetBounds(larguraLateral, margem + 4,
                                ClientSize.Width - 2 * larguraLateral,
                                ClientSize.Height - 2 * margem - 8);

            btnAnterior.SetBounds(margem, meioAltura, TAM_SETA, TAM_SETA);
            PosicionarSetaDireita();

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

            // Passo final: o QR Code aparece logo, sem ter de tocar num botão
            if (novoIndice == PASSO_EXPORTAR)
                GerarQrCode();

            // O temporizador só fica ativo na última página (lenço + QR Code).
            AtualizarTemporizadorInatividade();

            // Devolve o foco à navegação depois de mudar de página
            BeginInvoke(new Action(() =>
            {
                tabPassos.Focus();
            }));
        }

        // ============================================================
        //  INATIVIDADE
        //  Na última página, se ninguém mexer durante 60 segundos,
        //  o assistente fecha e volta a aparecer a tela inicial.
        // ============================================================

        // Ativa o temporizador apenas na página final e reinicia a contagem.
        private void AtualizarTemporizadorInatividade()
        {
            if (tabPassos.SelectedIndex == PASSO_EXPORTAR)
            {
                if (!_filtroMensagensAtivo)
                {
                    Application.AddMessageFilter(this);
                    _filtroMensagensAtivo = true;
                }

                _timerInatividade.Stop();
                _timerInatividade.Start();
            }
            else
            {
                _timerInatividade.Stop();

                if (_filtroMensagensAtivo)
                {
                    Application.RemoveMessageFilter(this);
                    _filtroMensagensAtivo = false;
                }
            }
        }

        // Deteta movimento/cliques do rato, teclado e toque no ecrã.
        // Ao existir atividade na página final, os 60 segundos recomeçam.
        public bool PreFilterMessage(ref Message m)
        {
            if (IsDisposed || !IsHandleCreated || !Visible ||
                tabPassos.SelectedIndex != PASSO_EXPORTAR)
            {
                return false;
            }

            int mensagem = m.Msg;
            bool atividade =
                mensagem == 0x0200 ||                         // WM_MOUSEMOVE
                (mensagem >= 0x0201 && mensagem <= 0x020E) || // WM_LBUTTONDOWN até WM_XBUTTONDBLCLK
                (mensagem >= 0x0100 && mensagem <= 0x0109) || // Mensagens de teclado
                mensagem == 0x0240 ||                         // WM_TOUCH
                (mensagem >= 0x0245 && mensagem <= 0x024F);   // Mensagens WM_POINTER

            if (atividade)
            {
                _timerInatividade.Stop();
                _timerInatividade.Start();
            }

            // Não bloqueia nem altera o processamento normal dos controlos.
            return false;
        }

        // Quando o tempo termina, fecha o assistente.
        // O Form1 volta a aparecer através do ShowDialog() já existente.
        private void TimerInatividade_Tick(object sender, EventArgs e)
        {
            _timerInatividade.Stop();
            this.Close();
        }

        // Liberta o temporizador e remove o filtro ao fechar o assistente.
        private void FormAssistente_FormClosed(object sender, FormClosedEventArgs e)
        {
            _timerInatividade.Stop();

            if (_filtroMensagensAtivo)
            {
                Application.RemoveMessageFilter(this);
                _filtroMensagensAtivo = false;
            }

            _timerInatividade.Dispose();
            if (_timerPulso != null) _timerPulso.Dispose();   // a onda do botão OK
        }

        // No último passo a seta direita some: exportar vai ter um botão próprio dentro da aba Exportar
        private void AtualizarBotoes()
        {
            bool ultimoPasso = tabPassos.SelectedIndex == tabPassos.TabCount - 1;
            // A seta direita só aparece se o passo atual já estiver feito
            btnSeguinte.Visible = !ultimoPasso && PassoConcluido(tabPassos.SelectedIndex);

            // Na Pré-visualização a seta vira o botão OK: maior e a pulsar
            PosicionarSetaDireita();
            if (tabPassos.SelectedIndex == PASSO_PREVISUALIZACAO) IniciarPulso();
            else PararPulso();
            btnSeguinte.Invalidate();
        }

        // Seta direita: tamanho normal, ou maior quando é o botão OK.
        // Fica sempre encostada à direita (sem tapar a borda) e a meio da altura.
        private void PosicionarSetaDireita()
        {
            const int margem = 24;
            bool modoOk = tabPassos.SelectedIndex == PASSO_PREVISUALIZACAO;
            int tam = modoOk ? TAM_OK : TAM_SETA;
            if (EmPe())
            {
                // Em baixo à direita, alinhada com a seta de voltar
                tam = modoOk ? TAM_OK_PE : TAM_SETA_PE;
                int meioY = ClientSize.Height - margem - TAM_SETA_PE / 2;
                int y = Math.Min(meioY - tam / 2, ClientSize.Height - 6 - tam);
                btnSeguinte.SetBounds(ClientSize.Width - margem - 20 - tam + (modoOk ? (tam - TAM_SETA_PE) / 2 : 0),
                                      y, tam, tam);
            }
            else
                btnSeguinte.SetBounds(ClientSize.Width - margem - tam, (ClientSize.Height - tam) / 2, tam, tam);
            btnSeguinte.BringToFront();   // por cima da aba (o botão OK é mais largo do que a margem)

            // Botão OK: recortado em CÍRCULO. Um botão é sempre um retângulo e ia tapar
            // o que está atrás (a linha da aba); com a "Region" só o círculo existe.
            Region antiga = btnSeguinte.Region;
            if (modoOk)
            {
                using (GraphicsPath circulo = new GraphicsPath())
                {
                    circulo.AddEllipse(0, 0, tam, tam);
                    btnSeguinte.Region = new Region(circulo);
                }
            }
            else
            {
                btnSeguinte.Region = null;   // seta normal: retângulo de sempre
            }
            if (antiga != null) antiga.Dispose();
        }

        // A onda: a cada 40 ms avança um bocadinho; ao chegar ao fim, recomeça
        private void IniciarPulso()
        {
            if (_timerPulso == null)
            {
                _timerPulso = new Timer();
                _timerPulso.Interval = 40;            // 25 imagens por segundo
                _timerPulso.Tick += (s, e) =>
                {
                    _fasePulso += 0.025f;             // 1 onda a cada ~1,6 s
                    if (_fasePulso >= 1f) _fasePulso = 0f;
                    btnSeguinte.Invalidate();
                };
            }
            _timerPulso.Start();
        }

        private void PararPulso()
        {
            if (_timerPulso != null) _timerPulso.Stop();
            _fasePulso = 0f;
        }

        private void btnSeguinte_Click(object sender, EventArgs e)
        {
            bool ultimoPasso = tabPassos.SelectedIndex == tabPassos.TabCount - 1;
            if (ultimoPasso) return;
            if (!PassoConcluido(tabPassos.SelectedIndex)) return;

            int seguinte = tabPassos.SelectedIndex + 1;
            if (seguinte == PASSO_EMAIL && !EmailNoPrograma()) seguinte++;   // email desligado: salta
            IrParaPasso(seguinte);
        }

        // O passo "Receba por email" aparece?
        //  - desligado no Centro de Configuração (EmailAtivo = false) -> não
        //  - sem conta de email configurada (ex.: projeto tirado do GitHub) -> não
        //  - no modo prints aparece sempre (para a apresentação)
        private bool EmailNoPrograma()
        {
            if (_modoPrints) return true;
            return Configuracao.EmailAtivo && EmailPostal.Configurado();
        }

        private void btnAnterior_Click(object sender, EventArgs e)
        {
            // No primeiro passo, a seta esquerda fecha o assistente e volta à tela inicial
            if (tabPassos.SelectedIndex == 0)
            {
                this.Close();
                return;
            }

            int anterior = tabPassos.SelectedIndex - 1;
            if (anterior == PASSO_EMAIL && !EmailNoPrograma()) anterior--;   // email desligado: salta
            IrParaPasso(anterior);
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