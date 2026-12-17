using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace LencoDosNamorados
{
    // ============================================================
    //  ECRÃ "CONHEÇA A EQUIPA" (pedido das clientes, slide 17)
    //  Abre no ecrã final, com o botão "Conheça a equipa".
    //
    //        Conheça a equipa               (título)
    //        Meet the team                  (azul)
    //   Conheça a equipa que fez esta aplicação acontecer...
    //        ┌~~~~~~~~~~~~~~~~~~~~~┐
    //        │   FOTO DA EQUIPA    │        (moldura de festões, como um lenço)
    //        └~~~~~~~~~~~~~~~~~~~~~┘
    //   Aplicação desenvolvida por estudantes da EPATV...
    //   Este projeto mostra o valor da colaboração...
    //        [logo Crishome] [logo EPATV]   (só se os ficheiros existirem)
    //              [ Voltar ]
    //
    //  A foto e os logótipos estão na pasta "Equipa" (ver Equipa\LEIA-ME.txt).
    //  Enquanto o ecrã está aberto, a contagem do ecrã final pára;
    //  se ninguém mexer durante 45 s, o programa volta sozinho ao início.
    // ============================================================
    public partial class FormAssistente
    {
        private Panel _painelEquipa;
        private Label _lblEquipaTitulo, _lblEquipaLead, _lblEquipaLeadEn;
        private Label _lblEquipaTexto1, _lblEquipaTexto1En, _lblEquipaTexto2, _lblEquipaTexto2En;
        private Label _lblEquipaNomes;

        // Os nomes da equipa (por ordem alfabética). Nomes não se traduzem: ficam iguais em todas as línguas.
        private const string NOMES_EQUIPA =
            "Bonifácio Silva  ·  Ivan Oliveira  ·  Jasmin Guimarães  ·  Kevin Ferreira  ·  Lara Fernandes";
        private FotoEquipa _fotoEquipa;
        private PictureBox _logoCrishome, _logoEpatv;
        private Button _btnEquipa, _btnEquipaVoltar;
        private const int SEGUNDOS_EQUIPA = 45;

        private static string PastaEquipa
        {
            get { return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Equipa"); }
        }

        // Chamado uma vez, no fim do CriarEcraFim
        private void CriarEcraEquipa()
        {
            // Botão no ecrã final (branco: o principal continua a ser o "Começar de novo")
            _btnEquipa = CriarBotaoGrande();
            MarcarBotao(_btnEquipa, false);
            _btnEquipa.Click += (s, e) => MostrarEquipa();
            _painelFim.Controls.Add(_btnEquipa);

            _painelEquipa = new Panel();
            _painelEquipa.Dock = DockStyle.Fill;
            _painelEquipa.BackColor = Estilo.Linho;
            _painelEquipa.Visible = false;
            _painelEquipa.Paint += (s, e) =>
            {
                Estilo.DesenharBorda(e.Graphics, _painelEquipa.ClientRectangle);
                Rectangle dentro = Rectangle.Inflate(_painelEquipa.ClientRectangle, -40, -40);
                FigurasFundo.Desenhar(e.Graphics, dentro, true);
            };
            FigurasFundo.Ligar(_painelEquipa);

            _lblEquipaTitulo = new Label();
            _lblEquipaTitulo.AutoSize = false;
            _lblEquipaTitulo.TextAlign = ContentAlignment.MiddleCenter;
            _lblEquipaTitulo.Font = Estilo.FonteTitulo(54F);
            _lblEquipaTitulo.ForeColor = Estilo.Vermelho;
            _lblEquipaTitulo.BackColor = Color.Transparent;
            _painelEquipa.Controls.Add(_lblEquipaTitulo);

            // cada texto em PT (escuro) + EN (azul, itálico) por baixo
            _lblEquipaLead = TextoEquipa(FontStyle.Bold, Estilo.Vermelho);
            _lblEquipaLeadEn = TextoEquipa(FontStyle.Italic, Estilo.AzulTexto);
            _lblEquipaTexto1 = TextoEquipa(FontStyle.Regular, Estilo.Vermelho);
            _lblEquipaTexto1En = TextoEquipa(FontStyle.Italic, Estilo.AzulTexto);
            _lblEquipaTexto2 = TextoEquipa(FontStyle.Regular, Color.FromArgb(110, 70, 70));
            _lblEquipaTexto2En = TextoEquipa(FontStyle.Italic, Estilo.AzulTexto);

            _lblEquipaNomes = TextoEquipa(FontStyle.Bold, Estilo.Vermelho);
            _lblEquipaNomes.Text = NOMES_EQUIPA;

            _fotoEquipa = new FotoEquipa();
            _fotoEquipa.Foto = CarregarImagem("equipa.jpg");
            _painelEquipa.Controls.Add(_fotoEquipa);

            _logoCrishome = LogoEquipa("logo_crishome.png");
            _logoEpatv = LogoEquipa("logo_epatv.png");

            _btnEquipaVoltar = CriarBotaoGrande();
            MarcarBotao(_btnEquipaVoltar, true);
            _btnEquipaVoltar.Click += (s, e) => FecharEquipa();
            _painelEquipa.Controls.Add(_btnEquipaVoltar);

            this.Controls.Add(_painelEquipa);
            _painelEquipa.Resize += (s, e) => PosicionarEcraEquipa();
        }

        private Label TextoEquipa(FontStyle estilo, Color cor)
        {
            Label l = new Label();
            l.AutoSize = false;
            l.TextAlign = ContentAlignment.TopCenter;
            l.Font = new Font("Segoe UI", 16F, estilo);
            l.ForeColor = cor;
            l.BackColor = Color.Transparent;
            _painelEquipa.Controls.Add(l);
            return l;
        }

        // Imagem da pasta Equipa (ou null se não existir)
        private static Image CarregarImagem(string nome)
        {
            string caminho = Path.Combine(PastaEquipa, nome);
            if (!File.Exists(caminho)) return null;
            try
            {
                // lê para a memória: assim o ficheiro não fica "preso" (pode ser trocado)
                using (var copia = new Bitmap(caminho)) return new Bitmap(copia);
            }
            catch (Exception) { return null; }
        }

        private PictureBox LogoEquipa(string nome)
        {
            Image img = CarregarImagem(nome);
            if (img == null) return null;   // sem ficheiro, sem logótipo (não fica um buraco)
            PictureBox p = new PictureBox();
            p.Image = img;
            p.SizeMode = PictureBoxSizeMode.Zoom;
            p.BackColor = Color.Transparent;
            _painelEquipa.Controls.Add(p);
            return p;
        }

        // ------------------------------------------------------------
        //  ARRUMAR (em pé e deitado), de cima para baixo e centrado
        // ------------------------------------------------------------
        private void PosicionarEcraEquipa()
        {
            if (_painelEquipa == null || !_painelEquipa.Visible) return;

            Rectangle r = _painelEquipa.ClientRectangle;
            bool emPe = EmPe();
            int largura = Math.Min(r.Width - (emPe ? 140 : 260), 1200);
            int x = r.X + (r.Width - largura) / 2;
            const int espaco = 14;

            // em pé há muito espaço: letra maior (lê-se de pé, a um metro)
            TrocarLetraSegoe(_lblEquipaLead, emPe ? 22F : 15F, FontStyle.Bold);
            TrocarLetraSegoe(_lblEquipaLeadEn, emPe ? 21F : 14F, FontStyle.Italic);   // inglês quase do tamanho do PT
            TrocarLetraSegoe(_lblEquipaTexto1, emPe ? 20F : 13F, FontStyle.Regular);
            TrocarLetraSegoe(_lblEquipaTexto1En, emPe ? 19F : 13F, FontStyle.Italic);
            TrocarLetraSegoe(_lblEquipaTexto2, emPe ? 18F : 12F, FontStyle.Regular);
            TrocarLetraSegoe(_lblEquipaTexto2En, emPe ? 18F : 12F, FontStyle.Italic);
            TrocarLetraSegoe(_lblEquipaNomes, emPe ? 19F : 14F, FontStyle.Bold);

            bool comIngles = Idioma.MostrarIngles("equipa_lead");
            foreach (Label en in new[] { _lblEquipaLeadEn, _lblEquipaTexto1En, _lblEquipaTexto2En })
                en.Visible = comIngles;

            int altSub = Idioma.MostrarIngles("equipa_titulo") ? (emPe ? ALT_SUB_PE : 44) : 0;
            int altTitulo = (emPe ? 150 : 90) + altSub;
            int hLead = AlturaTexto(_lblEquipaLead, largura) + (comIngles ? AlturaTexto(_lblEquipaLeadEn, largura) : 0);
            int hT1 = AlturaTexto(_lblEquipaTexto1, largura) + (comIngles ? AlturaTexto(_lblEquipaTexto1En, largura) : 0);
            int hNomes = AlturaTexto(_lblEquipaNomes, largura);
            int hT2 = AlturaTexto(_lblEquipaTexto2, largura) + (comIngles ? AlturaTexto(_lblEquipaTexto2En, largura) : 0);
            bool temLogos = _logoCrishome != null || _logoEpatv != null;
            int altLogos = temLogos ? (emPe ? 110 : 70) : 0;
            int altBotao = emPe ? 90 : 64;
            int figuras = FigurasFundo.Tamanho(r.Size);

            // A foto fica com o espaço que sobra (proporção da foto, no máximo a largura toda)
            int fixo = altTitulo + hLead + hNomes + hT1 + hT2 + altLogos + altBotao + 8 * espaco;
            int dispo = r.Height - 80 - figuras / 2 - fixo;
            double proporcao = _fotoEquipa.Foto != null ? (double)_fotoEquipa.Foto.Height / _fotoEquipa.Foto.Width : 0.75;
            int largFoto = Math.Min(largura, (int)(dispo / proporcao));
            largFoto = Math.Max(200, largFoto);
            int altFoto = (int)(largFoto * proporcao) + 2 * FotoEquipa.MOLDURA;
            largFoto += 2 * FotoEquipa.MOLDURA;

            int total = fixo + altFoto;
            int y = r.Y + Math.Max(40, (r.Height - figuras / 2 - total) / 2);

            PosicionarTituloComSubtitulo(_lblEquipaTitulo, new Rectangle(x, y, largura, altTitulo), altSub);
            AjustarLetraTitulo(_lblEquipaTitulo, 54F);
            y += altTitulo + espaco;

            y = PorTexto(_lblEquipaLead, _lblEquipaLeadEn, comIngles, x, y, largura) + espaco;

            _fotoEquipa.SetBounds(r.X + (r.Width - largFoto) / 2, y, largFoto, altFoto);
            y += altFoto + espaco;

            // os nomes logo por baixo da foto (como a legenda de uma fotografia)
            _lblEquipaNomes.SetBounds(x, y, largura, hNomes);
            y += hNomes + espaco;

            y = PorTexto(_lblEquipaTexto1, _lblEquipaTexto1En, comIngles, x, y, largura) + espaco;
            y = PorTexto(_lblEquipaTexto2, _lblEquipaTexto2En, comIngles, x, y, largura) + espaco;

            if (temLogos)
            {
                int n = (_logoCrishome != null ? 1 : 0) + (_logoEpatv != null ? 1 : 0);
                int largLogo = altLogos * 2;
                int xl = r.X + (r.Width - (n * largLogo + (n - 1) * 40)) / 2;
                foreach (PictureBox p in new[] { _logoCrishome, _logoEpatv })
                {
                    if (p == null) continue;
                    p.SetBounds(xl, y, largLogo, altLogos);
                    xl += largLogo + 40;
                }
                y += altLogos + espaco;
            }

            int largBotao = emPe ? 360 : 300;
            LetraBotoes(emPe ? 20F : LETRA_BOTAO, _btnEquipaVoltar);
            _btnEquipaVoltar.SetBounds(r.X + (r.Width - largBotao) / 2, y, largBotao, altBotao);
        }

        private int PorTexto(Label pt, Label en, bool comIngles, int x, int y, int largura)
        {
            int h = AlturaTexto(pt, largura);
            pt.SetBounds(x, y, largura, h);
            y += h;
            if (comIngles)
            {
                int he = AlturaTexto(en, largura);
                en.SetBounds(x, y, largura, he);
                y += he;
            }
            return y;
        }

        // ------------------------------------------------------------
        //  MOSTRAR / FECHAR
        // ------------------------------------------------------------
        private void MostrarEquipa()
        {
            _segundosRestantes = SEGUNDOS_EQUIPA;   // a contagem do fim espera (sem ninguém: volta ao início)
            _painelEquipa.Visible = true;
            _painelEquipa.BringToFront();
            PosicionarEcraEquipa();
        }

        private void FecharEquipa()
        {
            _painelEquipa.Visible = false;
            _segundosRestantes = SEGUNDOS_FIM;      // de volta ao ecrã final: a contagem recomeça
            AtualizarContagemFim();
        }

        private void AplicarIdiomaEquipa()
        {
            if (_painelEquipa == null) return;
            _btnEquipa.Text = Idioma.Comando("btn_equipa", true);
            _btnEquipaVoltar.Text = Idioma.Comando("equipa_voltar");
            _lblEquipaTitulo.Text = Idioma.T("equipa_titulo");
            _lblEquipaLead.Text = Idioma.T("equipa_lead");
            _lblEquipaLeadEn.Text = Idioma.TIngles("equipa_lead");
            _lblEquipaTexto1.Text = Idioma.T("equipa_texto1");
            _lblEquipaTexto1En.Text = Idioma.TIngles("equipa_texto1");
            _lblEquipaTexto2.Text = Idioma.T("equipa_texto2");
            _lblEquipaTexto2En.Text = Idioma.TIngles("equipa_texto2");
            PosicionarEcraEquipa();
        }
    }

    // ============================================================
    //  A foto da equipa dentro de uma moldura de festões (como o rebordo de um lenço)
    // ============================================================
    public class FotoEquipa : Control
    {
        public const int MOLDURA = 34;   // espaço da moldura à volta da foto
        public Image Foto { get; set; }

        public FotoEquipa()
        {
            DoubleBuffered = true;
            // primeiro dizer que aceita fundo transparente, SÓ DEPOIS pôr o fundo transparente
            // (ao contrário, o Windows rebenta: "Transparent background colors are not supported")
            SetStyle(ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;

            Rectangle r = new Rectangle(0, 0, Width - 1, Height - 1);
            // sombra leve + cartão branco + festões vermelhos (a mesma borda do programa)
            using (var sombra = new SolidBrush(Color.FromArgb(40, 0, 0, 0)))
                g.FillRectangle(sombra, new Rectangle(r.X + 6, r.Y + 6, r.Width - 6, r.Height - 6));
            using (var branco = new SolidBrush(Color.White))
                g.FillRectangle(branco, new Rectangle(r.X, r.Y, r.Width - 6, r.Height - 6));
            Estilo.DesenharBorda(g, new Rectangle(r.X, r.Y, r.Width - 6, r.Height - 6));

            Rectangle foto = new Rectangle(MOLDURA, MOLDURA, Width - 2 * MOLDURA - 6, Height - 2 * MOLDURA - 6);
            if (Foto != null)
                g.DrawImage(Foto, foto);
            else
                TextRenderer.DrawText(g, "Equipa\\equipa.jpg", Font, foto, Estilo.Vermelho,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);

            // pesponto laranja à volta da foto
            using (var p = new Pen(Estilo.Laranja, 2.5f))
            {
                p.DashPattern = new float[] { 5f, 3f };
                g.DrawRectangle(p, Rectangle.Inflate(foto, 10, 10));
            }
        }
    }
}
