using System.Drawing;
using System.Drawing.Drawing2D;

namespace LencoDosNamorados
{
    // Cores e desenhos do "visual Lenço dos Namorados".
    // Fica tudo aqui para mudar num lugar só e o programa inteiro acompanhar.
    public static class Estilo
    {
        // Paleta tirada do lenço bordado
        public static readonly Color Linho    = Color.FromArgb(251, 248, 241);
        public static readonly Color Vermelho = Color.FromArgb(200, 40, 50);
        public static readonly Color Azul     = Color.FromArgb(42, 167, 201);
        // Azul mais escuro para TEXTO em inglês (subtítulos): lê-se melhor em letra pequena (é o do vídeo)
        public static readonly Color AzulTexto = Color.FromArgb(30, 118, 170);
        public static readonly Color Laranja  = Color.FromArgb(232, 120, 40);
        public static readonly Color Verde    = Color.FromArgb(80, 160, 70);
        public static readonly Color Roxo     = Color.FromArgb(150, 70, 160);

        // ------------------------------------------------------------
        //  LETRA DOS TÍTULOS: manuscrita, como o bordado dos lenços.
        //  Segoe Script vem com o Windows (é a mesma do ecrã inicial).
        //  Se não existir, tenta outras; no pior caso usa uma letra serifada.
        // ------------------------------------------------------------
        private static FontFamily _familiaTitulo;

        public static Font FonteTitulo(float tamanho)
        {
            if (_familiaTitulo == null)
            {
                string[] preferidas = { "Segoe Script", "Segoe Print", "Gabriola", "Georgia" };
                foreach (string nome in preferidas)
                {
                    foreach (FontFamily familia in FontFamily.Families)
                    {
                        if (familia.Name == nome) { _familiaTitulo = familia; break; }
                    }
                    if (_familiaTitulo != null) break;
                }
                if (_familiaTitulo == null) _familiaTitulo = FontFamily.GenericSerif;
            }

            FontStyle estilo = _familiaTitulo.IsStyleAvailable(FontStyle.Bold) ? FontStyle.Bold : FontStyle.Regular;
            return new Font(_familiaTitulo, tamanho, estilo);
        }

        // Desenha a borda vermelha em festões (ondinhas) + o pontilhado por dentro
        public static void DesenharBorda(Graphics g, Rectangle area)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;

            const int raio = 6;          // tamanho de cada ondinha
            int d = raio * 2;            // diâmetro
            area = Rectangle.Inflate(area, -2, -2); // margem para a linha não ser cortada

            // 1) Linha pontilhada (o "ponto" do bordado) um pouco mais para dentro
            Rectangle interno = Rectangle.Inflate(area, -12, -12);
            using (Pen pontilhado = new Pen(Laranja, 1.5f))
            {
                pontilhado.DashStyle = DashStyle.Dash;
                g.DrawRectangle(pontilhado, interno);
            }

            // 2) Festões vermelhos: um arco (meia-lua) atrás do outro em cada lado
            using (Pen festao = new Pen(Vermelho, 3f))
            {
                // Topo e base
                for (int x = area.Left; x + d <= area.Right; x += d)
                {
                    g.DrawArc(festao, x, area.Top, d, d, 180, 180);        // topo (curva pra cima)
                    g.DrawArc(festao, x, area.Bottom - d, d, d, 0, 180);   // base (curva pra baixo)
                }
                // Esquerda e direita
                for (int y = area.Top; y + d <= area.Bottom; y += d)
                {
                    g.DrawArc(festao, area.Left, y, d, d, 90, 180);        // esquerda
                    g.DrawArc(festao, area.Right - d, y, d, d, 270, 180);  // direita
                }
            }
        }
    }
}
