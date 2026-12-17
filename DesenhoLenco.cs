using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

namespace LencoDosNamorados
{
    // Desenha o lenço (com as escolhas do Postal) em qualquer tamanho.
    // É usado nas miniaturas do passo Modelo, na miniatura fixa do canto
    // e na pré-visualização grande. Assim o desenho é sempre igual.
    public static class DesenhoLenco
    {
        // Ângulo da assinatura "inclinada" (negativo = sobe para a direita)
        private const float ANGULO_INCLINADA = -12f;

        // ============================================================
        //  LENÇO COMPLETO
        // ============================================================

        // Desenha o lenço dentro de "caixa" (fica centrado e quadrado).
        public static void Desenhar(Graphics g, RectangleF caixa, Postal postal)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;

            // 1) O lenço é sempre desenhado dentro de um QUADRADO centrado na caixa
            float lado = Math.Min(caixa.Width, caixa.Height);
            if (lado < 20) return; // pequeno demais, não vale a pena
            RectangleF q = new RectangleF(caixa.X + (caixa.Width - lado) / 2f,
                                          caixa.Y + (caixa.Height - lado) / 2f,
                                          lado, lado);

            bool losango = postal.Formato == FormatoLenco.Losango;

            // 2) A BASE do lenço (tecido, festões, pontilhado):
            //    usa a imagem da pasta Grafismos; se não houver, desenha por código.
            Image imagemLenco = Grafismos.Lenco(postal.Formato);
            if (imagemLenco != null)
            {
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                g.DrawImage(imagemLenco, q);
            }
            else
            {
                DesenharBaseCodigo(g, q, losango);
            }

            // 3) As três zonas: figura, frase e assinatura
            RectangleF zonaFigura, zonaFrase, zonaAssinatura;
            CalcularZonas(q, losango, postal.Figura, out zonaFigura, out zonaFrase, out zonaAssinatura);

            // A FIGURA: o grafismo escolhido pelo visitante (pasta Grafismos\Opcoes).
            // Vai sempre para a zona da figura: em cima ou em baixo, conforme o modelo.
            Image imagemFigura = Grafismos.Opcao(postal.GrafismoIndice);
            if (imagemFigura != null)
            {
                DesenharFiguraNoLenco(g, imagemFigura, q, losango, zonaFigura);
            }
            else if (Grafismos.QuantasOpcoes() > 0)
            {
                // Ainda não escolheu: só o "risco" clarinho da figura
                // (assim vê-se nos modelos se a figura fica em cima ou em baixo)
                DesenharEspacoFigura(g, q, losango, zonaFigura, postal.RiscoIndice);
            }
            else
            {
                // Plano B: não há opções na pasta -> figura de origem (figura.png ou código)
                Image figura = Grafismos.Figura();
                if (figura != null)
                    DesenharFiguraNoLenco(g, figura, q, losango, zonaFigura);
                else
                    DesenharFigura(g, zonaFigura);
            }

            if (!string.IsNullOrWhiteSpace(postal.Frase))
            {
                // No lenço vai SÓ a frase (o autor aparece apenas no botão de escolha)
                DesenharTextoAjustado(g, postal.Frase.Trim(), zonaFrase,
                                      FamiliaFrase(), FontStyle.Bold,
                                      Estilo.Vermelho, true);
            }

            // Assinatura: aparece logo enquanto se escreve (não só depois de Concluir)
            if (postal.TemAssinatura)
                DesenharAssinatura(g, zonaAssinatura, postal);
        }

