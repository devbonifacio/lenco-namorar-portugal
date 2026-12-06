using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace LencoDosNamorados
{
    // GRAFISMOS: as imagens que formam o lenço.
    //
    // Para MUDAR o aspeto do lenço não é preciso programar:
    // basta trocar as imagens da pasta "Grafismos" por outras com o MESMO NOME.
    //
    //   lenco_quadrado.png  -> o lenço quadrado (tecido, borda em festões, pontilhado)
    //   lenco_losango.png   -> o lenço em losango
    //   figura.png          -> a figura de origem (coração com flores), usada nos modelos
    //   Opcoes\*.png        -> os GRAFISMOS que o visitante pode escolher (passo Grafismo).
    //                          Cada PNG desta pasta é uma opção, pela ordem do nome
    //                          (01_..., 02_...). Para acrescentar uma opção, basta pôr lá
    //                          mais uma imagem.
    //
    // Regras para as imagens novas (ver também Grafismos\LEIA-ME.txt):
    //   - PNG com fundo TRANSPARENTE;
    //   - lenco_*.png QUADRADOS (ex.: 1200 x 1200), o lenço a ocupar a imagem toda;
    //   - sem texto: a frase e a assinatura são escritas por cima pelo programa.
    //
    // Se uma imagem faltar (ou estiver estragada), o DesenhoLenco desenha essa
    // parte por código, como antes. Assim o lenço nunca fica em branco.
    public static class Grafismos
    {
        private static Image _lencoQuadrado, _lencoLosango, _figura;
        private static List<Image> _opcoes = new List<Image>();
        private static bool _carregadas = false;

        // Quantos grafismos o visitante pode escolher
        public static int QuantasOpcoes()
        {
            CarregarImagens();
            return _opcoes.Count;
        }

        // Grafismo escolhido pelo visitante (indice 0, 1, 2...), ou null se não existir
        public static Image Opcao(int indice)
        {
            CarregarImagens();
            if (indice < 0 || indice >= _opcoes.Count) return null;
            return _opcoes[indice];
        }

        // Imagem do lenço para o formato pedido (ou null, se não houver)
        public static Image Lenco(FormatoLenco formato)
        {
            CarregarImagens();
            return formato == FormatoLenco.Losango ? _lencoLosango : _lencoQuadrado;
        }

        // Imagem da figura (coração com flores), ou null
        public static Image Figura()
        {
            CarregarImagens();
            return _figura;
        }

        // Carregadas uma vez só (ler ficheiros a cada desenho seria lento)
        private static void CarregarImagens()
        {
            if (_carregadas) return;
            _carregadas = true;

            _lencoQuadrado = Carregar("lenco_quadrado.png");
            _lencoLosango = Carregar("lenco_losango.png");
            _figura = Carregar("figura.png");

            // Opções do visitante: todos os PNG da pasta Grafismos\Opcoes, por ordem do nome
            string pastaOpcoes = EncontrarPasta(Path.Combine("Grafismos", "Opcoes"));
            if (pastaOpcoes != null)
            {
                string[] ficheiros = Directory.GetFiles(pastaOpcoes, "*.png");
                Array.Sort(ficheiros, StringComparer.OrdinalIgnoreCase);
                foreach (string ficheiro in ficheiros)
                {
                    Image imagem = CarregarFicheiro(ficheiro);
                    if (imagem != null) _opcoes.Add(imagem);
                }
            }
        }

        // Procura uma pasta ao lado do programa ou do projeto (sobe até 6 pastas)
        private static string EncontrarPasta(string nome)
        {
            DirectoryInfo pasta = new DirectoryInfo(Application.StartupPath);
            for (int nivel = 0; nivel < 6 && pasta != null; nivel++)
            {
                string caminho = Path.Combine(pasta.FullName, nome);
                if (Directory.Exists(caminho)) return caminho;
                pasta = pasta.Parent;
            }
            return null;
        }

        // Lê uma imagem para memória (o ficheiro não fica "preso"); null se estiver estragada
        private static Image CarregarFicheiro(string caminho)
        {
            try
            {
                using (Image ficheiro = Image.FromFile(caminho))
                    return new Bitmap(ficheiro);
            }
            catch
            {
                return null;
            }
        }

        // Procura a imagem na pasta Grafismos (ao lado do programa ou do projeto),
        // como as bandeiras e as figuras do fundo. Devolve null se não existir.
        private static Image Carregar(string nome)
        {
            string pasta = EncontrarPasta("Grafismos");
            if (pasta == null) return null;

            string caminho = Path.Combine(pasta, nome);
            return File.Exists(caminho) ? CarregarFicheiro(caminho) : null;
        }

        // Desenha uma imagem dentro de uma zona, SEM a deformar, centrada
        public static void DesenharAjustada(Graphics g, Image imagem, RectangleF zona)
        {
            float escala = Math.Min(zona.Width / imagem.Width, zona.Height / imagem.Height);
            float w = imagem.Width * escala;
            float h = imagem.Height * escala;
            g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
            g.DrawImage(imagem, zona.X + (zona.Width - w) / 2f, zona.Y + (zona.Height - h) / 2f, w, h);
        }
    }
}
