using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace LencoDosNamorados
{
    // Controlos pensados para o ECRÃ TÁTIL da feira:
    // grandes, fáceis de tocar com o dedo, sem precisar de rato nem teclado.

    // ================================================================
    //  Ajudas de desenho usadas por vários controlos
    // ================================================================
    internal static class Formas
    {
        // Retângulo com cantos arredondados
        public static GraphicsPath Arredondado(RectangleF r, float raio)
        {
            float d = raio * 2;
            GraphicsPath caminho = new GraphicsPath();
            caminho.AddArc(r.X, r.Y, d, d, 180, 90);
            caminho.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            caminho.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            caminho.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            caminho.CloseFigure();
            return caminho;
        }
    }

    // ================================================================
    //  CARTÃO DE TOQUE: um "botão" grande com um desenho e uma legenda.
    //  Usado para os 4 modelos do lenço.
    // ================================================================
    public class CartaoToque : Control
    {
        // O que se desenha no cartão (quem cria o cartão decide)
        public Action<Graphics, RectangleF> Desenho { get; set; }

        // Texto por baixo do desenho
        private string _legenda = "";
        public string Legenda
        {
            get { return _legenda; }
            set { _legenda = value ?? ""; Invalidate(); }
        }

        // Fica destacado quando é o escolhido
        private bool _selecionado;
        public bool Selecionado
        {
            get { return _selecionado; }
            set { _selecionado = value; Invalidate(); }
        }

        private bool _pressionado = false;

        public CartaoToque()
        {
            // Desenhado por nós e sem piscar
            SetStyle(ControlStyles.AllPaintingInWmPaint
                   | ControlStyles.UserPaint
                   | ControlStyles.OptimizedDoubleBuffer
                   | ControlStyles.ResizeRedraw
                   | ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
            Cursor = Cursors.Hand;

            // Efeito de "afundar" enquanto o dedo está em cima
            MouseDown += (s, e) => { _pressionado = true; Invalidate(); };
            MouseUp += (s, e) => { _pressionado = false; Invalidate(); };
            MouseLeave += (s, e) => { _pressionado = false; Invalidate(); };
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            // Quando está pressionado fica um pouco mais pequeno
            float encolher = _pressionado ? 6f : 2f;
            RectangleF caixa = new RectangleF(encolher, encolher,
                                              Width - 2 * encolher - 1, Height - 2 * encolher - 1);
            if (caixa.Width < 10 || caixa.Height < 10) return;

            using (GraphicsPath fundo = Formas.Arredondado(caixa, 16))
            {
                Color corFundo = _selecionado ? Color.FromArgb(250, 232, 235) : Color.White;
                using (SolidBrush pincel = new SolidBrush(corFundo))
                    g.FillPath(pincel, fundo);

                using (Pen borda = new Pen(Estilo.Vermelho, _selecionado ? 5f : 2f))
                    g.DrawPath(borda, fundo);
            }

            // Parte de baixo = legenda; o resto = desenho
            float altLegenda = Math.Max(44f, caixa.Height * 0.2f);   // espaço para 2 linhas
            RectangleF areaDesenho = new RectangleF(caixa.X + 10, caixa.Y + 10,
                                                    caixa.Width - 20, caixa.Height - altLegenda - 14);
            RectangleF areaLegenda = new RectangleF(caixa.X + 6, caixa.Bottom - altLegenda - 4,
                                                    caixa.Width - 12, altLegenda);

            if (Desenho != null && areaDesenho.Width > 10 && areaDesenho.Height > 10)
                Desenho(g, areaDesenho);

            using (Font letra = new Font("Segoe UI", Math.Max(11f, altLegenda * 0.3f), FontStyle.Bold, GraphicsUnit.Pixel))
            {
                TextRenderer.DrawText(g, _legenda, letra, Rectangle.Round(areaLegenda), Estilo.Vermelho,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter |
                    TextFormatFlags.WordBreak | TextFormatFlags.EndEllipsis);
            }
        }
    }

    // ================================================================
    //  MINIATURA DO LENÇO: fica fixa no canto superior direito
    //  e mostra o lenço com as escolhas feitas até agora.
    // ================================================================
    public class MiniaturaLenco : Control
    {
        public Postal Postal { get; set; }

        public MiniaturaLenco()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint
                   | ControlStyles.UserPaint
                   | ControlStyles.OptimizedDoubleBuffer
                   | ControlStyles.ResizeRedraw
                   | ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Estilo.Linho;   // pode ser Color.Transparent nas versões grandes
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            // (o fundo já foi pintado pelo Windows com a BackColor)
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            if (Postal == null) return;
            DesenhoLenco.Desenhar(g, new RectangleF(4, 4, Width - 8, Height - 8), Postal);
        }
    }

    // ================================================================
    //  ÁREA DE DESENHO: o visitante escreve o nome com o dedo.
    //  (No Windows, o toque no ecrã chega ao programa como se fosse o rato.)
    // ================================================================
    public class AreaDesenho : Control
    {
        // Cada traço = do momento em que o dedo toca até sair do ecrã
        private readonly List<List<Point>> _tracos = new List<List<Point>>();
        private List<Point> _tracoAtual = null;

        // Texto de ajuda que aparece enquanto está vazia
        private string _dica = "";
        public string Dica
        {
            get { return _dica; }
            set { _dica = value ?? ""; Invalidate(); }
        }

        // Avisa quem estiver interessado que o desenho mudou
        public event EventHandler Alterado;

        public bool Vazia
        {
            get { return _tracos.Count == 0; }
        }

        public AreaDesenho()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint
                   | ControlStyles.UserPaint
                   | ControlStyles.OptimizedDoubleBuffer
                   | ControlStyles.ResizeRedraw, true);
            BackColor = Color.White;
            Cursor = Cursors.Cross;
        }

        // Apaga tudo
        public void Limpar()
        {
            _tracos.Clear();
            _tracoAtual = null;
            Invalidate();
            Alterado?.Invoke(this, EventArgs.Empty);
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (e.Button != MouseButtons.Left) return;

            _tracoAtual = new List<Point>();
            _tracoAtual.Add(e.Location);
            _tracos.Add(_tracoAtual);
            Invalidate();
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            if (_tracoAtual == null) return;

            // Só guarda o ponto se o dedo andou pelo menos 2 píxeis (poupa memória)
            Point ultimo = _tracoAtual[_tracoAtual.Count - 1];
            int dx = e.X - ultimo.X, dy = e.Y - ultimo.Y;
            if (dx * dx + dy * dy < 4) return;

            _tracoAtual.Add(e.Location);
            Invalidate();
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            if (_tracoAtual == null) return;

            _tracoAtual = null;
            Alterado?.Invoke(this, EventArgs.Empty);
        }

        // Devolve os traços com X e Y entre 0 e 1 (mantendo a proporção),
        // para o lenço poder desenhá-los em qualquer tamanho.
        public List<List<PointF>> TracosNormalizados()
        {
            List<List<PointF>> resultado = new List<List<PointF>>();
            if (_tracos.Count == 0) return resultado;

            // 1) Caixa à volta de todos os pontos
            int minX = int.MaxValue, minY = int.MaxValue, maxX = int.MinValue, maxY = int.MinValue;
            foreach (List<Point> traco in _tracos)
                foreach (Point p in traco)
                {
                    minX = Math.Min(minX, p.X); minY = Math.Min(minY, p.Y);
                    maxX = Math.Max(maxX, p.X); maxY = Math.Max(maxY, p.Y);
                }

            // 2) Divide tudo pelo lado maior (assim não estica o desenho)
            float maior = Math.Max(1, Math.Max(maxX - minX, maxY - minY));

            foreach (List<Point> traco in _tracos)
            {
                List<PointF> novo = new List<PointF>();
                foreach (Point p in traco)
                    novo.Add(new PointF((p.X - minX) / maior, (p.Y - minY) / maior));
                resultado.Add(novo);
            }
            return resultado;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(BackColor);

            // Moldura vermelha
            using (Pen borda = new Pen(Estilo.Vermelho, 3f))
                g.DrawRectangle(borda, 1, 1, Width - 3, Height - 3);

            // Linha de apoio (como num papel), a 70% da altura
            int yLinha = (int)(Height * 0.7f);
            using (Pen apoio = new Pen(Color.FromArgb(220, 200, 190), 2f))
            {
                apoio.DashStyle = DashStyle.Dash;
                g.DrawLine(apoio, 30, yLinha, Width - 30, yLinha);
            }

            // Dica enquanto ainda não há nada desenhado
            if (_tracos.Count == 0 && _dica.Length > 0)
            {
                using (Font letra = new Font("Segoe UI", Math.Max(12f, Height * 0.08f), FontStyle.Italic, GraphicsUnit.Pixel))
                {
                    TextRenderer.DrawText(g, _dica, letra, new Rectangle(0, 0, Width, yLinha),
                        Color.FromArgb(150, 130, 125),
                        TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.WordBreak);
                }
            }

            // Os traços, em vermelho (cor do bordado)
            float grossura = Math.Max(4f, Height * 0.025f);
            using (Pen caneta = new Pen(Estilo.Vermelho, grossura))
            using (SolidBrush ponto = new SolidBrush(Estilo.Vermelho))
            {
                caneta.StartCap = LineCap.Round;
                caneta.EndCap = LineCap.Round;
                caneta.LineJoin = LineJoin.Round;

                foreach (List<Point> traco in _tracos)
                {
                    if (traco.Count == 1)
                        g.FillEllipse(ponto, traco[0].X - grossura / 2, traco[0].Y - grossura / 2, grossura, grossura);
                    else if (traco.Count > 1)
                        g.DrawLines(caneta, traco.ToArray());
                }
            }
        }
    }

    // ================================================================
    //  TECLADO VIRTUAL no ecrã, com acentos.
    //  Duas "páginas": letras normais e letras acentuadas.
    // ================================================================
    public class TecladoVirtual : Control
    {
        // Teclas especiais (não escrevem uma letra)
        private const string MAIUSC = "{MAIUSC}";
        private const string APAGAR = "{APAGAR}";
        private const string PAGINA = "{PAGINA}";
        private const string ESPACO = "{ESPACO}";

        // Página 1: letras
        private static readonly string[][] _letras =
        {
            new[] { "Q", "W", "E", "R", "T", "Y", "U", "I", "O", "P" },
            new[] { "A", "S", "D", "F", "G", "H", "J", "K", "L", "Ç" },
            new[] { MAIUSC, "Z", "X", "C", "V", "B", "N", "M", APAGAR },
            new[] { PAGINA, "-", ESPACO, "'", "." }
        };

        // Página 2: acentos (português, francês, alemão, espanhol, italiano, estónio, ...)
        private static readonly string[][] _acentos =
        {
            new[] { "Á", "À", "Â", "Ã", "Ä", "Å", "É", "È", "Ê", "Ë" },
            new[] { "Í", "Ì", "Î", "Ï", "Ó", "Ò", "Ô", "Õ", "Ö", "Ø" },
            new[] { MAIUSC, "Ú", "Ù", "Û", "Ü", "Ñ", "Š", "Ž", APAGAR },
            new[] { PAGINA, "-", ESPACO, "'", "ß" }
        };

        public int MaxCaracteres { get; set; } = 30;

        private string _texto = "";
        public string Texto
        {
            get { return _texto; }
        }

        // Avisa sempre que o texto muda
        public event EventHandler TextoAlterado;

        private bool _paginaAcentos = false;
        private bool _maiusculas = true;   // o nome começa com letra grande

        // Textos traduzidos das teclas especiais
        private string _textoEspaco = "Espaço";
        private string _textoApagar = "Apagar";

        private readonly List<Button> _teclas = new List<Button>();
        private Font _fonte;

        public TecladoVirtual()
        {
            SetStyle(ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
            CriarTeclas();
        }

        // Muda os textos das teclas especiais (chamado quando muda o idioma)
        public void AtualizarTextos(string espaco, string apagar)
        {
            _textoEspaco = espaco;
            _textoApagar = apagar;
            AtualizarLegendas();
        }

        public void Limpar()
        {
            _texto = "";
            _maiusculas = true;
            AtualizarLegendas();
            TextoAlterado?.Invoke(this, EventArgs.Empty);
        }

        // Cria os botões da página atual
        private void CriarTeclas()
        {
            SuspendLayout();
            foreach (Button b in _teclas)
            {
                Controls.Remove(b);
                b.Dispose();
            }
            _teclas.Clear();

            string[][] pagina = _paginaAcentos ? _acentos : _letras;
            foreach (string[] fila in pagina)
            {
                foreach (string tecla in fila)
                {
                    Button botao = new Button();
                    botao.Tag = tecla;
                    botao.TabStop = false;               // não rouba o foco
                    botao.FlatStyle = FlatStyle.Flat;
                    botao.FlatAppearance.BorderColor = Estilo.Vermelho;
                    botao.FlatAppearance.BorderSize = 1;
                    botao.Cursor = Cursors.Hand;
                    botao.Click += Tecla_Click;
                    Controls.Add(botao);
                    _teclas.Add(botao);
                }
            }

            AtualizarLegendas();
            ResumeLayout();
            PosicionarTeclas();
        }

        // Escreve o texto de cada tecla (maiúsculas/minúsculas, traduções) e as cores
        private void AtualizarLegendas()
        {
            Color corEspecial = Color.FromArgb(250, 232, 235);

            foreach (Button botao in _teclas)
            {
                string tecla = (string)botao.Tag;
                bool especial = tecla.StartsWith("{");

                if (tecla == MAIUSC) botao.Text = _maiusculas ? "AA" : "aa";
                else if (tecla == APAGAR) botao.Text = _textoApagar;
                else if (tecla == PAGINA) botao.Text = _paginaAcentos ? "ABC" : "ÁÉÍ";
                else if (tecla == ESPACO) botao.Text = _textoEspaco;
                else botao.Text = _maiusculas ? tecla : tecla.ToLowerInvariant();

                // A tecla das maiúsculas fica vermelha quando está ligada
                bool ligada = tecla == MAIUSC && _maiusculas;
                botao.BackColor = ligada ? Estilo.Vermelho : (especial ? corEspecial : Color.White);
                botao.ForeColor = ligada ? Color.White : Color.FromArgb(70, 25, 25);
                botao.FlatAppearance.MouseOverBackColor = botao.BackColor;
                botao.FlatAppearance.MouseDownBackColor = Color.FromArgb(240, 190, 195);
            }
        }

        // Largura de cada tecla em "unidades" (uma letra = 1 unidade; cada fila soma 10)
        private static float Unidades(string tecla)
        {
            if (tecla == MAIUSC || tecla == APAGAR) return 1.5f;
            if (tecla == PAGINA) return 2f;
            if (tecla == ESPACO) return 5f;
            return 1f;
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            PosicionarTeclas();
        }

        // Coloca as teclas em 4 filas que ocupam o controlo todo
        private void PosicionarTeclas()
        {
            if (_teclas.Count == 0 || Width < 50 || Height < 50) return;

            const int espaco = 6;   // espaço entre teclas
            float unidade = Width / 10f;
            float altTecla = Height / 4f;

            // Letra proporcional ao tamanho das teclas
            Font antiga = _fonte;
            _fonte = new Font("Segoe UI", Math.Max(10f, Math.Min(altTecla, unidade) * 0.36f), FontStyle.Bold, GraphicsUnit.Pixel);

            string[][] pagina = _paginaAcentos ? _acentos : _letras;
            int indice = 0;
            for (int fila = 0; fila < pagina.Length; fila++)
            {
                float x = 0;
                foreach (string tecla in pagina[fila])
                {
                    float largura = Unidades(tecla) * unidade;
                    Button botao = _teclas[indice++];
                    botao.Font = _fonte;
                    botao.SetBounds((int)x + espaco / 2, (int)(fila * altTecla) + espaco / 2,
                                    (int)largura - espaco, (int)altTecla - espaco);
                    x += largura;
                }
            }

            if (antiga != null) antiga.Dispose();
        }

        // Corre quando se toca em QUALQUER tecla
        private void Tecla_Click(object sender, EventArgs e)
        {
            string tecla = (string)((Button)sender).Tag;

            if (tecla == MAIUSC)
            {
                _maiusculas = !_maiusculas;
                AtualizarLegendas();
                return;
            }

            if (tecla == PAGINA)
            {
                _paginaAcentos = !_paginaAcentos;
                CriarTeclas();
                return;
            }

            if (tecla == APAGAR)
            {
                if (_texto.Length > 0) _texto = _texto.Substring(0, _texto.Length - 1);
                // Se ficou vazio, a próxima letra volta a ser maiúscula
                if (_texto.Length == 0) _maiusculas = true;
            }
            else if (_texto.Length < MaxCaracteres)
            {
                if (tecla == ESPACO)
                {
                    // Não deixa começar com espaço nem pôr dois seguidos
                    if (_texto.Length > 0 && !_texto.EndsWith(" ")) _texto += " ";
                    _maiusculas = true;   // novo nome começa com maiúscula
                }
                else
                {
                    _texto += _maiusculas ? tecla : tecla.ToLowerInvariant();
                    // Depois da primeira letra passa para minúsculas
                    // (exceto depois de hífen: "Jean-Pierre")
                    _maiusculas = tecla == "-";
                }
            }

            AtualizarLegendas();
            TextoAlterado?.Invoke(this, EventArgs.Empty);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing && _fonte != null) _fonte.Dispose();
            base.Dispose(disposing);
        }
    }
}