        // ============================================================
        //  O "RISCO" DA FIGURA (antes de escolher o grafismo)
        //  Nos lenços do Minho, o desenho é primeiro riscado no pano
        //  e só depois é bordado. Fazemos o mesmo: a figura de origem aparece
        //  numa só cor, clarinha, como um risco à espera de ser bordado.
        // ============================================================
        private static void DesenharEspacoFigura(Graphics g, RectangleF q, bool losango, RectangleF zona, int indice)
        {
            // Uma das opções da pasta Opcoes (o "%" dá a volta se o número for maior)
            int n = Grafismos.QuantasOpcoes();
            Image figura = n > 0 ? Grafismos.Opcao(indice % n) : Grafismos.Figura();
            if (figura == null) return;

            // Mesmo tamanho e posição que a figura verdadeira teria
            RectangleF r = RetanguloDaFigura(q, losango, zona, figura);
            Rectangle destino = new Rectangle((int)r.X, (int)r.Y, (int)r.Width, (int)r.Height);

            // "Filtro" de cores: todas as cores passam a vermelho do lenço, quase transparente.
            // Cada linha da matriz diz como calcular R, G, B e transparência a partir da cor original.
            Color c = Estilo.Vermelho;
            ColorMatrix risco = new ColorMatrix(new float[][]
            {
                new float[] { 0, 0, 0, 0, 0 },
                new float[] { 0, 0, 0, 0, 0 },
                new float[] { 0, 0, 0, 0, 0 },
                new float[] { 0, 0, 0, 0.22f, 0 },                          // 22% de opacidade
                new float[] { c.R / 255f, c.G / 255f, c.B / 255f, 0, 1 }     // cor fixa: vermelho
            });

            using (ImageAttributes atributos = new ImageAttributes())
            {
                atributos.SetColorMatrix(risco);
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                g.DrawImage(figura, destino, 0, 0, figura.Width, figura.Height, GraphicsUnit.Pixel, atributos);
            }
        }

        // ============================================================
        //  BASE DO LENÇO POR CÓDIGO (usada quando não há imagem em Grafismos)
        //  "internal": também é usada para gerar as imagens de exemplo.
        // ============================================================
        internal static void DesenharBaseCodigo(Graphics g, RectangleF q, bool losango)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            float lado = q.Width;

            // Os cantos do contorno, no sentido dos ponteiros do relógio
            float folga = lado * 0.04f; // espaço para os festões não saírem da caixa
            PointF[] cantos = losango ? CantosLosango(q, folga) : CantosQuadrado(q, folga);

            // Contorno com festões (ondinhas), como o lenço bordado
            using (GraphicsPath contorno = CaminhoComFestoes(cantos, lado * 0.022f))
            {
                // sombra suave
                using (Matrix desvio = new Matrix())
                using (GraphicsPath sombra = (GraphicsPath)contorno.Clone())
                using (SolidBrush pincelSombra = new SolidBrush(Color.FromArgb(40, 0, 0, 0)))
                {
                    desvio.Translate(lado * 0.012f, lado * 0.018f);
                    sombra.Transform(desvio);
                    g.FillPath(pincelSombra, sombra);
                }

                // tecido (linho) + linha vermelha dos festões
                using (SolidBrush tecido = new SolidBrush(Estilo.Linho))
                    g.FillPath(tecido, contorno);

                using (Pen festao = new Pen(Estilo.Vermelho, Math.Max(1.2f, lado * 0.008f)))
                    g.DrawPath(festao, contorno);
            }

