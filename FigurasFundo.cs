using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Reflection;
using System.Windows.Forms;

namespace LencoDosNamorados
{
    // Figuras bordadas do lenço (pássaros, coração, flores) nos CANTOS de cada aba,
    // para as páginas não ficarem tão "vazias".
    //
    // As imagens estão na pasta "Figuras" (PNG com fundo transparente).
    // Foram DESENHADAS por nós (originais), ao estilo dos bordados do Minho,
    // por isso não há problemas de direitos de autor.
    // Se a pasta não existir, a aplicação continua a funcionar: só não aparecem figuras.
    //
    // Cantos:   [ pássaro ]                    [ flores* ]
    //
    //           [ coração ]                    [ pássaro ]
    //   * só nas abas sem miniatura do lenço (Idioma e Modelo)
    public static class FigurasFundo
    {
        // Carregadas uma vez só (ler ficheiros a cada desenho seria lento)
        private static Image _passaroCima, _passaroBaixo, _coracao, _flores;
        private static bool _carregadas = false;

        // Transparência das figuras: 1 = cor total, 0 = invisível.
        // Um pouco suave para não "competirem" com os botões.
        private const float OPACIDADE = 0.85f;

        // ------------------------------------------------------------
        //  Liga as figuras a uma aba: a aba passa a desenhá-las no fundo.
        //  cantoDireito: diz se a aba leva figura no canto superior direito.
        // ------------------------------------------------------------
        public static void Ligar(TabPage aba, Func<TabPage, bool> cantoDireito)
        {
            Ligar(aba);
            aba.Paint += (s, e) => Desenhar(e.Graphics, aba.ClientRectangle, cantoDireito(aba));
        }

        // Prepara qualquer controlo (ex.: o painel do ecrã final) para desenhar figuras:
        // carrega as imagens, evita que pisque e redesenha quando muda de tamanho.
        // (O desenho em si é feito no evento Paint desse controlo.)
        public static void Ligar(Control controlo)
        {
            CarregarImagens();

            // "DoubleBuffered" evita que o controlo pisque ao redesenhar.
            // Esta propriedade é "protected", por isso é ligada assim (reflexão).
            PropertyInfo duploBuffer = typeof(Control).GetProperty("DoubleBuffered",
                BindingFlags.NonPublic | BindingFlags.Instance);
            duploBuffer.SetValue(controlo, true, null);

            controlo.Resize += (s, e) => controlo.Invalidate();   // o tamanho das figuras acompanha o ecrã
        }

        // Tamanho das figuras: 22% do lado mais pequeno da aba (entre 90 e 260 píxeis).
        // Em pé (aba mais alta do que larga) ficam com 17%, para sobrar espaço
        // para o título numa linha só, entre as figuras.
        // Público: o assistente usa-o para NÃO pôr títulos nem botões por cima das figuras.
        public const int MARGEM = 8;
        public static int Tamanho(Size area)
        {
            int percentagem = area.Height > area.Width ? 17 : 22;
            return Math.Max(90, Math.Min(260, Math.Min(area.Width, area.Height) * percentagem / 100));
        }

        // ------------------------------------------------------------
        //  Desenha as figuras nos cantos da área indicada
        // ------------------------------------------------------------
        public static void Desenhar(Graphics g, Rectangle area, bool cantoSuperiorDireito)
        {
            if (area.Width < 200 || area.Height < 200) return;

            int tam = Tamanho(area.Size);
            const int margem = MARGEM;

            g.InterpolationMode = InterpolationMode.HighQualityBicubic;

            // Cima, à esquerda: pássaro a voar para o canto (virado para a esquerda)
            DesenharFigura(g, _passaroCima, area.Left + margem, area.Top + margem, tam, true);

            // Baixo, à esquerda: coração com o ramo (o coração aponta para o canto)
            DesenharFigura(g, _coracao, area.Left + margem, area.Bottom - margem - tam, tam, false);

            // Baixo, à direita: o outro pássaro, virado para a direita
            DesenharFigura(g, _passaroBaixo, area.Right - margem - tam, area.Bottom - margem - tam, tam, true);

            // Cima, à direita: ramo de flores (só se esse canto estiver livre)
            if (cantoSuperiorDireito)
                DesenharFigura(g, _flores, area.Right - margem - tam, area.Top + margem, tam, true);
        }

        // Desenha uma imagem dentro de um quadrado de lado "tam", sem a deformar.
        // espelhar = true vira a imagem como num espelho (esquerda <-> direita).
        private static void DesenharFigura(Graphics g, Image imagem, int x, int y, int tam, bool espelhar)
        {
            if (imagem == null) return;

            float escala = Math.Min((float)tam / imagem.Width, (float)tam / imagem.Height);
            int w = (int)(imagem.Width * escala);
            int h = (int)(imagem.Height * escala);
            int px = x + (tam - w) / 2;
            int py = y + (tam - h) / 2;

            // Pontos do canto superior esquerdo, superior direito e inferior esquerdo.
            // Trocar a esquerda com a direita faz o "espelho".
            Point[] destino = espelhar
                ? new[] { new Point(px + w, py), new Point(px, py), new Point(px + w, py + h) }
                : new[] { new Point(px, py), new Point(px + w, py), new Point(px, py + h) };

            using (ImageAttributes atributos = new ImageAttributes())
            {
                ColorMatrix matriz = new ColorMatrix();
                matriz.Matrix33 = OPACIDADE;   // canal da transparência
                atributos.SetColorMatrix(matriz);

                g.DrawImage(imagem, destino, new Rectangle(0, 0, imagem.Width, imagem.Height),
                            GraphicsUnit.Pixel, atributos);
            }
        }

        // ------------------------------------------------------------
        //  Carregar as imagens da pasta "Figuras"
        // ------------------------------------------------------------
        private static void CarregarImagens()
        {
            if (_carregadas) return;
            _carregadas = true;

            _passaroCima = Carregar("passaro_cima.png");
            _passaroBaixo = Carregar("passaro_baixo.png");
            _coracao = Carregar("coracao_ramo.png");
            _flores = Carregar("ramo_flores.png");
        }

        // Procura a imagem na pasta Figuras (ao lado do programa ou do projeto),
        // tal como as bandeiras. Devolve null se não existir.
        private static Image Carregar(string nome)
        {
            DirectoryInfo pasta = new DirectoryInfo(Application.StartupPath);
            for (int nivel = 0; nivel < 6 && pasta != null; nivel++)
            {
                string caminho = Path.Combine(pasta.FullName, "Figuras", nome);
                if (File.Exists(caminho))
                {
                    try
                    {
                        // Copia para memória: assim o ficheiro não fica "preso" (bloqueado)
                        using (Image ficheiro = Image.FromFile(caminho))
                            return new Bitmap(ficheiro);
                    }
                    catch
                    {
                        return null;   // imagem estragada: simplesmente não aparece
                    }
                }
                pasta = pasta.Parent;
            }
            return null;
        }
    }
}
