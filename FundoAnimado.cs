using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.IO;
using System.Windows.Forms;

namespace LencoDosNamorados
{
    // Fundo animado: passa uma imagem de cada vez com ZOOM lento e
    // FADE (a próxima imagem vai "aparecendo" por cima da atual).
    // As imagens vêm da pasta "Fundo" (ao lado do .exe). Se não houver nenhuma,
    // ele gera 3 imagens de exemplo para a gente já ver o efeito.
    public class FundoAnimado : Control
    {
        private const float DURACAO_SEG = 6f;   // quanto tempo cada imagem fica na tela
        private const float PARTE_FADE = 0.2f;  // últimos 20% do tempo = transição (fade)
        private const float ZOOM_MAXIMO = 0.15f; // zoom de até +15% durante a imagem

        private readonly List<Image> _imagens = new List<Image>();
        private readonly Timer _timer = new Timer();
        private int _atual = 0;          // qual imagem está na tela
        private float _progresso = 0f;   // 0 = começou, 1 = terminou

        // Texto grande que aparece por cima do fundo
        public string Titulo { get; set; }

        // Quando usado dentro do FundoVideo, a borda já vem das faixas (então desligamos a daqui)
        public bool DesenharBordaProprio { get; set; } = true;

        public FundoAnimado()
        {
            // Estes estilos evitam o "piscar" ao redesenhar 30 vezes por segundo
            SetStyle(ControlStyles.AllPaintingInWmPaint
                   | ControlStyles.UserPaint
                   | ControlStyles.OptimizedDoubleBuffer, true);

            CarregarImagens();

            _timer.Interval = 33; // ~30 quadros por segundo
            _timer.Tick += Timer_Tick;
        }

        private void CarregarImagens()
        {
            string pasta = Path.Combine(Application.StartupPath, "Fundo");

            if (Directory.Exists(pasta))
            {
                foreach (string arquivo in Directory.GetFiles(pasta))
                {
                    string ext = Path.GetExtension(arquivo).ToLower();
                    if (ext == ".jpg" || ext == ".jpeg" || ext == ".png")
                    {
                        // Copiamos para um Bitmap novo para o Windows não "prender" o arquivo
                        using (Image original = Image.FromFile(arquivo))
                        {
                            _imagens.Add(new Bitmap(original));
                        }
                    }
                }
            }

            if (_imagens.Count == 0)
            {
                GerarImagensDeExemplo();
            }
        }

        // Imagens "de mentirinha" com flores bordadas, só para testar o efeito
        private void GerarImagensDeExemplo()
        {
            Color[] fundos = { Estilo.Linho, Color.FromArgb(253, 236, 230), Color.FromArgb(232, 244, 247) };
            Color[] bordados = { Estilo.Vermelho, Estilo.Azul, Estilo.Laranja, Estilo.Verde, Estilo.Roxo };
            Random sorteio = new Random(7);

            foreach (Color fundo in fundos)
            {
                Bitmap imagem = new Bitmap(1280, 720);
                using (Graphics g = Graphics.FromImage(imagem))
                {
                    g.SmoothingMode = SmoothingMode.AntiAlias;
                    g.Clear(fundo);

                    for (int i = 0; i < 40; i++)
                    {
                        int x = sorteio.Next(1280);
                        int y = sorteio.Next(720);
                        int r = sorteio.Next(15, 45);
                        using (Pen caneta = new Pen(bordados[sorteio.Next(bordados.Length)], 4f))
                        {
                            g.DrawEllipse(caneta, x - r, y - r, r * 2, r * 2);          // pétalas
                            g.DrawEllipse(caneta, x - r / 3, y - r / 3, r * 2 / 3, r * 2 / 3); // miolo
                        }
                    }
                }
                _imagens.Add(imagem);
            }
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            _timer.Enabled = Visible && !DesignMode;
        }

        // Só anima quando está visível (economiza processador quando a janela está escondida)
        protected override void OnVisibleChanged(EventArgs e)
        {
            base.OnVisibleChanged(e);
            _timer.Enabled = Visible && !DesignMode;
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            if (_imagens.Count == 0) return;

            _progresso += (_timer.Interval / 1000f) / DURACAO_SEG;

            if (_progresso >= 1f)
            {
                // Terminou: a próxima vira a atual e o ciclo recomeça
                _atual = (_atual + 1) % _imagens.Count;
                _progresso = 0f;
            }
            Invalidate(); // pede para redesenhar
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;

            if (Width <= 0 || Height <= 0 || _imagens.Count == 0)
            {
                g.Clear(Estilo.Linho);
                return;
            }

            g.InterpolationMode = InterpolationMode.HighQualityBilinear;

            // 1) Imagem atual, com zoom crescendo devagar
            float zoom = 1f + ZOOM_MAXIMO * _progresso;
            DesenharImagem(g, _imagens[_atual], zoom, 1f);

            // 2) Na fase final, a próxima imagem aparece por cima (fade in)
            float inicioFade = 1f - PARTE_FADE;
            if (_imagens.Count > 1 && _progresso > inicioFade)
            {
                float transparencia = (_progresso - inicioFade) / PARTE_FADE; // 0 → 1
                DesenharImagem(g, _imagens[(_atual + 1) % _imagens.Count], 1f, transparencia);
            }

            // 3) Véu escuro para o texto branco ficar legível
            using (Brush veu = new SolidBrush(Color.FromArgb(110, 0, 0, 0)))
            {
                g.FillRectangle(veu, ClientRectangle);
            }

            // 4) Título
            if (!string.IsNullOrEmpty(Titulo))
            {
                g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
                using (Font fonte = new Font("Segoe Script", 40f, FontStyle.Bold))
                using (StringFormat centro = new StringFormat())
                {
                    centro.Alignment = StringAlignment.Center;
                    centro.LineAlignment = StringAlignment.Center;

                    RectangleF area = new RectangleF(0, 0, Width, Height * 0.6f);
                    RectangleF areaSombra = new RectangleF(3, 3, Width, Height * 0.6f);

                    using (Brush sombra = new SolidBrush(Color.FromArgb(160, 0, 0, 0)))
                    {
                        g.DrawString(Titulo, fonte, sombra, areaSombra, centro);
                    }
                    g.DrawString(Titulo, fonte, Brushes.White, area, centro);
                }
            }

            // 5) Borda vermelha do lenço por cima de tudo
            if (DesenharBordaProprio)
            {
                Estilo.DesenharBorda(g, ClientRectangle);
            }
        }

        // Desenha a imagem preenchendo o controle todo (sem esticar) com zoom e transparência
        private void DesenharImagem(Graphics g, Image imagem, float zoom, float transparencia)
        {
            float escala = Math.Max((float)Width / imagem.Width, (float)Height / imagem.Height) * zoom;
            float w = imagem.Width * escala;
            float h = imagem.Height * escala;
            Rectangle destino = new Rectangle((int)((Width - w) / 2), (int)((Height - h) / 2), (int)w, (int)h);

            using (ImageAttributes atributos = new ImageAttributes())
            {
                ColorMatrix matriz = new ColorMatrix();
                matriz.Matrix33 = transparencia; // 0 = invisível, 1 = totalmente visível
                atributos.SetColorMatrix(matriz, ColorMatrixFlag.Default, ColorAdjustType.Bitmap);

                g.DrawImage(imagem, destino, 0, 0, imagem.Width, imagem.Height, GraphicsUnit.Pixel, atributos);
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _timer.Dispose();
                foreach (Image imagem in _imagens)
                {
                    imagem.Dispose();
                }
            }
            base.Dispose(disposing);
        }
    }
}