            // Ponto de bordado (pontilhado laranja) um pouco para dentro
            PointF centro = new PointF(q.X + lado / 2f, q.Y + lado / 2f);
            PointF[] interno = Encolher(cantos, centro, losango ? 0.86f : 0.90f);
            using (Pen pontilhado = new Pen(Estilo.Laranja, Math.Max(1f, lado * 0.005f)))
            {
                pontilhado.DashStyle = DashStyle.Dash;
                g.DrawPolygon(pontilhado, interno);
            }
        }

        // ============================================================
        //  CONTORNO
        // ============================================================

        private static PointF[] CantosQuadrado(RectangleF q, float folga)
        {
            return new[]
            {
                new PointF(q.Left + folga,  q.Top + folga),    // cima-esquerda
                new PointF(q.Right - folga, q.Top + folga),    // cima-direita
                new PointF(q.Right - folga, q.Bottom - folga), // baixo-direita
                new PointF(q.Left + folga,  q.Bottom - folga)  // baixo-esquerda
            };
        }

        private static PointF[] CantosLosango(RectangleF q, float folga)
        {
            float cx = q.X + q.Width / 2f;
            float cy = q.Y + q.Height / 2f;
            return new[]
            {
                new PointF(cx, q.Top + folga),     // ponta de cima
                new PointF(q.Right - folga, cy),   // ponta da direita
                new PointF(cx, q.Bottom - folga),  // ponta de baixo
                new PointF(q.Left + folga, cy)     // ponta da esquerda
            };
        }

        // Cria o contorno feito de meias-luas ao longo de cada lado.
        // raioDesejado = tamanho aproximado de cada ondinha.
        private static GraphicsPath CaminhoComFestoes(PointF[] cantos, float raioDesejado)
        {
            GraphicsPath caminho = new GraphicsPath();
            List<PointF> pontos = new List<PointF>();

            for (int lado = 0; lado < cantos.Length; lado++)
            {
                PointF a = cantos[lado];
                PointF b = cantos[(lado + 1) % cantos.Length];

                float dx = b.X - a.X, dy = b.Y - a.Y;
                float comprimento = (float)Math.Sqrt(dx * dx + dy * dy);

                // direção do lado (u) e direção "para fora" (n)
                float ux = dx / comprimento, uy = dy / comprimento;
                float nx = uy, ny = -ux;

                // quantas ondinhas cabem certinhas neste lado
                int quantas = Math.Max(4, (int)Math.Round(comprimento / (2 * raioDesejado)));
                float r = comprimento / (2f * quantas);

                for (int i = 0; i < quantas; i++)
                {
                    // centro da ondinha
                    float cx = a.X + ux * (r * (2 * i + 1));
                    float cy = a.Y + uy * (r * (2 * i + 1));

                    // meia-volta de 180° a 0°, com a barriga para fora
                    for (int passo = 0; passo <= 8; passo++)
                    {
                        double t = Math.PI - passo * Math.PI / 8;
                        float px = cx + r * (float)Math.Cos(t) * ux + r * (float)Math.Sin(t) * nx;
                        float py = cy + r * (float)Math.Cos(t) * uy + r * (float)Math.Sin(t) * ny;
                        pontos.Add(new PointF(px, py));
                    }
                }
            }

            caminho.AddPolygon(pontos.ToArray());
            return caminho;
        }

        // Aproxima os cantos do centro (fator 0.9 = 90% do tamanho)
        private static PointF[] Encolher(PointF[] cantos, PointF centro, float fator)
        {
            PointF[] novos = new PointF[cantos.Length];
            for (int i = 0; i < cantos.Length; i++)
            {
                novos[i] = new PointF(centro.X + (cantos[i].X - centro.X) * fator,
                                      centro.Y + (cantos[i].Y - centro.Y) * fator);
            }
            return novos;
        }

        // ============================================================
        //  ZONAS (onde fica cada coisa)
        // ============================================================

        // As zonas são frações da altura do lenço (0 = topo, 1 = fundo).
        private static void CalcularZonas(RectangleF q, bool losango, PosicaoFigura figura,
                                          out RectangleF zonaFigura, out RectangleF zonaFrase,
                                          out RectangleF zonaAssinatura)
        {
            if (!losango && figura == PosicaoFigura.Cima)
            {
                zonaFigura     = Zona(q, losango, 0.09f, 0.38f);
                zonaFrase      = Zona(q, losango, 0.40f, 0.69f);
                zonaAssinatura = Zona(q, losango, 0.71f, 0.88f);
            }
            else if (!losango)
            {
                zonaFrase      = Zona(q, losango, 0.11f, 0.40f);
                zonaAssinatura = Zona(q, losango, 0.42f, 0.58f);
                zonaFigura     = Zona(q, losango, 0.60f, 0.90f);
            }
            else if (figura == PosicaoFigura.Cima)
            {
                // No losango o espaço é mais estreito nas pontas, por isso
                // as zonas ficam mais perto do meio.
                zonaFigura     = Zona(q, losango, 0.17f, 0.40f);
                zonaFrase      = Zona(q, losango, 0.41f, 0.63f);
                zonaAssinatura = Zona(q, losango, 0.64f, 0.77f);
            }
            else
            {
                zonaFrase      = Zona(q, losango, 0.27f, 0.48f);
                zonaAssinatura = Zona(q, losango, 0.49f, 0.60f);
                zonaFigura     = Zona(q, losango, 0.61f, 0.83f);
            }
        }

        // ============================================================
        //  ONDE FICA A FIGURA (para não sair do lenço)
        //  No QUADRADO: a maior possível dentro da zona, centrada.
        //  No LOSANGO o pano vai estreitando para as pontas, por isso uma figura LARGA
        //  (ex.: a pomba) podia passar da linha tracejada. Aqui a figura fica do maior
        //  tamanho em que os 4 cantos cabem DENTRO do tracejado, e encostada ao lado
        //  da zona mais perto do meio do lenço (onde há mais largura).
        // ============================================================
        private const float LOSANGO_TRACEJADO = 0.396f;   // distância do tracejado ao centro (fração do lado)
        private const float LOSANGO_FOLGA = 0.025f;       // um pouco de espaço entre a figura e o tracejado

        private static RectangleF RetanguloDaFigura(RectangleF q, bool losango, RectangleF zona, Image img)
        {
            float a = (float)img.Width / img.Height;       // proporção (largura / altura)
            float h = Math.Min(zona.Height, zona.Width / a);

            if (losango)
            {
                float lado = q.Width;
                h = zona.Height;   // no losango a largura é controlada pela conta de baixo (o tracejado)
                float r = (LOSANGO_TRACEJADO - LOSANGO_FOLGA) * lado;   // "raio" do losango interior
                float meio = q.Y + lado / 2f;
                bool emCima = zona.Y + zona.Height / 2f < meio;
                // a borda da figura mais LONGE do meio é a que limita:
                //   meia-largura + distância vertical dessa borda ao meio <= r
                float bordaPerto = emCima ? zona.Bottom : zona.Y;          // a borda da zona mais perto do meio
                float folgaPerto = Math.Abs(meio - bordaPerto);
                // a figura encosta à borda perto do meio: a borda longe fica a (folgaPerto + h)
                //   a*h/2 + folgaPerto + h <= r   ->   h <= (r - folgaPerto) / (a/2 + 1)
                float hMax = (r - folgaPerto) / (a / 2f + 1f);
                h = Math.Max(4f, Math.Min(h, hMax));
                float w = a * h;
                float x = q.X + (lado - w) / 2f;
                float y = emCima ? bordaPerto - h : bordaPerto;
                return new RectangleF(x, y, w, h);
            }

            float largura = a * h;
            return new RectangleF(zona.X + (zona.Width - largura) / 2f, zona.Y + (zona.Height - h) / 2f, largura, h);
        }

        private static void DesenharFiguraNoLenco(Graphics g, Image img, RectangleF q, bool losango, RectangleF zona)
        {
            RectangleF r = RetanguloDaFigura(q, losango, zona, img);
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            g.DrawImage(img, r);
        }

        // Cria uma zona entre "topo" e "fundo" (frações), com a largura que cabe no lenço
        private static RectangleF Zona(RectangleF q, bool losango, float topo, float fundo)
        {
            float lado = q.Width;
            float largura;

            if (!losango)
            {
                largura = lado * 0.78f;
            }
            else
            {
                // No losango, a meia-largura DENTRO DO TRACEJADO numa altura y é: R - |y - 0.5|
                // Usamos a parte mais estreita da zona para nada passar o tracejado.
                const float R = LOSANGO_TRACEJADO - 0.015f;
                float meiaCima = R - Math.Abs(topo - 0.5f);
                float meiaBaixo = R - Math.Abs(fundo - 0.5f);
                largura = lado * 2f * Math.Max(0.05f, Math.Min(meiaCima, meiaBaixo));
            }

            float x = q.X + (lado - largura) / 2f;
            float y = q.Y + lado * topo;
            return new RectangleF(x, y, largura, lado * (fundo - topo));
        }

        // ============================================================
        //  FIGURA (coração com duas flores)
        // ============================================================

        // Figura por código (usada quando não há figura.png em Grafismos)
        internal static void DesenharFigura(Graphics g, RectangleF zona)
        {
            float cx = zona.X + zona.Width / 2f;
            float cy = zona.Y + zona.Height / 2f;

            // tamanho do coração: cabe na altura e deixa espaço às flores
            float s = Math.Min(zona.Width * 0.5f, zona.Height * 0.9f);

            using (GraphicsPath coracao = CaminhoCoracao(cx, cy, s))
            {
                using (SolidBrush vermelho = new SolidBrush(Estilo.Vermelho))
                    g.FillPath(vermelho, coracao);

                // pontilhado claro por dentro (efeito de bordado)
                using (GraphicsPath interior = CaminhoCoracao(cx, cy + s * 0.02f, s * 0.78f))
                using (Pen linha = new Pen(Estilo.Linho, Math.Max(1f, s * 0.025f)))
                {
                    linha.DashStyle = DashStyle.Dash;
                    g.DrawPath(linha, interior);
                }
            }

            // Uma flor de cada lado do coração (só se houver espaço)
            float raioFlor = s * 0.2f;
            float distancia = s * 0.5f + raioFlor * 1.4f;
            if (distancia + raioFlor <= zona.Width / 2f)
            {
                DesenharFlor(g, cx - distancia, cy, raioFlor, Estilo.Azul);
                DesenharFlor(g, cx + distancia, cy, raioFlor, Estilo.Roxo);
            }
        }

        // Coração feito com duas curvas (Bézier). s = largura do coração.
        private static GraphicsPath CaminhoCoracao(float cx, float cy, float s)
        {
            PointF ponta = new PointF(cx, cy + s * 0.45f);
            PointF meioCima = new PointF(cx, cy - s * 0.22f);

            GraphicsPath caminho = new GraphicsPath();
            caminho.AddBezier(ponta,
                              new PointF(cx - s * 0.62f, cy + s * 0.02f),
                              new PointF(cx - s * 0.45f, cy - s * 0.58f),
                              meioCima);
            caminho.AddBezier(meioCima,
                              new PointF(cx + s * 0.45f, cy - s * 0.58f),
                              new PointF(cx + s * 0.62f, cy + s * 0.02f),
                              ponta);
            caminho.CloseFigure();
            return caminho;
        }

        // Flor simples: 5 pétalas + miolo laranja + 2 folhas verdes
        private static void DesenharFlor(Graphics g, float cx, float cy, float r, Color corPetalas)
        {
            // folhas
            using (SolidBrush verde = new SolidBrush(Estilo.Verde))
            {
                g.FillEllipse(verde, cx - r * 1.3f, cy + r * 0.6f, r * 1.0f, r * 0.5f);
                g.FillEllipse(verde, cx + r * 0.3f, cy + r * 0.6f, r * 1.0f, r * 0.5f);
            }

            // pétalas à volta do centro
            using (SolidBrush petala = new SolidBrush(corPetalas))
            {
                for (int i = 0; i < 5; i++)
                {
                    double angulo = -Math.PI / 2 + i * 2 * Math.PI / 5;
                    float px = cx + (float)Math.Cos(angulo) * r * 0.55f;
                    float py = cy + (float)Math.Sin(angulo) * r * 0.55f;
                    g.FillEllipse(petala, px - r * 0.42f, py - r * 0.42f, r * 0.84f, r * 0.84f);
                }
            }

            // miolo
            using (SolidBrush miolo = new SolidBrush(Estilo.Laranja))
                g.FillEllipse(miolo, cx - r * 0.3f, cy - r * 0.3f, r * 0.6f, r * 0.6f);
        }

        // ============================================================
        //  ASSINATURA
        // ============================================================

        private static void DesenharAssinatura(Graphics g, RectangleF zona, Postal postal)
        {
            GraphicsState estado = g.Save();

            // Inclinada: roda tudo à volta do centro da zona
            if (postal.AssinaturaInclinada)
            {
                float cx = zona.X + zona.Width / 2f;
                float cy = zona.Y + zona.Height / 2f;
                g.TranslateTransform(cx, cy);
                g.RotateTransform(ANGULO_INCLINADA);
                g.TranslateTransform(-cx, -cy);

                // ao rodar, o texto precisa de um pouco menos de largura
                zona = RectangleF.Inflate(zona, -zona.Width * 0.06f, 0);
            }

            if (postal.AssinaturaComDedo)
                DesenharTracos(g, zona, postal.AssinaturaTracos);
            else
                DesenharTextoAjustado(g, postal.AssinaturaTexto, zona,
                                      FamiliaAssinatura(), FontStyle.Regular,
                                      Estilo.Vermelho, false);

            g.Restore(estado);
        }

        // Desenha os traços feitos com o dedo, escalados para caberem na zona
        private static void DesenharTracos(Graphics g, RectangleF zona, List<List<PointF>> tracos)
        {
            if (tracos == null || tracos.Count == 0) return;

            // Tamanho real do desenho (os pontos estão entre 0 e 1)
            float maxX = 0.01f, maxY = 0.01f;
            foreach (List<PointF> traco in tracos)
                foreach (PointF p in traco)
                {
                    if (p.X > maxX) maxX = p.X;
                    if (p.Y > maxY) maxY = p.Y;
                }

            // Escala para caber, mantendo a proporção, e centrar
            float escala = Math.Min(zona.Width / maxX, zona.Height / maxY) * 0.9f;
            float ox = zona.X + (zona.Width - maxX * escala) / 2f;
            float oy = zona.Y + (zona.Height - maxY * escala) / 2f;

            float grossura = Math.Max(1.2f, zona.Height * 0.06f);
            using (Pen caneta = new Pen(Estilo.Vermelho, grossura))
            using (SolidBrush ponto = new SolidBrush(Estilo.Vermelho))
            {
                caneta.StartCap = LineCap.Round;
                caneta.EndCap = LineCap.Round;
                caneta.LineJoin = LineJoin.Round;

                foreach (List<PointF> traco in tracos)
                {
                    if (traco.Count == 0) continue;

                    PointF[] pts = new PointF[traco.Count];
                    for (int i = 0; i < traco.Count; i++)
                        pts[i] = new PointF(ox + traco[i].X * escala, oy + traco[i].Y * escala);

                    if (pts.Length == 1)
                        g.FillEllipse(ponto, pts[0].X - grossura / 2, pts[0].Y - grossura / 2, grossura, grossura);
                    else
                        g.DrawLines(caneta, pts);
                }
            }
        }

        // Letra da frase: Segoe UI (guardada para não criar uma nova a cada desenho)
        private static FontFamily _familiaFrase;
        public static FontFamily FamiliaFrase()
        {
            // A MESMA letra manuscrita dos títulos (parece escrita/bordada à mão)
            if (_familiaFrase == null)
            {
                using (Font titulo = Estilo.FonteTitulo(10F))
                    _familiaFrase = new FontFamily(titulo.FontFamily.Name);
            }
            return _familiaFrase;
        }

        // Letra de "assinatura": Segoe Script (vem com o Windows).
        // Se não existir, usa Segoe UI.
        private static FontFamily _familiaAssinatura;
        public static FontFamily FamiliaAssinatura()
        {
            if (_familiaAssinatura != null) return _familiaAssinatura;

            foreach (FontFamily familia in FontFamily.Families)
            {
                if (familia.Name == "Segoe Script")
                {
                    _familiaAssinatura = familia;
                    return familia;
                }
            }
            _familiaAssinatura = new FontFamily("Segoe UI");
            return _familiaAssinatura;
        }

        // ============================================================
        //  TEXTO QUE SE AJUSTA AO ESPAÇO
        // ============================================================

        // Escreve o texto centrado na zona, diminuindo a letra até caber.
        // variasLinhas = true deixa o texto partir em linhas (frase);
        // false obriga a ficar numa só linha (assinatura).
        public static void DesenharTextoAjustado(Graphics g, string texto, RectangleF zona,
                                                 FontFamily familia, FontStyle estilo,
                                                 Color cor, bool variasLinhas)
        {
            if (string.IsNullOrEmpty(texto) || zona.Width < 4 || zona.Height < 4) return;

            using (StringFormat formato = new StringFormat())
            {
                formato.Alignment = StringAlignment.Center;
                formato.LineAlignment = StringAlignment.Center;
                if (!variasLinhas) formato.FormatFlags = StringFormatFlags.NoWrap;

                // começa grande e vai diminuindo
                float tamanho = zona.Height * (variasLinhas ? 0.38f : 0.7f);
                while (tamanho > 4f)
                {
                    using (Font letra = new Font(familia, tamanho, estilo, GraphicsUnit.Pixel))
                    {
                        SizeF medida = variasLinhas
                            ? g.MeasureString(texto, letra, (int)zona.Width, formato)
                            : g.MeasureString(texto, letra);

                        if (medida.Width <= zona.Width && medida.Height <= zona.Height)
                        {
                            using (SolidBrush pincel = new SolidBrush(cor))
                                g.DrawString(texto, letra, pincel, zona, formato);
                            return;
                        }
                    }
                    tamanho *= 0.9f;
                }
            }
        }
    }
}
